using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using ArcherTools_0._0._1.attributes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.enums;
using ArcherTools_0._0._1.forms.auxiliary;
using static ArcherTools_0._0._1.DirectoryControl;

namespace ArcherTools_0._0._1.classes
{
    [UserAccessible]
    public static class SelectedContainer
    {
        public static ObservableCollection<Container> FilteredContainerList { get; private set; } = new ObservableCollection<Container>();
        public static ObservableCollection<Container> AllContainers { get; set; } = new ObservableCollection<Container>();

        [UserAccessible]
        public static Container? Container
        {
            get => _container;
            set
            {
                var PastContainer = _container;
                _container = value;
                if (_container != PastContainer)
                {
                    SelectedRelease = _container?.GetReleases()?.Count > 0 ? _container.GetReleases()?.First() : null;
                    OnStaticPropertyChanged(nameof(Container));
                }
            }
        }
        public static bool InitDeserializated { get; set; } = false;

        private static Container? _container = null;

        [UserAccessible]
        public static Release? SelectedRelease
        {
            get => selectedRelease;
            set
            {
                selectedRelease = value;
                selectedRelease?.SubscribeAllItemsToEvent();
                OnStaticPropertyChanged(nameof(SelectedRelease));
            }
        }

        private static Release? selectedRelease;

        public static event PropertyChangedEventHandler? StaticPropertyChanged;
        public static void OnStaticPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
            if (propertyName == "SelectedRelease")
            {
                if (Container != null)
                {
                    if (ValidateSelectedContainerAndRelease() == 0)
                    {
                        Container.CalculateStatus();
                    }
                }
            }
        }

        public static void AddContainerToList(Container cont)
        {
            lock (AllContainers)
            {
                bool ContainerExists = false;
                foreach (var container in AllContainers)
                {

                    if (container.Equals(cont))
                    {
                        lock (container)
                        {
                            container.AddRelease(cont.GetReleases().FirstOrDefault());
                            ContainerExists = true;
                        }
                        return;

                    }
                }
                ;

                if (!ContainerExists)
                {
                    AllContainers.Add(cont);
                }

                OnStaticPropertyChanged(nameof(AllContainers));
            }
        }

        public static void ApplyFilter(IList<Container> FilteredList)
        {
            FilteredContainerList = new(FilteredList);
        }

        public static void SelectContainer(Container cont)
        {
            cont.AllowSerialization = false;
            var PastContainer = Container;
            Container = cont;
            if (ValidateSelectedContainerAndRelease() == 0)
            {
                if (string.IsNullOrEmpty(SelectedRelease?.GetContainerLinked()))
                {
                    SelectedRelease?.SetContainerLinked(Container);
                }
                Container?.SubscribeAllReleasesToEvent();
                SelectedRelease?.SubscribeAllItemsToEvent();
                Container?.CalculateStatus();
            }
            cont.AllowSerialization = true;
        }

        public static void SelectRelease(int release_id)
        {
            SelectedRelease = Container?.GetSpecifiedRelease(release_id);
            if (ValidateSelectedContainerAndRelease() == 0)
            {
                if (SelectedRelease?.GetContainerLinked() == null)
                {
                    SelectedRelease?.SetContainerLinked(Container);
                }
                Container?.SubscribeAllReleasesToEvent();
                SelectedRelease?.SubscribeAllItemsToEvent();
            }
        }

        public static void SelectRelease(object? release)
        {
            if (release is Release)
            {
                SelectedRelease = Container?.GetSpecifiedRelease((Release)release); ;
                return;
            }
            Debug.WriteLine("not release");
            Debug.WriteLine(release);
        }

        public static void RemoveContainerFromList(Container container)
        {
            if (AllContainers != null)
            {
                if (Container != null && Container.Equals(container))
                {
                    container.AllowSerialization = false;
                    Container = null;
                    SelectedRelease = null;
                    AllContainers.Remove(container);
                    OnStaticPropertyChanged(nameof(AllContainers));
                }
            }
        }

        public static List<Container> GetContainersByStatus(string status)
        {
            List<Container> FilteredContainers = new List<Container>();
            foreach (var container in AllContainers)
            {
                if (container.GetStatus() == status)
                {
                    FilteredContainers.Add(container);
                }
            }
            return FilteredContainers;
        }

        public static Container? GetContainerById(string container_id)
        {
            return AllContainers.Select(cont => cont).Where(id => id.GetContainerId() == container_id).FirstOrDefault();
        }

        internal static byte ValidateSelectedContainerAndRelease()
        {
            if (Container != null)
            {
                if (SelectedRelease != null)
                {
                    try
                    {
                        Container.GetSpecifiedRelease(SelectedRelease);
                        return (byte)ReturnCodeEnum.ReturnCode.Success;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"The container: {Container?.ToString()} does not have a release nominated: {SelectedRelease}\n{ex.Message}");
                    }

                }
            }
            Debug.WriteLine($"Error validating selected container: {Container?.ToString()}'s release: {SelectedRelease}");
            return (byte)ReturnCodeEnum.ReturnCode.UnknownError;
        }

        internal static async Task<Container?> DeserializeFromFileAsync(string container_id)
        {
            EnsureFolderExists();
            string FilePath = AppContainersFolder;
            var combinedFilePath = Path.Combine(FilePath, container_id);
            if (Directory.Exists(FilePath) && File.Exists(combinedFilePath))
            {

                string json = await File.ReadAllTextAsync(combinedFilePath);
                if (json.Contains("ReleasesAndItems"))
                {
                    return Container.ConvertFromLegacyToNew(JsonSerializer.Deserialize<LegacyContainer>(json));
                }
                else
                {
                    return JsonSerializer.Deserialize<Container>(json);
                }

            }
            else
            {
                throw new FileNotFoundException($"The specified file does not exist within {Path.Combine(FilePath, container_id)}");
            }
        }

        internal static async Task DeserializeAllContainers()
        {
            var files = Directory.GetFiles(AppContainersFolder);
            if (files.Length > 0)
            {
                foreach (var file in files)
                {
                    try
                    {
                        Container? cont = await DeserializeFromFileAsync(file);
                        if (cont != null)
                            cont.AllowSerialization = false;
                        try
                        {
                           cont?.CalculateStatus();
                        }
                        catch (Exception) { }
                        AddContainerToList(cont);
                        if (cont != null)
                            cont.AllowSerialization = true;
                    }
                    catch (Exception ex)
                    {
                        DisplayMessageBox.Show($"Failure to deserialize container {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Debug.WriteLine($"Failure to deserialize container {ex.Message}");
                    }
                }
            }
            InitDeserializated = true;
            AllContainers.Select(x => x.AllowSerialization = true);

        }
    }
}
