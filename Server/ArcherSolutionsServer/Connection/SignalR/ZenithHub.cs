using ArcherSolutionsServer.Connection.Sessions;
using ArcherSolutionsServer.Misc.Extensions;
using ArcherSolutionsServer.Workspace.DataTransferObjects;
using ArcherSolutionsServer.Workspace.Powerhouse;
using ArcherSolutionsServer.Workspace.Zenith;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using ZenithObjects.Attributes;
using static ArcherSolutionsServer.Workspace.Powerhouse.Item;
using Container = ArcherSolutionsServer.Workspace.Powerhouse.Container;

namespace ArcherSolutionsServer.Connection.SignalR
{
    public class ZenithHub : Hub
    {
        public ZenithHub() { }

        public async Task RequestAllContainers()
        {
            List<Container> containers = ContainerManager.Instance.Containers;

            await Clients.Caller.SendAsync("GrabContainers", containers);
        }

        public async Task BroadcastAllContainers()
        {
            var containers = ContainerManager.Instance.Containers;
            Debug.WriteLine(containers.Count);
            Debug.WriteLine("Broadcasted containers");
            await Clients.All.SendAsync("GrabContainers", containers);
        }       

        public async Task RequestCreateContainer(ContainerCreateRequestDTO requestDTO)
        {
            ContainerManager.Instance.CreateContainer(requestDTO);

            var createdContainer = ContainerManager.Instance.Containers.FirstOrDefault(x => x.Receipt == requestDTO.ReceiptId);

            if (createdContainer == null)
                return;

            createdContainer.CreatedBy = SessionManager.Instance?.GetSessionByToken(Context.UserIdentifier)?.PcName ?? "unknown";

            await Clients.All.SendAsync("GetSingleContainer", createdContainer);
        }

        public async Task<Configuration> CalculateConfiguration(string configAsString)
        {
            try
            {
                var cfg = new Configuration(configAsString);

                return await Task.FromResult(cfg);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] Error during attempt to calculate a configuration: {configAsString}, {ex.Message}");
                return await Task.FromResult(new Configuration());
            }
        }

        public void UpdatePendingContainer(string receiptId, string propertyName, object value)
        {
            try
            {
                var pendingContainer = PendingContainerManager.Instance.GetPendingContainerById(receiptId, Context.UserIdentifier);

                if (pendingContainer != null && !string.IsNullOrWhiteSpace(propertyName))
                {
                    var property = pendingContainer.GetType().GetProperty(propertyName);

                    if (property != null && property.CanWrite)
                    {
                        if (value is JArray)
                        {
                            var list = value.ToStringList();
                            property?.SetValue(pendingContainer, list);
                        }
                        else
                            property?.SetValue(pendingContainer, value);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error {ex.Message} has occurred while updating pending receipt: {receiptId}, property: {propertyName}, value: {value}");
            }
        }

        public void UpdateContainer(int id, string propertyName, object value)
        {
            try
            {
                if (propertyName == "Releases")
                    return;

                var container = ContainerManager.Instance.GetContainerById(id);

                if (container != null && !string.IsNullOrWhiteSpace(propertyName))
                {
                    var property = container.GetType().GetProperty(propertyName);
                    if (property != null && property.CanWrite && property.GetCustomAttribute<ServerOnly>() == null)
                    {
                        if (value is JArray)
                        {
                            var list = value.ToStringList();
                            property?.SetValue(container, list);
                        }
                        else
                        {
                            var convValue = Convert.ChangeType(value, property.PropertyType);
                            property?.SetValue(container, convValue);
                            Debug.WriteLine($"Set container value: {value}");
                        }
                        }
                    }
                }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error {ex.Message} has occurred while updating receipt of internal ID: {id}, property: {propertyName}, value: {value}");
            }
        }

        public void UpdateRelease(int containerId, int releaseId, string propertyName, object value)
        {
            try
            {
                var release = ContainerManager.Instance.GetContainerById(containerId)?.Releases.FirstOrDefault(x => x.GetId() == releaseId);

                if (release != null && !string.IsNullOrWhiteSpace(propertyName))
                {
                    var property = release.GetType().GetProperty(propertyName);
                    if (property != null && property.CanWrite && property.GetCustomAttribute<ServerOnly>() == null)
                    {
                        if (value is JArray)
                        {
                            var list = value.ToStringList();
                            property?.SetValue(release, list);
                        }
                        else
                        {
                            var convValue = Convert.ChangeType(value, property.PropertyType);
                            property?.SetValue(release, convValue);
                            Debug.WriteLine($"Set release value: {value}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error {ex.Message} has occurred while updating release of internal ID: {releaseId}, belonging to receipt of internal ID: {containerId}, property: {propertyName}, value: {value}");
            }
        }

        public void UpdateItem(int releaseId, int itemId, string propertyName, object value)
        {
            
            var release = ContainerManager.Instance.ReleaseLookup.GetValueOrDefault(releaseId);
            foreach (var it in ContainerManager.Instance.ItemLookup)
            {
                Debug.WriteLine($"Item ID: {it.Key}");
            }

            if (release == null)
                return;

            Debug.WriteLine("Received request");
            try
            {
                var item = release.Items.FirstOrDefault(x => x.Id == itemId);
                if (item != null && !string.IsNullOrWhiteSpace(propertyName))
                {
                    Debug.WriteLine("null check passed");
                    var property = item.GetType().GetProperty(propertyName);
                    if (property != null && property.CanWrite && property.GetCustomAttribute<ServerOnly>() == null)
                    {
                        Debug.WriteLine("second null check passed");
                        if (value is JArray jarr)
                        {
                            if (propertyName == nameof(item.Configurations))
                            {
                                var cfgs = jarr.ToObject<List<Configuration>>();
                                if (cfgs != null)
                                    item.Configurations = cfgs;
                            }
                            else
                            {
                                var list = value.ToStringList();
                                property?.SetValue(item, list);
                            }
                        }
                        else
                        {
                            var convValue = Convert.ChangeType(value, property.PropertyType);
                            property?.SetValue(item, convValue);
                            Debug.WriteLine($"Set item value for ID: {itemId} ||| : {value}, property: {propertyName}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error {ex.Message} has occurred while updating item of internal ID: {itemId}, belonging to release of internal ID: {releaseId}, property: {propertyName}, value: {value}");
                Debug.WriteLine(ex.StackTrace);
            }
        }

        public void UpdateConfiguration(int itemId, int cfgId, string propertyName, object value)
        {
            var itemGetSuccess = ContainerManager.Instance.ItemLookup.TryGetValue(itemId, out var item);

            try
            {
                if (itemGetSuccess && item != null)
                {
                    var configuration = item.Configurations.FirstOrDefault(x => x.Id == cfgId);
                    var property = configuration?.GetType().GetProperty(propertyName);
                    if (property?.GetCustomAttribute<ServerOnly>() == null)
                        property?.SetValue(configuration, Convert.ChangeType(value, property.PropertyType));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error {ex.Message} has occurred while updating configuration of internal ID: {cfgId}, belonging to item of internal ID: {itemId}, property: {propertyName}, value: {value}");
                Debug.WriteLine(ex.StackTrace);
            }
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();

            if (string.IsNullOrWhiteSpace(Context.UserIdentifier))
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] A new client attempted to connect to ZenithHub without a valid UserIdentifier: {Context.ConnectionId}");
                Context.Abort();
                return;
            }
            var session = SessionManager.Instance.GetSessionByToken(Context.UserIdentifier);

            if (session == null)
            {
                Console.WriteLine($"[{ServerProperties.GetServerTime()}] A new client attempted to connect to ZenithHub without being authenticated: {Context.ConnectionId}");
                Context.Abort();
                return;
            }

            session.IsSocketConnected = true;
            Console.WriteLine($"[{ServerProperties.GetServerTime()}] A new client has connected to ZenithHub: {session?.PcName}");

            _ = BroadcastAllContainers();

        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var session = SessionManager.Instance.GetSessionByToken(Context.UserIdentifier);

            Console.WriteLine($"[{ServerProperties.GetServerTime()}] Client {session?.PcName} disconnected, cleaning session");

            session?.UpdateLastSeen();

            SessionManager.Instance.RemoveSession(session?.SessionId);

            return base.OnDisconnectedAsync(exception);
        }
    }
}
