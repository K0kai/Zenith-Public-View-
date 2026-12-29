using ArcherSolutionsServer.Workspace.Powerhouse;
using System.Collections.ObjectModel;

namespace ArcherSolutionsServer.Connection.Sessions
{
    public class ZenithSession
    {
        public Session MainSession { get; set; }
        public ObservableCollection<Container> TaskedContainers { get; set; } = [];


        public ZenithSession(Session mainSession)
        {
            MainSession = mainSession;
        }
    }
}
