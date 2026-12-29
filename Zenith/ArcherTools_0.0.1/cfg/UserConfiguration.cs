using System.Reflection;
using System.Xml;
using System.Xml.Serialization;
using ArcherTools_0._0._1.attributes;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.cfg
{
    public class UserConfiguration : ICloneable
    {
        [CloneIgnore]
        public static UserConfiguration? CurrentUserCfg { get; set; }
        public static bool Deserialized { get; private set; } = false;

        [XmlElement(IsNullable = true)]
        public string? ItemClassesFilePath { get; set; }

        [XmlElement("EnableVoiceLine")]
        public bool EnableVoiceLines { get; set; } = false;
        [XmlElement("AutoCreateConfig")]
        public bool AutomaticCreateConfig { get; set; } = false;
        [XmlElement("OverwriteDefault")]
        public bool OverwriteDefault { get; set; } = false;

        public UserConfiguration() { }

        /// <summary>
        /// Deserializes the current Config.xml present in the file path
        /// </summary>
        public static void DeserializeCfg()
        {
            if (Deserialized)
            {
                var dr = MessageBox.Show("Are you sure you want to deserialize your config again?", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dr != DialogResult.Yes)
                {
                    return;
                }
                Deserialized = false;
            }
            var CfgPath = CfgFilepath;
            XmlSerializer serializer = new XmlSerializer(typeof(UserConfiguration));
            using (var fileStream = new FileStream(CfgPath, FileMode.Open))
            {
                if (new FileInfo(CfgPath).Length == 0)
                {
                    return;
                }
                CurrentUserCfg = (UserConfiguration?)serializer.Deserialize(fileStream);
                Deserialized = true;
            }
        }

        /// <summary>
        /// Serializes the calling instance to XML
        /// </summary>
        public void SerializeCfg()
        {
            var CfgPath = CfgFilepath;
            XmlSerializer serializer = new XmlSerializer(typeof(UserConfiguration));
            using (var fileStream = new FileStream(CfgPath, FileMode.Create))
            {
                serializer.Serialize(fileStream, this);
            }
        }

        /// <summary>
        /// Initializes a new instance of UserConfiguration and serializes.
        /// </summary>
        public static void CreateNewCfgFile()
        {
            CurrentUserCfg = new();
            CurrentUserCfg.SerializeCfg();
        }

        /// <summary>
        /// Compares another instance of UserConfiguration's properties with the calling instance's properties, if they are, returns true, otherwise false.
        /// </summary>
        /// <param name="userCfg"></param>
        /// <returns></returns>
        public bool IsConfigurationDifferent(UserConfiguration userCfg)
        {
            if (userCfg == null || this == null)
                return false;

            var UCproperties = GetType()
     .GetProperties(BindingFlags.Public | BindingFlags.Instance)
     .Where(p => p.CanRead && p.CanWrite);
            foreach (var property in UCproperties)
            {

                if (property.GetValue(userCfg) != null && property.GetValue(this) != null)
                {
                    if (!object.Equals(property.GetValue(userCfg), property.GetValue(this)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Clones the calling instance and returns a new object of UserConfiguration with the same property values, but different instances.
        /// </summary>
        /// <returns></returns>
        /// <remarks>Takes into account CloneIgnoreAttribute and static properties</remarks>
        public object Clone()
        {
            var newCfg = new UserConfiguration();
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
                    property.SetValue(newCfg, cloneable.Clone());
                }
                else
                {
                    property.SetValue(newCfg, value);
                }
            }

            return newCfg;
        }

    }
}
