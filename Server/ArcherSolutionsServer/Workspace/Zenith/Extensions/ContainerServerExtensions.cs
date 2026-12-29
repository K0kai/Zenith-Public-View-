using ArcherSolutionsServer.DirectoriesControl;
using ArcherSolutionsServer.Workspace.Powerhouse;

namespace ArcherSolutionsServer.Workspace.Zenith.Extensions
{
    public static class ContainerServerExtensions
    {
        /// <summary>
        /// Deletes a container from the manager and removes its associated file from storage.
        /// </summary>
        /// <param name="manager"></param>
        /// <param name="container"></param>
        public static void EraseContainer(this ContainerManager manager, Container container)
        {
            if (manager.Containers.Contains(container))
            {
                manager.RemoveContainer(container);
                var containerFilePath = Path.Combine(FolderControl.ZenithContainersStorageDirectory, $"{container.Owner}-{container.Receipt}");
                if (File.Exists(containerFilePath))
                {
                    File.Delete(containerFilePath);
                }
            }
        }
        public static void ApprovePendingContainer(this ContainerManager manager, string pendingCtrId, string? requesterId = null)
        {
            var pendingContainer = PendingContainerManager.Instance.GetPendingContainerById(pendingCtrId, requesterId);

            if (pendingContainer != null)
            {
                var trueCtr = pendingContainer.ToContainer();
                manager.AddContainer(trueCtr);
                PendingContainerManager.Instance.RemovePendingContainer(pendingContainer);
            }           
        }

    }
}
