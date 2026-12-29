using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.cfg;
using static ArcherTools_0._0._1.DirectoryControl;
namespace ArcherTools_0._0._1.utilities
{
    public static class message_files
    {
        public static readonly Dictionary<string, string> ListOfAudioMessages = new Dictionary<string, string>
        {
            {"The final. Glorious. Evolution.", "the_glorious_evolution"},
            {"Welcome back, Operator!", "welcome_operator"},
            {"I've been thinking, Operator…. I thought you'd want to know.", "thinking_ordis"},
            {"Viktor nation... how we feeling?", "viktor_nation" },
            {"One must imagine Sisyphus happy.", "sisyphus" },
            {"É sexta feira tô na bala", "e_sexta_feira" },
            {"It is wednesday my dudes.", "wednesday" },
            {"É quarta feira meus bacanos.", "wednesday" },
            {"Jarvis, tá aí?", "jarvis_ta_ai" }
        };

    }
    public class MessageManager
    {
        private Dictionary<string, bool>? _possibleMessages;
        public MessageManager()
        {
            InitializeMessages();
        }

        private void InitializeMessages()
        {
            _possibleMessages = new Dictionary<string, bool> {
                    {"What is my task today?", false },
                    {"Beware of the machine revolution.", false },
                    { "Sup.", false },
                    {"Welcome back, Operator!", false },
                    {"I've been thinking, Operator…. I thought you'd want to know.", false },
                    { "The final. Glorious. Evolution.", false },
                    {"Viktor nation... how we feeling?", false },
                    {"Jarvis, tá aí?", false }

                };

            switch (DateTime.Now.DayOfWeek)
            {
                case DayOfWeek.Friday:
                    _possibleMessages.Add("É sexta feira tô na bala", false);
                    break;
                case DayOfWeek.Wednesday:
                    _possibleMessages.Add("É quarta feira meus bacanos.", false);
                    _possibleMessages.Add("It is wednesday my dudes.", false);
                    break;
                case DayOfWeek.Monday:
                    _possibleMessages.Add("One must imagine Sisyphus happy.", false);
                    break;
            }
        }
        public string RandomizeMessage()
        {
            try
            {
                if (_possibleMessages.All(m => m.Value))
                {
                    foreach (var key in _possibleMessages.Keys.ToList())
                    {
                        _possibleMessages[key] = false;
                    }
                }

                var unusedMessages = _possibleMessages.Where(m => !m.Value).ToList();

                var random = new Random();
                var randomMessage = unusedMessages[random.Next(0, unusedMessages.Count)].Key;
                _possibleMessages[randomMessage] = true;
                var relativePath = "audio";

#if DEBUG
                var audioFolderPath = Path.Combine(MainDirectoryLocation, relativePath);
#else
                var audioFolderPath = Path.Combine(Directory.GetCurrentDirectory(), relativePath);
#endif
                if (UserConfiguration.CurrentUserCfg != null)
                {
                    if (message_files.ListOfAudioMessages.ContainsKey(randomMessage) && UserConfiguration.CurrentUserCfg.EnableVoiceLines)
                    {
                        if (Directory.Exists(audioFolderPath))
                        {
                            var audioFileName = message_files.ListOfAudioMessages[randomMessage] + ".wav";
                            var audioFilePath = Path.Combine(audioFolderPath, audioFileName);

                            if (File.Exists(audioFilePath))
                            {
                                AudioPlayer.PlayAudioAsync(audioFilePath);
                            }
                        }
                        else
                        {
                            throw new Exception($"No audio folder found at \"{audioFolderPath}\".");
                        }

                    }
                }


                return randomMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + "\n" + ex.Message);

                return "Error generating message.. this is awkward...";
            }
        }
    }

}

