using System.ComponentModel;
using System.Diagnostics;
using ArcherTools_0._0._1.attributes;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.cfg
{
    [Serializable]
    public class ColorPreset : INotifyPropertyChanged
    {
        public static ColorPreset Instance { get; set; } = new();
        private ColorConfig? _selectedPreset;

        public event PropertyChangedEventHandler? PropertyChanged;

        public interface IColorItem { }

        public ColorConfig? SelectedPreset
        {
            get
            {
                return _selectedPreset;
            }
            set
            {
                if (Instance == null)
                {
                    return;
                }
                lock (Instance)
                {
                    if (value != _selectedPreset)
                    {
                        _selectedPreset = value;
                        NotifyPropertyChanged("SelectedPreset");
                    }
                }
            }
        }

        private void NotifyPropertyChanged(string propertyName)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged!;
            if (handler != null) handler(this, e);
            if (SettingsUserControl._instance != null)
            {
                SettingsUserControl._instance.Invalidate();
            }
        }

        public class SerializedPreset : IColorItem
        {
            public string? FilePath { get; set; }
            public string? FileName { get; set; }

            public SerializedPreset(string? filePath)
            {
                FilePath = filePath;
                FileName = Path.GetFileNameWithoutExtension(filePath);
            }

            public void Deserialize()
            {
                var cfg = ColorConfig.DeserializeFromFile(this.FilePath) as ColorConfig;
                Instance?.Presets.Add(cfg);
            }


            public override string? ToString()
            {
                return FileName;
            }
        }
        public List<ColorConfig> Presets { get; internal set; } = new List<ColorConfig>();
        public List<SerializedPreset> SerializedPresets { get; internal set; } = new List<SerializedPreset>();
        [CloneIgnore]
        public BindingList<IColorItem> CombinedSerializedWithPresets { get => GetCombinedSerializedWithUnserialized(); }
        private BindingList<IColorItem> _combinedSerializedWithPresets = new();

        public ColorPreset() { }

        public ColorPreset(List<ColorConfig> presets)
        {
            Presets = presets;
            Instance = this;
        }

        public BindingList<IColorItem> GetCombinedSerializedWithUnserialized()
        {

            foreach (var preset in Presets)
            {
                if (!_combinedSerializedWithPresets.OfType<ColorConfig>().Any(x => x.PresetName == preset.PresetName) && !_combinedSerializedWithPresets.OfType<SerializedPreset>().Any(x => x.FileName == preset.PresetName))
                {
                    _combinedSerializedWithPresets.Add(preset);
                }
            }
            foreach (var serializedPreset in SerializedPresets)
            {
                if (!_combinedSerializedWithPresets.OfType<SerializedPreset>().Any(x => x.FileName == serializedPreset.FileName) && !_combinedSerializedWithPresets.OfType<ColorConfig>().Any(x => x.PresetName == serializedPreset.FileName))
                {
                    _combinedSerializedWithPresets.Add(serializedPreset);
                }
            }

            return _combinedSerializedWithPresets;

        }

        public bool PresetExists(string presetName)
        {
            return CombinedSerializedWithPresets.OfType<ColorConfig>().Any(x => x.PresetName == presetName) || CombinedSerializedWithPresets.OfType<SerializedPreset>().Any(x => x.FileName == presetName);
        }

        public void IdentifySerializedPresets()
        {
            lock (Instance)
            {
                var PresetFolder = AppColorProfilesFolder;

                var PresetFiles = Directory.GetFiles(PresetFolder, "*.json");

                foreach (var File in PresetFiles)
                {
                    var SerializedPreset = new SerializedPreset(File);
                    if (!SerializedPresets.Any(x => x.FileName != SerializedPreset.FileName))
                        SerializedPresets.Add(SerializedPreset);
                }
            }
        }

        public void SetPreset(object? selPreset)
        {
            lock (Instance)
            {
                try
                {
                    if (selPreset == null)
                    {
                        return;
                    }
                    if (selPreset.GetType() == typeof(SerializedPreset))
                    {
                        var serPreset = (SerializedPreset)selPreset;
                        serPreset.Deserialize();
                        SetPreset(serPreset.FileName);
                        return;
                    }
                    if (selPreset.GetType() == typeof(ColorConfig))
                    {
                        if (Presets.Count != 0)
                        {
                            foreach (var preset in Presets)
                            {
                                if (preset == selPreset)
                                {
                                    SelectedPreset = preset;
                                    return;
                                }
                            }
                        }
                    }
                    else if (selPreset.GetType() == typeof(string))
                    {
                        if (Presets.Count != 0)
                        {
                            foreach (var preset in Presets)
                            {
                                if (preset.PresetName == (string)selPreset)
                                {
                                    SelectedPreset = preset;
                                    return;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to set preset.\nReason:{ex.Message}, {ex.StackTrace}");
                }
            }
        }

        public ColorConfig? GetCurrentPreset()
        {
            return SelectedPreset;
        }


    }
}
