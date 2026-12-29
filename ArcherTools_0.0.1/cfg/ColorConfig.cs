using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.interfaces;
using static ArcherTools_0._0._1.cfg.ColorPreset;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.cfg
{
    [Serializable]
    public class ColorConfig : ISerializableObject, ICloneable, IColorItem
    {
        public static Dictionary<string, string> NormalLanguageToProgram { get; set; } = new() { { "Background Color", "BackColor" }, { "Text Color", "ForeColor" }, { "Border Color", "BorderColor" } };
        public static ColorConfig? CurrentInstance { get; set; }
        public string PresetName { get; set; }
        public Dictionary<string, Color?> LabelColors { get; set; } = new Dictionary<string, Color?>() { { "BackColor", Color.Empty }, { "ForeColor", Color.Empty } };
        public Dictionary<string, Color?> ButtonColors { get; set; } = new Dictionary<string, Color?>() { { "BackColor", Color.Empty }, { "ForeColor", Color.Empty }, { "BorderColor", Color.Empty } };
        public Dictionary<string, Color?> FormColors { get; set; } = new Dictionary<string, Color?>() { { "BackColor", Color.Empty }, { "ForeColor", Color.Empty } };
        public Dictionary<string, Color?> PanelColors { get; set; } = new Dictionary<string, Color?>() { { "BackColor", Color.Empty }, { "ForeColor", Color.Empty } };
        public Dictionary<string, Color?> ListColors { get; set; } = new Dictionary<string, Color?>() { { "BackColor", Color.Empty }, { "ForeColor", Color.Empty } };
        public Font? TextFont { get; set; }
        private string? _fileName;
        [CloneIgnore]
        public string FileName { get => PresetName; set => _fileName = value; }
        private string? _filePath;
        [CloneIgnore]
        public string FilePath { get => Path.Combine(AppColorProfilesFolder, FileName); set => _filePath = value; }
        [CloneIgnore]
        [JsonIgnore]
        public bool ReadOnly { get; protected set; } = false;

        public ColorConfig(string presetName)
        {
            PresetName = presetName;
        }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ColorConfig() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        /// <summary>
        /// Generates default program preset, called upon program launch.
        /// </summary>
        internal static void GenerateDefaults()
        {

            string presetName = "Zenith";
            ColorConfig defaultDark = new ColorConfig(presetName);
            defaultDark.ReadOnly = true;

            defaultDark.LabelColors["BackColor"] = Color.Transparent;
            defaultDark.LabelColors["ForeColor"] = Color.LightGray;

            defaultDark.ButtonColors["BackColor"] = Color.FromArgb(47, 56, 74);
            defaultDark.ButtonColors["ForeColor"] = Color.LightGray;
            defaultDark.ButtonColors["BorderColor"] = Color.FromArgb(150, 54, 54);

            defaultDark.FormColors["BackColor"] = Color.FromArgb(36, 42, 54);
            defaultDark.FormColors["ForeColor"] = Color.LightGray;

            defaultDark.PanelColors["BackColor"] = Color.Transparent;
            defaultDark.PanelColors["ForeColor"] = Color.LightGray;

            defaultDark.ListColors["BackColor"] = Color.FromArgb(40, 40, 45);
            defaultDark.ListColors["ForeColor"] = Color.Lavender;

            ColorPreset initPresetList = new ColorPreset(new List<ColorConfig> { defaultDark });
        }

        public override string ToString()
        {
            return PresetName;
        }

        /// <summary>
        /// Deserializes given .json preset file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        public static object? DeserializeFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file does not exist.", filePath);
            }
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<ColorConfig>(json);
        }

        /// <summary>
        /// Serializes the calling instance to .json, can be awaited.
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="OverrideOptions"></param>
        /// <param name="overwrite"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task SerializeToFileAsync(string FilePath, JsonSerializerOptions? OverrideOptions = null, bool overwrite = true)
        {
            if (File.Exists(FilePath) && !overwrite)
            {
                throw new InvalidOperationException("File already exists and overwrite was disabled for this action.");
            }

            var options = OverrideOptions == null ? new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull

            } : OverrideOptions;
            try
            {
                string json = JsonSerializer.Serialize(this, options);
                Debug.WriteLine($"Serializing {Path.GetFileName(FilePath)}");
                await File.WriteAllTextAsync(FilePath + ".json", json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to serialize {Path.GetFileName(FilePath)}\n{ex.StackTrace}\n{ex.Message}");
            }
        }

        public object Clone()
        {
            var clonedObj = new ColorConfig();

            var properties = GetType()
     .GetProperties(BindingFlags.Public | BindingFlags.Instance)
     .Where(p => p.CanRead && p.CanWrite);

            foreach (var property in properties)
            {
                if (Attribute.IsDefined(property, typeof(CloneIgnoreAttribute)))
                    continue;

                var value = property.GetValue(this);

                if (value is ICloneable cloneable)
                {
                    property.SetValue(clonedObj, cloneable.Clone());
                }
                else
                {
                    property.SetValue(clonedObj, value);
                }
            }

            return clonedObj;
        }
    }

    /// <summary>
    /// Helper class to be able to read and write complex type Color as JSON
    /// </summary>
    public class ColorJsonConverter : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var hex = reader.GetString();
            return ColorTranslator.FromHtml(hex);
        }

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(ColorTranslator.ToHtml(value));
        }
    }

    /// <summary>
    /// Helper class to be able to read and write complex type Font as JSON
    /// </summary>
    public class FontJsonConverter : JsonConverter<Font>
    {
        public override Font Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var fontString = reader.GetString();
            var parts = fontString?.Split(',');
            var family = parts?[0].Trim();
            float size = float.Parse(parts?[1].Replace("pt", "").Trim());
            var style = parts.Length > 2 ? Enum.Parse<FontStyle>(parts[2].Trim()) : FontStyle.Regular;
            return new Font(family, size, style);
        }

        public override void Write(Utf8JsonWriter writer, Font value, JsonSerializerOptions options)
        {
            string fontString = $"{value.FontFamily.Name}, {value.SizeInPoints}pt, {value.Style}";
            writer.WriteStringValue(fontString);
        }
    }
}


