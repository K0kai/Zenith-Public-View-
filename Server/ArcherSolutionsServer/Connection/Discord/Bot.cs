using ArcherSolutionsServer.Connection.AuthRequest;
using ArcherSolutionsServer.Connection.Config;
using ArcherSolutionsServer.Connection.Programs;
using ArcherSolutionsServer.Connection.Sessions;
using ArcherSolutionsServer.DirectoriesControl;
using Discord;
using Discord.WebSocket;
using System.Diagnostics;
using System.Text.Json;

namespace ArcherSolutionsServer.Connection.Discord
{
    public class Bot
    {
        public static Bot? BotInstance { get; private set; }
        public DiscordSocketClient Client { get; private set; }
        public ServerConfig Config { get; set; } = new ServerConfig();
        public List<IConfig> Configs => [Config, Config.OcrJob];
        
        private readonly string _token = Environment.GetEnvironmentVariable("DISCORD_BOT_TOKEN") ?? string.Empty;
        private static readonly ulong RequestChannelId = ulong.TryParse(Environment.GetEnvironmentVariable("DISCORD_REQUEST_CHANNEL_ID"), out var channelId) ? channelId : 0;
        // Only these Discord user IDs can run bot commands (comma-separated list in DISCORD_ADMIN_IDS).
        private static readonly HashSet<ulong> AdminUserIds = (Environment.GetEnvironmentVariable("DISCORD_ADMIN_IDS") ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(id => ulong.TryParse(id, out var parsed) ? parsed : 0)
            .Where(id => id != 0)
            .ToHashSet();
        private static readonly List<string> Commands = ["!approve", "!deny", "!requests", "!help", "!config", "!whitelist", "!blacklist", "!move", "!register"];

        private static readonly Dictionary<string, string> CommandUsages = new()
        {
            { "!approve <RequestId>", "Approve an authentication request by its RequestId." },
            { "!deny <RequestId>", "Deny an authentication request by its RequestId." },
            { "!requests", "List all pending authentication requests." },
            { "!help", "Show this help message." },
            { "!config", "Show current bot configuration." },
            { "!whitelist <SessionId>", "Add a session to the whitelist." },
            { "!blacklist <SessionId>", "Add a session to the blacklist." },
            { "!move <Path>", "Moves the base directory of the server to specified path." },
            { "!register <ProgramName>", "Register a program with the server."   },
            { "!unregister <ProgramId>", "Unregister a program from the server." } 
        };
       

        public static void InitializeBot()
        {
            if (BotInstance == null)
            {
                BotInstance = new Bot();
            }
            BotInstance.Config = LoadConfig();

            if (!string.IsNullOrWhiteSpace(BotInstance.Config.BaseDirectoryOverride))
                FolderControl.OverrideBaseDirectory(BotInstance.Config.BaseDirectoryOverride);

            AppDomain.CurrentDomain.ProcessExit += BotInstance.OnApplicationExit;
        }

        public enum AuthAllowance
        {
            All,
            Whitelisted,
            Manual
        }

        public Bot()
        {
            Client = new DiscordSocketClient(new DiscordSocketConfig
            {
                GatewayIntents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.DirectMessages | GatewayIntents.MessageContent,
                LogLevel = LogSeverity.Info
            });
            Client.Log += LogAsync;
            Client.Ready += ReadyAsync;
            Client.MessageReceived += MessageReceivedAsync;
            if (string.IsNullOrWhiteSpace(_token))
            {
                Console.WriteLine("DISCORD_BOT_TOKEN not set: Discord bot disabled.");
                return;
            }
            Client.LoginAsync(TokenType.Bot, _token).GetAwaiter().GetResult();
            Client.StartAsync();
        }

        private Task MessageReceivedAsync(SocketMessage arg)
        {
            if (arg is SocketUserMessage message && !message.Author.IsBot)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] Message from {message.Author.Username}: {message.Content}");
                BotInstance?.ProcessCommand(message);
            }
            return Task.CompletedTask;
        }

        public async Task SendRequestMessage(string msg)
        {
            var channel = Client.GetChannel(RequestChannelId) as IMessageChannel;
            if (channel != null)
            {
                await channel.SendMessageAsync(msg);
            }
        }

        private Task ProcessCommand(SocketUserMessage message)
        {
            var author = message.Author;
            var content = message.Content.Trim();

            if (!content.StartsWith("!") || author.IsBot)
                return Task.CompletedTask;

            // Commands approve access, change the server folder and register programs,
            // so only allow-listed admins can run them.
            if (!AdminUserIds.Contains(author.Id))
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] Ignored command from non-admin {author.Username} ({author.Id})");
                return Task.CompletedTask;
            }

            var parts = content.Split(' ', 3);
            var command = parts[0].ToLower();
            var argument = parts.Length > 1 ? parts[1] : string.Empty;
            var secondArgument = parts.Length > 2 ? parts[2] : string.Empty;
            if (!Commands.Contains(command))
            {
                message.Channel.SendMessageAsync("❌ Unknown command. Type `!help` for a list of commands.");
                return Task.CompletedTask;
            }
            switch (command)
            {
                case "!approve":
                    return HandleApproveCommand(message, argument);
                case "!deny":
                    return HandleDenyCommand(message, argument);
                case "!requests":
                    return HandleListRequestsCommand(message, argument);
                case "!help":
                    return HandleHelpCommand(message);
                case "!config":
                    return HandleConfigCommand(message, argument, secondArgument);
                case "!whitelist":
                    return HandleWhitelistCommand(message, argument);
                case "!blacklist":
                    return HandleBlacklistCommand(message, argument);
                case "!move":
                    return HandleMoveCommand(message, argument);
                case "!register":
                    return HandleRegisterCommand(message, argument);
                case "!unregister":
                    return HandleUnregisterCommand(message, argument);
                default:
                    message.Channel.SendMessageAsync("❌ Unknown command. Type `!help` for a list of commands.");
                    return Task.CompletedTask;
            }
        }

        private static Task HandleRegisterCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();
            if (string.IsNullOrWhiteSpace(argument))
                message.Channel.SendMessageAsync($"❌ Please provide a program name to register.");
            else
            {
                var program = new RegisteredProgram();
                program.GrantAccess();
                RegisteredProgramManager.Instance.AddRegisteredProgram(program);
                message.Channel.SendMessageAsync($"✅ Registered program: {argument} (ID: {program.ProgramID}, Key: {program.ProgramKey})");
            }
            return Task.CompletedTask;
        }
        private static Task HandleUnregisterCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();

            if (string.IsNullOrWhiteSpace(argument))
                message.Channel.SendMessageAsync($"❌ Please provide a program ID to unregister.");
            else
            {
                if (int.TryParse(argument, out int programId))
                {
                    var program = RegisteredProgramManager.Instance.GetRegisteredProgram(programId);

                    if (program != null)
                    {
                        program.RevokeAccess(ClearFolders:true);
                        RegisteredProgramManager.Instance.RemoveRegisteredProgram(programId);
                        message.Channel.SendMessageAsync($"✅ Unregistered program: {program.ProgramName} (ID: {program.ProgramID})");
                    }
                    else
                    {
                        message.Channel.SendMessageAsync($"❌ No program found with ID: {programId}");
                    }
                }
            }
            return Task.CompletedTask;
        }

        private static Task HandleMoveCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();

            var invalidCharacters = Path.GetInvalidPathChars();

            if (string.IsNullOrWhiteSpace(argument))
            {
                message.Channel.SendMessageAsync("❌ Please provide a new base directory path.");
                return Task.CompletedTask;
            }
            if (argument.Any(x => invalidCharacters.Contains(x)))
            {
                message.Channel.SendMessageAsync("❌ The provided path contains invalid characters.");
                return Task.CompletedTask;
            }

            try
            {
                var Result = FolderControl.OverrideBaseDirectory(argument, moveDirectory: true);
                if (Result == null)
                {
                    message.Channel.SendMessageAsync($"❌ Something went wrong while overriding the base directory");
                    return Task.CompletedTask;
                }
                BotInstance!.Config.BaseDirectoryOverride = Result.NewDirectory;
                message.Channel.SendMessageAsync($"{(Result.AllFilesMoved ? "✅" : "⚠️")} Base directory path set to: {Result.NewDirectory}. {(!Result.AllFilesMoved ? " Some files have not been moved and will require manual attention" : "")}");
            }
            catch (IOException ex)
            {
                message.Channel.SendMessageAsync($"❌ Failed to move base directory: {ex.Message}");
                Debug.WriteLine(ex.StackTrace);
                return Task.CompletedTask;
            }


            return Task.CompletedTask;
        }

        private static Task HandleHelpCommand(SocketUserMessage message)
        {
            var helpText = "Available commands:\n" + string.Join("\n", CommandUsages.Select(kv => $"{kv.Key}: {kv.Value}"));
            message.Channel.SendMessageAsync(helpText);
            return Task.CompletedTask;
        }

        private static Task HandleDenyCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();
            if (string.IsNullOrWhiteSpace(argument))
            {
                message.Channel.SendMessageAsync("❌ Please provide a RequestId to deny.");
                return Task.CompletedTask;
            }

            var request = RequestManager.Instance.GetRequestByRequestId(argument);

            if (request == null)
            {
                message.Channel.SendMessageAsync($"❌ No pending request found with RequestId: {argument}");
                return Task.CompletedTask;
            }

            RequestManager.Instance.RemoveRequest(request);
            return Task.CompletedTask;
        }

        private static Task HandleApproveCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();
            if (string.IsNullOrWhiteSpace(argument))
            {
                message.Channel.SendMessageAsync("❌ Please provide a RequestId to approve.");
                return Task.CompletedTask;
            }

            var request = RequestManager.Instance.GetRequestByRequestId(argument);

            if (request == null)
            {
                message.Channel.SendMessageAsync($"❌ No pending request found with RequestId: {argument}");
                return Task.CompletedTask;
            }

            var ReturnCode = RequestManager.Instance.ApproveRequest(argument);

            if (ReturnCode == 1)
            {
                message.Channel.SendMessageAsync($"✅ Approved request from **{request.PcName}** (RequestId: {argument})");
            }
            else if (ReturnCode == 0)
            {
                message.Channel.SendMessageAsync($"⚠️ Session for **{request.PcName}** already exists. RequestId: {argument}");
            }
            else
            {
                message.Channel.SendMessageAsync($"❌ Failed to approve request with RequestId: {argument}");
            }

            return Task.CompletedTask;
        }

        private static Task HandleListRequestsCommand(SocketUserMessage message, string argument)
        {
            argument = argument.Trim();
            if (argument.Equals("Sessions", StringComparison.OrdinalIgnoreCase))
            {
                var List = string.Join('\n', SessionManager.Instance.ActiveSessions.Select(s => $"Session Id: {s.SessionId} =>\n{{\nPc Name: {s.PcName}\nIP Address: {s.IpAddress}\nHWID: {s.HWID}\nWhitelisted: {s.IsWhitelisted}\nBlacklisted: {s.IsBlacklisted}\nLast Seen: {s.LastSeenAt.ToLocalTime().ToString("f")}\n}}"));
                message.Channel.SendMessageAsync($"**Active Sessions:**\n{(string.IsNullOrWhiteSpace(List) ? "No active sessions." : List)}");
            }
            if (argument.Equals("Requests", StringComparison.OrdinalIgnoreCase))
            {
                var List = string.Join('\n', RequestManager.Instance.PendingRequests.Select(r => $"Request Id: {r.RequestId} =>\n{{\nPc Name: {r.PcName}\nIP Address: {r.IpAddress}\nHWID: {r.HWID}\n}}"));
                message.Channel.SendMessageAsync($"**Pending Requests:**\n{(string.IsNullOrWhiteSpace(List) ? "No pending requests." : List)}");
            }
            return Task.CompletedTask;
        }

        private Task HandleConfigCommand(SocketUserMessage message, string? configuration = null, string? value = null)
        {
            if (string.IsNullOrWhiteSpace(configuration) && string.IsNullOrWhiteSpace(value))
            {
                var configText = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
                message.Channel.SendMessageAsync($"**Current Bot Configuration:**\n```json\n{configText}\n```");
                return Task.CompletedTask;
            }
            if (!string.IsNullOrWhiteSpace(configuration) && string.IsNullOrWhiteSpace(value))
            {
                string? existingValue = null;

                foreach (var cfg in Configs)
                {
                    var propInfo = cfg.GetType().GetProperty(configuration);
                    if (propInfo != null)
                    {
                        existingValue = propInfo.GetValue(cfg)?.ToString();
                        break;
                    }
                }
                if (existingValue != null)
                    message.Channel.SendMessageAsync($"Current setting for \'{configuration}\': {existingValue}");
                else
                    message.Channel.SendMessageAsync($"No setting \'{configuration}\' found in files");


                return Task.CompletedTask;
            }
            else if (!string.IsNullOrWhiteSpace(configuration) && !string.IsNullOrWhiteSpace(value))
            {
                foreach (var cfg in Configs)
                {
                    var propInfo = cfg.GetType().GetProperty(configuration);
                    if (propInfo != null)
                    {
                        if (propInfo.GetCustomAttributes(typeof(CommandProperty), false).FirstOrDefault() is not CommandProperty attr || !attr.CommandType.Equals("Config"))
                        {
                            message.Channel.SendMessageAsync($"❌ Configuration setting: {configuration} cannot be changed via this command.");
                            return Task.CompletedTask;
                        }
                        if (propInfo.PropertyType.IsEnum)
                        {
                            var enumTryParse = Enum.TryParse(propInfo.PropertyType, value, out var enumV);
                            propInfo.SetValue(cfg, Convert.ChangeType((propInfo.PropertyType.IsEnum && enumTryParse) ? enumV : value, propInfo.PropertyType));
                        }
                        else
                        {
                            propInfo.SetValue(cfg, Convert.ChangeType(value, propInfo.PropertyType));
                        }
                        message.Channel.SendMessageAsync($"✅ Updated configuration setting: {configuration} to {value}");
                        return Task.CompletedTask;
                    }
                }              
                
            }
            message.Channel.SendMessageAsync($"❌ Configuration setting: {configuration} not found.");
            return Task.CompletedTask;
        }

        private void SaveConfig()
        {
            var configText = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FolderControl.ConfigFilePath, configText);
        }

        private static ServerConfig LoadConfig()
        {
            if (File.Exists(FolderControl.ConfigFilePath))
            {
                return JsonSerializer.Deserialize<ServerConfig>(File.ReadAllText(FolderControl.ConfigFilePath)) ?? new ServerConfig();
            }

            return new ServerConfig();
        }
        private void ReloadConfig()
        {
            Config = LoadConfig();
        }
        private static void DeleteConfig()
        {
            if (File.Exists(FolderControl.ConfigFilePath))
            {
                File.Delete(FolderControl.ConfigFilePath);
            }
        }
        private void OnApplicationExit(object? sender, EventArgs e)
        {
            SaveConfig();
        }

        private static Task HandleWhitelistCommand(SocketUserMessage message, string argument)
        {
            if (string.IsNullOrWhiteSpace(argument))
            {
                message.Channel.SendMessageAsync("❌ Please provide a SessionId to whitelist.");
            }
            var session = SessionManager.Instance.GetSessionById(argument);
            if (session == null)
            {
                message.Channel.SendMessageAsync($"❌ No session found with SessionId: {argument}");
                return Task.CompletedTask;
            }          
           
            session.SetWhitelistStatus(true);
            message.Channel.SendMessageAsync($"✅ Whitelisted session with SessionId: {argument}");
            return Task.CompletedTask;
        }

        private static Task HandleBlacklistCommand(SocketUserMessage message, string argument)
        {
            if (string.IsNullOrWhiteSpace(argument))
            {
                message.Channel.SendMessageAsync("❌ Please provide a SessionId to blacklist.");
            }
            var session = SessionManager.Instance.GetSessionById(argument);
            if (session == null)
            {
                message.Channel.SendMessageAsync($"❌ No session found with SessionId: {argument}");
                return Task.CompletedTask;
            }            
          
            session.SetBlacklistStatus(true);
            message.Channel.SendMessageAsync($"✅ Blacklisted session with SessionId: {argument}");
            return Task.CompletedTask;
        }

        private Task ReadyAsync()
        {
            Console.WriteLine($"Connected as {Client.CurrentUser.Username}#{Client.CurrentUser.Discriminator}");
            return Task.CompletedTask;
        }

        public async Task StartAsync()
        {
            await Client.LoginAsync(TokenType.Bot, _token);
            await Client.StartAsync();
            await Task.Delay(-1); // Keep the bot running
        }

        private Task LogAsync(LogMessage log)
        {
            Console.WriteLine(log.ToString());
            return Task.CompletedTask;
        }

    }
}
