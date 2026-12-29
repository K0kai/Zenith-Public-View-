namespace ArcherSolutionsServer.Connection.Discord
{
    public class CommandProperty : Attribute
    {
        public string CommandType { get; set; } = "Config";
    }
}
