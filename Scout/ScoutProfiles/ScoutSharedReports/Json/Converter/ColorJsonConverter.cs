using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScoutProfiles.Json.Converter
{
    public class ColorJsonConverter : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var hex = reader.GetString();

            if (string.IsNullOrWhiteSpace(hex))
                return Color.Empty;

            return ColorTranslator.FromHtml(hex);
        }

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
        {
            string hex = $"#{value.ToArgb() & 0xFFFFFF:X6}";
            writer.WriteStringValue(hex);
        }
    }
}
