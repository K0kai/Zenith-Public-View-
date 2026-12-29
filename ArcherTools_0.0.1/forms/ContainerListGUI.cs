using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Caching;
using System.Text;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.classes.legacy;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.navigation;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.classes;
using ArcherTools_0._0._1.utilities.handlers;
using ArcherTools_0._0._1.utilities.strings;
using Microsoft.Office.Interop.Outlook;
using static ArcherTools_0._0._1.classes.Container;
using static ArcherTools_0._0._1.office.OutlookHandler;
using static ArcherTools_0._0._1.utilities.FormUtilities;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.forms
{
    public partial class ContainerListGUI : Form
    {

        public static Form? InstanceForm;
        public static Form? viewCfgForm;
        public static ContainerListGUI? Instance;
        private static BindingSource containerBs { get; set; } = new BindingSource();
        private static BindingSource filteredContainerBs { get; set; } = new BindingSource();
        private static ObjectCache Cache = MemoryCache.Default;
        private static new Size? DefaultSize;
        private static bool IsExpanded = false;

        public ContainerListGUI(string title)
        {
            InitializeComponent();
            this.Load += ContainerListGUI_Load;
            this.title_Label.Text = title;
            this.VisibleChanged += ContainerListGUI_ShownOrVisible;
            this.Shown += ContainerListGUI_ShownOrVisible;
            this.containerList_listbox.MouseDoubleClick += containerList_Click;
            this.release_cbbox.SelectionChangeCommitted += Release_cbbox_SelectionChangeCommitted;
            SelectedContainer.StaticPropertyChanged += SelectedContainer_StaticPropertyChanged;
        }

        private void SelectedContainer_StaticPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            UpdateSelectedContainer();
            UpdateExpectedSize();
            UpdateSelectedContainerStatus();
            UpdateContainerProgress();
            UpdateSelectedRelease();
            UpdateContainerDocument();
            UpdateSelectedContainerOwner();
        }


        private void Release_cbbox_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (this.containerList_listbox.SelectedItem != null)
            {
                SelectedContainer.SelectRelease(release_cbbox.SelectedItem);
            }
        }

        private void ContainerListGUI_Load(object? sender, EventArgs e)
        {

            ColorConfig? currentPreset = ColorPreset.Instance?.GetCurrentPreset();
            InstanceForm = this.FindForm();
            Instance = this;
            Instance.DropdownTimer.Tick += DropdownTimer_Tick;
            DefaultSize = InstanceForm?.Size;
            InstanceForm!.MinimumSize = new Size(1, DefaultSize!.Value.Height);
            InstanceForm.Size = MinimumSize;
            SetPropertySafely(InstanceForm, "Visible", false);

            FilterInfo_ToolTip.SetToolTip(Instance.filter_TxtBox, "You can filter by property: value (like Owner: BYD).\nOr just by value, like MATU250000 (will show containers or properties that contains MATU250000)");

            filter_TxtBox.TextChanged += Filter_TxtBox_TextChanged;
            InstanceForm!.FormClosed += _instanceForm_FormClosed;
            this.addCtn_btn.Click += addContainer_Clicked;
            this.delCtn_btn.Click += delContainer_Clicked;
            this.Invalidated += ContainerListGUI_Invalidated;

            SelectedContainer.StaticPropertyChanged += SelectedContainer_StaticPropertyChanged;

            foreach (ToolStripMenuItem tsmi in containerMenuStrip.Items)
            {
                tsmi.MouseEnter += ToolStripMenuItem_MouseEnter;
                tsmi.MouseLeave += ToolStripMenuItem_MouseLeave;
            }



            containerBs.DataSource = SelectedContainer.AllContainers;
            filteredContainerBs.DataSource = SelectedContainer.FilteredContainerList;
            SelectedContainer.AllContainers.CollectionChanged += AllContainers_CollectionChanged;
            SelectedContainer.FilteredContainerList.CollectionChanged += FilteredContainerList_CollectionChanged;

            this.containerList_listbox.DataSource = containerBs;
            containerList_listbox.MouseDown += ContainerList_listbox_MouseDown;

            if (SelectedContainer.Container != null)
            {
                UpdateSelectedContainer();
                UpdateContainerProgress();
                UpdateSelectedContainerStatus();
                UpdateSelectedRelease();
                UpdateExpectedSize();
                UpdateContainerDocument();
                UpdateSelectedContainerOwner();
            }
            _ = Dropdown();
            this.Invalidate();

        }



        private void Filter_TxtBox_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                TextBox? textBox = (TextBox?)sender;
                if (textBox != null)
                {
                    if (string.IsNullOrWhiteSpace(textBox.Text) && Instance != null)
                    {
                        Instance!.containerList_listbox.DataSource = SelectedContainer.AllContainers;
                        SelectedContainer.FilteredContainerList.Clear();
                        return;
                    }
                    var userInput = textBox.Text.Trim();
                    var containerList = SelectedContainer.AllContainers;
                    if (userInput.Contains(":"))
                    {
                        var split = userInput.Split(':', 2);
                        var field = split[0].Trim();
                        var value = split[1].Trim();

                        var filtered = containerList.Where(obj =>
                        {
                            var prop = obj.GetType().GetProperty(field, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                            if (prop != null && prop.PropertyType == typeof(string))
                            {
                                var propValue = prop.GetValue(obj) as string;
                                return propValue != null && propValue.Contains(value, StringComparison.OrdinalIgnoreCase);
                            }
                            return false;
                        }).ToList();
                        SelectedContainer.ApplyFilter(filtered);
                    }
                    else
                    {
                        var filtered = containerList.Where(obj =>
                            obj.GetType().GetProperties()
                                .Where(p => p.PropertyType == typeof(string))
                                .Select(p => p.GetValue(obj) as string)
                                .Any(v => v != null && v.Contains(userInput, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                        var deepFilter = containerList.Where(obj =>
                        {
                            foreach (var prop in obj.GetType().GetProperties())
                            {
                                if (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                                {
                                    var genericType = prop.PropertyType.GetGenericArguments()[0];

                                    var list = prop.GetValue(obj) as System.Collections.IEnumerable;
                                    if (list != null)
                                    {
                                        foreach (var item in list)
                                        {
                                            foreach (var innerProp in genericType.GetProperties())
                                            {
                                                var itemValue = innerProp.GetValue(item) as string;
                                                if (!string.IsNullOrEmpty(itemValue) &&
                                                    itemValue.Contains(userInput, StringComparison.OrdinalIgnoreCase))
                                                {
                                                    return true;
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                            return false;
                        }).ToList();
                        filtered.Union(deepFilter);
                        SelectedContainer.ApplyFilter(filtered);
                    }
                    if (Instance != null)
                        Instance!.containerList_listbox.DataSource = SelectedContainer.FilteredContainerList;
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception during container filtering: {ex.Message}");
            }
        }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        private static async Task Dropdown()
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            if (!Instance?.DropdownTimer.Enabled ?? true)
                Instance?.DropdownTimer.Start();
        }

        public void ToggleForm()
        {
            _ = Dropdown();
        }

        private static void DropdownTimer_Tick(object? sender, EventArgs e)
        {
            lock (Instance!)
            {
                if (!IsExpanded)
                {
                    SetPropertySafely(InstanceForm, "Visible", true);
                    while (InstanceForm?.Size.Width <= DefaultSize!.Value.Width)
                    {
                        if (Instance == null || InstanceForm == null)
                        {
                            return;
                        }
                        else
                        {
                            SetPropertySafely(InstanceForm, "Size", new Size(InstanceForm.Size.Width + DefaultSize!.Value.Width / Instance!.DropdownTimer.Interval, DefaultSize.Value.Height));
                        }
                    }
                    Instance.DropdownTimer.Stop();
                }
                if (IsExpanded)
                {
                    while (InstanceForm?.Size.Width > InstanceForm?.MinimumSize.Width)
                    {
                        if (Instance == null || InstanceForm == null)
                        {
                            return;
                        }
                        else
                        {
                            SetPropertySafely(InstanceForm, "Size", new Size(InstanceForm.Size.Width - DefaultSize!.Value.Width / Instance!.DropdownTimer.Interval, DefaultSize.Value.Height));
                        }

                    }
                    Instance.DropdownTimer.Stop();
                    SetPropertySafely(InstanceForm, "Visible", false);
                }
            }
            IsExpanded = IsExpanded.Invert();
            return;
        }

        private void AllContainers_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            containerBs.ResetBindings(true);
        }

        private void FilteredContainerList_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            filteredContainerBs.ResetBindings(true);
        }

        //feat. GPT
        private void ContainerList_listbox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ListBox? listBox = sender as ListBox;
                // Check if the mouse is over a valid item in the ListBox
                int index = listBox!.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches)
                {
                    // Set the selected index based on the right-clicked item
                    listBox.SelectedIndex = index;
                    listBox.SelectedItem = listBox.Items[index];
                    SelectedContainer.SelectContainer((Container)listBox.SelectedItem);
                    // Show the context menu at the mouse location
                    containerMenuStrip.Show(listBox, e.Location);
                }
            }
        }
        // 

        private void ContainerListBox_MeasureItem(object? sender, MeasureItemEventArgs e)
        {
            ListBox listbox = (ListBox)sender!;
            e.ItemHeight = (int)listbox.Font.GetHeight(e.Graphics) + 4; // Set the item height to the font height plus some padding
        }

        private void ContainerListBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            ListBox listBox = (ListBox)sender!;
            if (e.Index < 0 || e.Index >= listBox.Items.Count)
                return;


            Brush mybrush = Brushes.WhiteSmoke;

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                mybrush = Brushes.LightYellow;
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(255, 150, 54, 54)), e.Bounds); // Fill with red
            }
            else
            {
                e.DrawBackground(); // Only draw default background for unselected items
            }

            var item = listBox.Items[e.Index];
            string text = item?.ToString() ?? string.Empty;

            e.Graphics.DrawString(text, e.Font, mybrush, e.Bounds);
            e.DrawFocusRectangle();
        }



        private void _instanceForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Instance?.Dispose();
            InstanceForm?.Dispose();
            Instance = null;
            InstanceForm = null;
        }

        public void UpdateAll()
        {
            UpdateSelectedContainer();
            UpdateContainerProgress();
            UpdateSelectedContainerStatus();
            UpdateSelectedRelease();
            UpdateExpectedSize();
            UpdateContainerDocument();
            UpdateSelectedContainerOwner();
        }

        internal void ClearContainerList()
        {
            containerList_listbox.DataSource = null;
            containerBs.DataSource = null;
            containerList_listbox.Items.Clear();
            containerBs.DataSource = SelectedContainer.AllContainers;
            containerList_listbox.DataSource = containerBs;
            containerBs.ResetBindings(false);
        }

        private void ContainerListGUI_Invalidated(object? sender, InvalidateEventArgs e)
        {
            UpdateContainerList();
            UpdateSelectedContainer();
            UpdateSelectedContainerOwner();
        }

        private static void UpdateSelectedContainerStatus()
        {
            if (InstanceForm != null)
            {
                if (SelectedContainer.Container != null && SelectedContainer.SelectedRelease != null)
                {
                    SetPropertySafely(Instance?.status_lbl, "Text", Instance?.status_lbl.Text.Split(':')[0] + $": {SelectedContainer.Container.GetStatus()}");
                }
            }
        }

        private static void UpdateSelectedContainerOwner()
        {
            if (InstanceForm != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                {
                    SetPropertySafely(Instance?.owner_Lbl, "Text", Instance?.owner_Lbl.Text.Split(':')[0] + $": {SelectedContainer.Container!.Owner}");
                    Debug.WriteLine(SelectedContainer.Container.Owner);
                }
            }
        }

        private static void UpdateSelectedRelease()
        {
            if (InstanceForm != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                {
                    var currentContainer = SelectedContainer.Container;
                    var currentRelease = SelectedContainer.SelectedRelease;
                    currentRelease!.OnPropertyChangedEvent += CurrentRelease_OnPropertyChangedEvent;
                    SetPropertySafely(Instance?.release_cbbox, "SelectedIndex", Instance?.release_cbbox.Items.IndexOf(currentContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease)));
                    UpdateContainerProgress();
                }
                else
                {
                    InvokeMethodSafely(Instance?.release_cbbox, "ResetText", null);
                }
            }
        }

        private static void CurrentRelease_OnPropertyChangedEvent(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            UpdateContainerProgress();
            UpdateExpectedSize();
        }

        private static void UpdateContainerProgress()
        {
            if (Instance != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                {
                    var currentContainer = SelectedContainer.Container;
                    var progress = currentContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).GetReceivingProgress();
                    SetPropertySafely(Instance.progress_lbl, "Text", Instance.progress_lbl.Text.Split(':')[0] + $": {(int?)(progress * 100)}%");
                }
            }
        }

        private static void UpdateContainerDocument()
        {
            if (Instance != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                {
                    var currentRelease = SelectedContainer.SelectedRelease;
                    var currentDocument = currentRelease?.ScanFilePath;

                    SetPropertySafely(Instance.scanDocument_lbl, "Text", Instance.scanDocument_lbl.Text.Split(':')[0] + $": {(string.IsNullOrEmpty(currentDocument) ? "None" : Path.GetFileNameWithoutExtension(currentDocument))}");

                }
            }
        }

        private static void UpdateExpectedSize()
        {
            if (Instance != null)
            {
                if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                {
                    SetPropertySafely(Instance.size_lbl, "Text", Instance.size_lbl.Text.Split(':')[0] + $": {SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).GetTotalSize()} Items");
                }
                else
                {
                    SetPropertySafely(Instance.size_lbl, "Text", Instance.size_lbl.Text.Split(':')[0] + ":");
                }
            }
        }

        private static void UpdateSelectedContainer()
        {
            if (Instance != null && InstanceForm != null)
            {
                Control[] findlbl = InstanceForm.Controls.Find("selectCtn_lbl", true);
                Label selectedLabel = (Label)findlbl[0];
                if (SelectedContainer.Container != null)
                {
                    SelectedContainer.Container.PropertyChanged += Container_PropertyChanged;
                    selectedLabel.Text = selectedLabel.Text.Split(':')[0] + $": {SelectedContainer.Container.ToString()}";
                    var selectedContainer = SelectedContainer.Container;
                    InvokeMethodOnPropertySafely(Instance.release_cbbox, "Items", "Clear", null);
                    foreach (var release in selectedContainer.GetReleases())
                    {
                        InvokeMethodOnPropertySafely(Instance.release_cbbox, "Items", "Add", release);
                    }
                }
                else
                {
                    selectedLabel.Text = selectedLabel.Text.Split(':')[0] + $": Nothing.";
                    InvokeMethodOnPropertySafely(Instance.release_cbbox, "Items", "Clear", null);
                    SetPropertySafely(Instance.release_cbbox, "SelectedItem", null);
                    SetPropertySafely(Instance.status_lbl, "Text", "Status: ");

                }
                UpdateExpectedSize();
            }
        }

        private static void Container_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            UpdateExpectedSize();
            UpdateContainerProgress();
            UpdateSelectedContainerStatus();
            UpdateContainerDocument();
        }

        internal static void UpdateContainerList()
        {
            containerBs.ResetBindings(false);
        }


        private void ContainerListGUI_ShownOrVisible(object? sender, EventArgs e)
        {
            var containerListForm = InstanceForm;
            if (containerList_listbox != null)
            {
                if (containerListForm?.Visible ?? false)
                {
                    containerListForm.Invalidate();
                }
            }
        }

        private void containerList_Click(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (sender?.GetType() == typeof(ListBox))
                {
                    var listbox = (ListBox)sender;
                    if (listbox.SelectedItem != null)
                    {
                        SelectedContainer.SelectContainer((Container)listbox.SelectedItem);
                        Debug.WriteLine(SelectedContainer.Container?.ToString());
                    }
                }
            }
        }

        private void addContainer_Clicked(object? sender, EventArgs e)
        {
            var boxNames = new List<string> { "Container", "Release", "Owner" };
            var cachedList = Cache.Get("PreviousContainersInfo") as List<string>;
            var DR = DynamicInputBoxForm.Show("Please enter the container code, release (in number) and owner", boxNames, cachedList, true);
            var dibf = DR.Values;
            var isValid = true;
            if (dibf != null)
                Cache.Set("PreviousContainersInfo", dibf, new CacheItemPolicy { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(5) });

            if (DR.DialogResult != DialogResult.OK)
                return;

            if (dibf != null && dibf.Count == 3)
            {
                foreach (var thing in dibf)
                {
                    if (boxNames.Contains(thing) || string.IsNullOrEmpty(thing))
                    {
                        isValid = false;
                    }
                }
                if (isValid)
                {
                    ConcurrentDictionary<int, LegacyItem> itemList = new ConcurrentDictionary<int, LegacyItem>();
                    try
                    {
                        var release = new Release();
                        release.SetReleaseId(dibf[1].ToUpper());
                        var newCtn = new Container(dibf[0].ToUpper(), dibf[2].ToUpper(), new List<Release>() { release }) { AllowSerialization = true };
                        newCtn.CalculateStatus();
                        SelectedContainer.AddContainerToList(newCtn);
                    }
                    catch (System.Exception ex)
                    {
                        if (ex is InvalidDataException)
                        {
                            DisplayMessageBox.Show("The release you entered is not a recognized release id, please try another.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Debug.WriteLine($"Failed to create container: {ex.Message}");
                            return;
                        }

                        Debug.WriteLine($"Failed to create container: {ex.Message}\n{ex.StackTrace}");
                        DisplayMessageBox.Show("Failed to create container. Please check the input and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void delContainer_Clicked(object? sender, EventArgs e)
        {
            Control[]? FindBox = InstanceForm?.Controls.Find("containerList_listbox", true);

            if (FindBox != null && FindBox.Length > 0)
            {
                ListBox? listBox = (ListBox?)FindBox[0];

                if (SelectedContainer.Container != null)
                {
                    var currentSelectedContainer = SelectedContainer.Container;
                    DialogResult dr = DisplayMessageBox.Show($"Are you sure you want to delete {currentSelectedContainer.ToString()}?\nThis action is irreversible.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {
                        classes.Container.DeleteContainerFile(currentSelectedContainer);
                        SelectedContainer.RemoveContainerFromList(currentSelectedContainer);
                    }
                }
            }
        }

        private void viewCfg_btn_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.Container != null && SelectedContainer.SelectedRelease != null)
            {
                ContainerContentsGUI viewContainerGUI = new ContainerContentsGUI(SelectedContainer.Container);
                viewContainerGUI.ShowDialog(this);
            }
        }

        private void generateReport_Btn_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                ContainerReport ctnReport = new ContainerReport(SelectedContainer.Container, SelectedContainer.SelectedRelease!.GetReleaseId());
                ctnReport.GenerateReport();
            }
            else
            {
                DisplayMessageBox.Show("Could not validate container and release.\nPlease try reselecting.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getEmail_btn_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() != 0)
            {
                DisplayMessageBox.Show("Please select a container and release first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ContainerReport ctnReport = new ContainerReport(SelectedContainer.Container, SelectedContainer.SelectedRelease!.GetReleaseId());
            EnsureInboxExplorerOpen();
            WindowHandler.SetForegroundWindow(Handle);
            var message = ctnReport.GetEmailFromProfile().Result;
            try
            {
                DisplayForwardSelectedEmail(message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Interop failed: " + ex.Message);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.Container != null)
            {
                var currentSelectedContainer = SelectedContainer.Container;
                DialogResult dr = DisplayMessageBox.Show($"Are you sure you want to delete {currentSelectedContainer.ToString()}?\nThis action is irreversible.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    SerializationHandler.RemoveFromQueue(currentSelectedContainer);
                    classes.Container.DeleteContainerFile(currentSelectedContainer);
                    SelectedContainer.RemoveContainerFromList(currentSelectedContainer);

                }
            }
        }

        private void ToolStripMenuItem_MouseLeave(object? sender, EventArgs e)
        {
            ToolStripMenuItem? toolStripMenuItem = sender as ToolStripMenuItem;
            toolStripMenuItem!.ForeColor = Color.WhiteSmoke;
        }
        private void ToolStripMenuItem_MouseEnter(object? sender, EventArgs e)
        {
            ToolStripMenuItem? toolStripMenuItem = sender as ToolStripMenuItem;
            toolStripMenuItem!.ForeColor = Color.Black;
        }
        private void clearToolStripMenuItem_Click(object? sender, EventArgs e)
        {
        }

        private void itemsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (SelectedContainer.Container != null && SelectedContainer.SelectedRelease != null)
            {
                SelectedContainer.Container.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ClearAllItems();
                SelectedContainer.Container.CalculateStatus();
            }
        }

        private void configurationsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var CurrentContainer = SelectedContainer.Container;
                CurrentContainer?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ClearAllConfigurations();
                CurrentContainer?.CalculateStatus();
            }
        }

        private void markAsReceivedToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var selCont = SelectedContainer.Container;
                var selRel = SelectedContainer.SelectedRelease;
                foreach (var item in selRel?.Items ?? new List<Item>())
                {
                    if (item.GetFlag("was_received"))
                    {
                        item.SetFlag("was_received", false);
                    }
                    else
                    {
                        item.SetFlag("was_received", true);
                    }
                }
            }
        }

        private void copyConfigurationsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var GetConfigurations = SelectedContainer.Container?.GetSpecifiedRelease(SelectedContainer.SelectedRelease).ObservableItems.First().GetConfiguration().GetAsStrings();
            var the_string = string.Empty;
            foreach (var kvp in GetConfigurations ?? new())
            {
                the_string += kvp.Key + ": " + kvp.Value + " ";
            }
            the_string += " ";
            Clipboard.SetText(the_string);
        }

        private void attachEmailToolStripMenuItem_Click(object? sender, EventArgs e)
        {


        }

        private async void renameToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            while (true)
            {
                var rename_dialog = DynamicInputBoxForm.Show("Please enter the new name for the container", new List<string>() { "Rename Container" }, null, true);
                var rename_result = rename_dialog.Values;
                if (rename_dialog.DialogResult == DialogResult.OK)
                {
                    var newName = rename_result[0];
                    foreach (var ctn in SelectedContainer.AllContainers)
                    {
                        if (ctn.ToString()?.Equals(newName) ?? false)
                        {
                            DisplayMessageBox.Show("Container with this name already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                    }
                    if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0 && await (SelectedContainer.Container!.RenameContainer(newName)))
                    {
                        break;
                    }


                }
                else
                {
                    DisplayMessageBox.Show("Invalid name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }

            }
        }

        private void getFormattedConfigurationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                StringBuilder stringBuilder = new StringBuilder();
                var currentRelease = SelectedContainer.SelectedRelease;
                var Lines = currentRelease?.Items;
                if (Lines != null)
                {
                    foreach (var line in Lines)
                    {
                        line.Configurations.Sort((x, y) => x.IsDefault.CompareTo(y.IsDefault));
                        stringBuilder.Append($"[{line.Line}] => [ {line.ItemCode} ] =>");

                        for (int i = 0; i < line.Configurations.Count; i++)
                        {
                            stringBuilder.Append($" {{{line.Configurations[i].ToString()}}}{(i == line.Configurations.Count - 1 ? "" : ",")}");
                        }
                        stringBuilder.Append(Environment.NewLine);

                    }
                }
                ClipboardHelper.SetClipboardData(stringBuilder.ToString());
            }
        }

        private void markAsCompleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var selCont = SelectedContainer.Container;
                var selRel = SelectedContainer.SelectedRelease;
                foreach (var item in selRel?.Items ?? new List<Item>())
                {
                    item.SetFlag("was_received", true);
                }
            }
        }

        private void markAsIncompleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var selCont = SelectedContainer.Container;
                var selRel = SelectedContainer.SelectedRelease;
                foreach (var item in selRel?.Items ?? new List<Item>())
                {
                    item.SetFlag("was_received", true);
                }
                for (int i = 0; i < selRel?.Items.Count / 2; i++)
                {
                    selRel?.Items?[i].SetFlag("was_received", false);
                }
            }
        }

        private void markAsStandbyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var selCont = SelectedContainer.Container;
                var selRel = SelectedContainer.SelectedRelease;
                foreach (var item in selRel?.Items ?? new List<Item>())
                {
                    item.SetFlag("was_received", false);
                }
            }
        }

        private void invalidConfigurationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var selRel = SelectedContainer.SelectedRelease;
                var relItems = selRel?.ObservableItems;
                relItems?.RemoveAll(x => x.GetFlag("is_valid") == false);
            }
        }

        private void getRawConfigurationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                StringBuilder stringBuilder = new StringBuilder();
                var currentRelease = SelectedContainer.SelectedRelease;
                var Lines = currentRelease?.Items;
                if (Lines != null)
                {
                    foreach (var line in Lines)
                    {
                        var cfgs = line.Configurations.Where(x => x.CfgOrigin == Configuration.Origin.User).ToList();
                        cfgs = cfgs == null || cfgs.Count <= 0 ? cfgs = line.Configurations : cfgs;
                        cfgs.Sort((x, y) => x.IsDefault.CompareTo(y.IsDefault));

                        for (int i = 0; i < line.Configurations.Count; i++)
                        {
                            stringBuilder.Append($" {line.Configurations[i].ToString()}{(i == line.Configurations.Count - 1 ? "" : ",")}");
                        }
                        stringBuilder.Append(Environment.NewLine);

                    }
                }
                ClipboardHelper.SetClipboardData(stringBuilder.ToString());
            }
        }

        private void importCtn_picbox_Click(object? sender, EventArgs e)
        {
            var importBox = sender as PictureBox;

            SetPropertySafely(importBox, "Enabled", false);

            SetPropertySafely(this, "Cursor", Cursors.WaitCursor);

            ConcurrentBag<object?> ConcurrentMailItems = new ConcurrentBag<object?>();
            ConcurrentBag<PDFContainerResult> ConcurrentContainerSourceList = new();
            Items? ScansFolderItems = null;

            try
            {
                EnsureInboxExplorerOpen();
                WindowHandler.SetForegroundWindow(Handle);
                ScansFolderItems = GetTopLevelFolderItems("Scans");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} trying to access Scans folder\n{ex.StackTrace}");
            }
            var InboxItems = ScansFolderItems != null ? ScansFolderItems.Restrict("[MessageClass] = 'IPM.Note'") : GetInboxItems().Restrict("[MessageClass] = 'IPM.Note'");


            InboxItems.Sort("[ReceivedTime]", true); // Sort by ReceivedTime in descending order
            DateTime startDate = DateTime.Now.AddDays(-7); // Example: last 7 days
            string filter = $"[ReceivedTime] >= '{startDate.ToString("g")}'"; // 'g' format for general date/time

            InboxItems = InboxItems.Restrict(filter);

            InboxItems = InboxItems.Restrict("[FlagStatus] <> 1");

            foreach (MailItem mail in InboxItems)
            {
                if (mail.SenderEmailAddress != null && mail.SenderEmailAddress.Equals("scans@example.com", StringComparison.OrdinalIgnoreCase))
                {
                    if (mail.Attachments.Count > 0)
                    {
                        var attachment = mail.Attachments[1];
                        string tempPath = Path.Combine(Path.GetTempPath(), attachment.FileName);

                        if (!File.Exists(tempPath))
                            attachment.SaveAsFile(tempPath);

                        ConcurrentMailItems.Add(tempPath);
                    }
                }
            }

            InboxItems = GetInboxItems().Restrict("[MessageClass] = 'IPM.Note'");

            InboxItems.Sort("[ReceivedTime]", true); // Sort by ReceivedTime in descending order
            startDate = DateTime.Now.AddDays(-7); // Example: last 7 days
            filter = $"[ReceivedTime] >= '{startDate:g}'"; // 'g' format for general date/time

            InboxItems = InboxItems.Restrict(filter);

            InboxItems = InboxItems.Restrict("[FlagStatus] <> 1");

            foreach (MailItem mail in InboxItems)
            {
                if (mail.Subject != null && mail.Subject.StartsWith("RECEIVING REPORTS", StringComparison.OrdinalIgnoreCase) && mail.SenderEmailAddress != null && mail.SenderEmailAddress.Equals("reports.sender@example.com", StringComparison.OrdinalIgnoreCase))
                {
                    if (mail.Attachments.Count > 0)
                    {
                        foreach (Attachment attachment in mail.Attachments)
                        {
                            string tempPath = Path.Combine(Path.GetTempPath(), attachment.FileName);

                            if (!File.Exists(tempPath))
                                attachment.SaveAsFile(tempPath);

                            ConcurrentMailItems.Add(tempPath);
                        }
                    }
                }
            }

            Thread thread = new Thread(() =>
            {
                int maxThreads = Environment.ProcessorCount / 2; // conservative, prevents CPU 100% lock
                maxThreads = Math.Max(1, maxThreads); // ensure at least one thread

                var options = new ParallelOptions { MaxDegreeOfParallelism = maxThreads };

                Parallel.ForEach<string>(ConcurrentMailItems.Cast<string>(), options, mail =>
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(mail) && File.Exists(mail))
                        {
                            var creationResult = CreateContainersFromPdf(mail);
                            foreach (var hash in creationResult)
                            {
                                ConcurrentContainerSourceList.Add(hash);
                            }
                        }
                    }
                    catch
                    {

                    }
                });

                AutoContainerCreationForm AccForm = new AutoContainerCreationForm("Imported Outlook Containers", "Contents", ConcurrentContainerSourceList);
                AccForm.ShowDialog();
                SetPropertySafely(importBox, "Enabled", true);

                SetPropertySafely(this, "Cursor", Cursors.Default);

                InvokeMethodOnPropertySafely(Instance?.containerList_listbox, "Items", "Refresh", null);
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();


        }

        private void fromSelectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmailSelector emSelec = new EmailSelector();

            void EmSelecMethod()
            {

                if (DisplayListModalBox.Instance != null)
                {
                    DisplayListModalBox.Instance.Close();
                    DisplayListModalBox.Instance.Dispose();
                }
                //Thread attachEmailThread = new Thread(() =>
                //{
                //try
                //{
                ConcurrentBag<object?> ConcurrentMailItems = [];

                var selectedMail = emSelec.CurrentSelection;
                if (selectedMail != null)
                {
                    if (emSelec.AttachmentsAsFileItems != null && emSelec.AttachmentsAsFileItems.Count > 0)
                    {
                        ConcurrentMailItems = [.. emSelec.AttachmentsAsFileItems];
                    }
                }
                else
                {
                    // Debug.WriteLine("is null");
                }


                var DisplayInfo = new DisplayListModalBox("Attach Email", "Email Information:", ConcurrentMailItems.ToList());
                var objectReturn = DisplayInfo.ShowAndGetSelectedObject();
                if (objectReturn != null)
                {
                    if (SelectedContainer.Container != null && SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
                    {
                        if (objectReturn is FileItem FI)
                        {
                            var path = FI.FilePath;
                            SelectedContainer.SelectedRelease!.ScanFilePath = path;
                            emSelec.Dispose();
                        }
                        //Debug.WriteLine(objectReturn.GetType().Name);

                    }
                }
            }

            emSelec.Command = () =>
            {
                EmSelecMethod();
            };

            emSelec.OpenOutlookForSelection();

        }

        private void fromScansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DisplayListModalBox.Instance != null)
            {
                DisplayListModalBox.Instance.Close();
                DisplayListModalBox.Instance.Dispose();
            }
            //Thread attachEmailThread = new Thread(() =>
            //{
            //try
            //{
            ConcurrentBag<object?> ConcurrentMailItems = new ConcurrentBag<object?>();
            Items? ScansFolderItems = null;
            try
            {
                EnsureInboxExplorerOpen();
                WindowHandler.SetForegroundWindow(Handle);
                ScansFolderItems = GetTopLevelFolderItems("Scans");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message} trying to access Scans folder\n{ex.StackTrace}");
            }
            var InboxItems = ScansFolderItems != null ? ScansFolderItems.Restrict("[MessageClass] = 'IPM.Note'") : GetInboxItems().Restrict("[MessageClass] = 'IPM.Note'");


            InboxItems.Sort("[ReceivedTime]", true); // Sort by ReceivedTime in descending order
            DateTime startDate = DateTime.Now.AddDays(-1); // Example: last 7 days
            string filter = $"[ReceivedTime] >= '{startDate.ToString("g")}'"; // 'g' format for general date/time

            InboxItems = InboxItems.Restrict(filter);

            Parallel.ForEach<MailItem>(InboxItems.Cast<MailItem>(), mail =>
            {
                if (mail.SenderEmailAddress != null && mail.SenderEmailAddress.Equals("scans@example.com", StringComparison.OrdinalIgnoreCase))
                {
                    ConcurrentMailItems.Add(mail);
                }
            });
            var DisplayInfo = new DisplayListModalBox("Attach Email", "Email Information:", ConcurrentMailItems.ToList());
            var objectReturn = DisplayInfo.ShowAndGetSelectedMails("[MessageClass] = 'IPM.Note' AND [ReceivedTime] >= '/dt:g'", "[ReceivedTime]", true, "scans@example.com", ScansFolderItems != null ? "Scans" : null);
            if (SelectedContainer.Container != null && SelectedContainer.ValidateSelectedContainerAndRelease() == 0)
            {
                var mail = objectReturn;
                if (mail != null)
                {
                    mail.Attachments[mail.Attachments.Count > 0 ? 1 : 0].SaveAsFile(Path.GetTempPath() + mail.Attachments[mail.Attachments.Count > 0 ? 1 : 0].FileName);
                    var path = Path.GetTempPath() + mail.Attachments[mail.Attachments.Count > 0 ? 1 : 0].FileName;
                    SelectedContainer.SelectedRelease!.ScanFilePath = path;
                }
            }
        }

        private void closeContainerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }

    /*catch (Exception ex)
{
MessageBox.Show($"Failed to attach email to container: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
});
attachEmailThread.SetApartmentState(ApartmentState.STA);
attachEmailThread.Start();*/
}





