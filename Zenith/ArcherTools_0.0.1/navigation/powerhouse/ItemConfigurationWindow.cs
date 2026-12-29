using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.controllers;
using static ArcherTools_0._0._1.navigation.powerhouse.PowerHouseNavigation;

namespace ArcherTools_0._0._1.navigation.powerhouse
{
    public static class ItemConfigurationWindow
    {
        /// <summary>
        /// The result of Zenith's attempt of configuration creation process in PowerHouse's Item Configuration Window.
        /// </summary>
        public class ConfigCreationResult
        {
            public bool Success { get; set; }
            public string? ErrorMessage { get; set; }
            public Item? ProvidedItem { get; set; }
            public ConfigCreationResult(bool success, string? errorMessage = null, Item? providedItem = null)
            {
                Success = success;
                ErrorMessage = errorMessage;
                ProvidedItem = providedItem;
            }
            public ConfigCreationResult()
            {
                Success = false;
                ErrorMessage = null;
                ProvidedItem = null;
            }
            public override string ToString()
            {
                return Success ? "Configuration created successfully." : $"Error: {ErrorMessage}";
            }
        }

        /// <summary>
        /// Config creation methods in PowerHouse's Item Configuration Window.
        /// </summary>
        public enum CreationMethod
        {
            CreateNew,
            CloneExisting,
        }

        /// <summary>
        /// Creates a new configuration in PWH for the provided configuration, based on the specified method.
        /// </summary>
        /// <param name="config"></param>
        /// <param name="Method"></param>
        /// <param name="FillConfigurations"></param>
        /// <param name="Navigator"></param>
        /// <param name="CancelToken"></param>
        /// <returns></returns>
        public static async Task<ConfigCreationResult> CreateNewConfiguration(Configuration config, CreationMethod Method, bool FillConfigurations = false, PowerHouseMovement? Navigator = null, CancellationToken CancelToken = default)
        {
            var tempItem = new Item
            {
                Configurations = new List<Configuration> { config }
            };
            var result = await CreateNewConfiguration(tempItem, Method, FillConfigurations, Navigator, CancelToken);
            return result;
        }

        /// <summary>
        /// Creates a new configuration in PWH for the specified number of pieces, based on the specified method.
        /// </summary>
        /// <param name="pieces"></param>
        /// <param name="Method"></param>
        /// <param name="FillConfigurations"></param>
        /// <param name="Navigator"></param>
        /// <param name="CancelToken"></param>
        /// <returns></returns>
        public static async Task<ConfigCreationResult> CreateNewConfiguration(int pieces, CreationMethod Method, bool FillConfigurations = false, PowerHouseMovement? Navigator = null, CancellationToken CancelToken = default)
        {
            var tempConfig = new Configuration
            {
                Pieces = pieces,
                CasesPerPallet = 0,
                CasesPerTier = 0,
                PalletWeight = 0,
                PalletHeight = 0,
                PalletWidth = 0,
                PalletDepth = 0,
                CaseWeight = 0,
                CaseHeight = 0,
                CaseWidth = 0,
                CaseDepth = 0,
            };
            return await CreateNewConfiguration(tempConfig, Method, FillConfigurations, Navigator, CancelToken);
        }


        /// <summary>
        /// Creates new configurations for the provided item using the Configurations property, based on the specified method.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="Method"></param>
        /// <param name="FillConfigurations"></param>
        /// <param name="Navigator"></param>
        /// <param name="CancelToken"></param>
        /// <returns></returns>
        public static async Task<ConfigCreationResult> CreateNewConfiguration(Item item, CreationMethod Method, bool FillConfigurations = false, PowerHouseMovement? Navigator = null, CancellationToken CancelToken = default)
        {
            var ConfigCreationResult = new ConfigCreationResult() { ProvidedItem = item };
            var PwhNavigator = Navigator ?? new PowerHouseMovement();
            var ips = PwhNavigator.InputSimulator;
            var Configurations = item.Configurations;

            if (Configurations == null)
            {
                ConfigCreationResult.ErrorMessage = "Item configurations are null.";
                return ConfigCreationResult;
            }
            try
            {
                if (Method == CreationMethod.CreateNew)
                {
                    foreach (var config in Configurations)
                    {
                        CancelToken.ThrowIfCancellationRequested();
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.INSERT);
                        await Delay(BaseDelay, 0.5f);
                        await Task.Delay(500);
                        ips.Keyboard.TextEntry($"{config.Pieces}PC");
                        TabBetween(3);
                        if (config.CasesPerPallet > 0 && FillConfigurations)
                        {
                            ips.Keyboard.TextEntry($"{config.CasesPerPallet}");
                        }
                        TabBetween(1);
                        if (config.CasesPerTier > 0 && FillConfigurations)
                        {
                            ips.Keyboard.TextEntry($"{config.CasesPerTier}");
                        }
                        TabBetween(1);
                        ips.Keyboard.TextEntry($"{config.Pieces}");
                        if (config.IsValid && FillConfigurations)
                        {
                            TabBetween(6);
                            ips.Keyboard.TextEntry($"{config.PalletWeight}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.PalletHeight}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.PalletWidth}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.PalletDepth}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.CaseWeight}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.CaseHeight}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.CaseWidth}");
                            TabBetween(2);
                            ips.Keyboard.TextEntry($"{config.CaseDepth}");
                        }
                        await Task.Delay(500, CancelToken);
                        await Delay(BaseDelay, 0.5f);
                        CancelToken.ThrowIfCancellationRequested();
                        ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);
                        ConfigCreationResult.Success = true;
                    }
                }
                else if (Method == CreationMethod.CloneExisting)
                {
                    foreach (var config in Configurations)
                    {
                        var SetDefault = config.IsDefault;
                        try
                        {
                            var ClickResult = PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.UpperTab, "Icon_CloneItem", new Point(5, 1));
                        }
                        catch
                        {
                            ConfigCreationResult.Success = false;
                            ConfigCreationResult.ErrorMessage = "Failed to click on 'Clone Item' button.";
                            return ConfigCreationResult;
                        }
                        await Delay(BaseDelay, 0.5f);
                        await Task.Delay(750, CancelToken);
                        TabBetween(2);
                        ips.Keyboard.TextEntry($"{config.Pieces}PC");
                        if (!SetDefault)
                        {
                            PWHMoveTo(PWHLocationsOnScreen.ItemConfigurationCloneCfgWindow, new Point(105, 97), 0.6);
                            MouseHandler.MouseClick();
                            TabBetween(1);
                        }
                        TabBetween(!SetDefault ? 0 : 1);
                        CancelToken.ThrowIfCancellationRequested();
                        ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                        var CloneResult = await PowerHouseChecks.CheckForCloneSuccess(CancelToken);
                        if (CloneResult)
                        {
                            ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                            await Delay(BaseDelay, 2.0f);
                            await Task.Delay(2000, CancelToken);
                            var checkRes = await ComplexCheckPieces(config.Pieces.ToString(), new Item(), CancelToken, false);
                            TabBetween(3);
                            if (FillConfigurations)
                            {
                                ips.Keyboard.TextEntry($"{config.CasesPerPallet}");
                                TabBetween(1);
                                ips.Keyboard.TextEntry($"{config.CasesPerTier}");
                            }
                            TabBetween(FillConfigurations ? 1 : 2);
                            ips.Keyboard.TextEntry($"{config.Pieces}");
                            if (FillConfigurations && config.IsValid)
                            {
                                TabBetween(6);
                                ips.Keyboard.TextEntry($"{config.PalletWeight}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.PalletHeight}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.PalletWidth}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.PalletDepth}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.CaseWeight}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.CaseHeight}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.CaseWidth}");
                                TabBetween(2);
                                ips.Keyboard.TextEntry($"{config.CaseDepth}");
                            }
                            await Task.Delay(500, CancelToken);
                            await Delay(BaseDelay, 0.5f);
                            CancelToken.ThrowIfCancellationRequested();
                            ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);

                            await Delay(BaseDelay, 0.4f);
                            var CheckDefaultError = await PowerHouseChecks.NoDefaultConfigError(CancelToken);
                            if (CheckDefaultError)
                            {
                                ips.Keyboard.KeyPress(InputSimulatorEx.Native.VirtualKeyCode.RETURN);
                                await (Delay(BaseDelay, 0.4f));
                                PwhNavigator.PWHClickAt(PowerHouseMovement.PwhImageCategory.Windows, "ItemConfiguration_MainWindow", new Point(132, 68), 0.75);
                                await (Delay(BaseDelay, 0.4f));
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.HOME);
                                await (Delay(BaseDelay, 0.4f));
                                ips.Keyboard.ModifiedKeyStroke(InputSimulatorEx.Native.VirtualKeyCode.CONTROL, InputSimulatorEx.Native.VirtualKeyCode.VK_S);

                            }
                            ConfigCreationResult.Success = true;
                        }
                    }
                }

                return ConfigCreationResult;
            }
            catch (Exception ex)
            {
                ConfigCreationResult.Success = false;
                ConfigCreationResult.ErrorMessage = $"Exception occurred while creating configuration: {ex.Message}";
                return ConfigCreationResult;
            }
        }

    }
}
