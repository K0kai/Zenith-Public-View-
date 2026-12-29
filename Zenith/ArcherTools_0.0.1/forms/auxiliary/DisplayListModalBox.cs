using System.Diagnostics;
using ArcherTools_0._0._1.office;
using Microsoft.Office.Interop.Outlook;
using Label = System.Windows.Forms.Label;
using ListBox = System.Windows.Forms.ListBox;
using Point = System.Drawing.Point;
using Rectangle = System.Drawing.Rectangle;

namespace ArcherTools_0._0._1.forms.auxiliary
{
    public partial class DisplayListModalBox : DraggableFormBase
    {
        public string DisplayTitle { get; set; } = "Display List";
        public string DisplaySubtitle { get; set; } = "Generic";
        public Type? ObjectType { get; set; }
        public List<object?> ObjectsToDisplay { get; set; } = new List<object?>();
        public Dictionary<string, MailItem>? MailItemsToDisplay { get; set; } = new();
        public static DisplayListModalBox? Instance { get; private set; }
        public bool Pinned { get; set; } = false;

        // EMAIL FILTERS
        public static string? Filter { get; set; } = null;
        public static string? SortByFilter { get; set; } = null;
        public static bool SortByDescending { get; set; } = false;
        public static string? Sender { get; set; } = null;
        public static string? FolderName { get; set; } = null;
        // END EMAIL FILTERS


        public DisplayListModalBox(string Title, string Subtitle, List<object?> objectsToDisplay) : base()
        {
            Instance?.Close();
            Instance?.Dispose();

            DisplayTitle = Title;
            DisplaySubtitle = Subtitle;
            InitializeComponent();

            Load += DisplayListModalBox_Load;
            ObjectsToDisplay = objectsToDisplay;
            Instance = this; // Set the static instance to this form

        }

        private void DisplayListModalBox_Load(object? sender, EventArgs e)
        {
            title_Lbl.Text = DisplayTitle;
            subt_Label.Text = DisplaySubtitle;
            if (ObjectsToDisplay.Count > 0)
            {
                if (ObjectsToDisplay.Any(o => o is MailItem mailItem && MailItemsToDisplay != null && !MailItemsToDisplay.ContainsValue(mailItem)))
                {
                    ObjectType = typeof(MailItem);
                    foreach (MailItem? item in ObjectsToDisplay)
                    {
                        if (item == null || item.Attachments.Count == 0)
                            continue;

                        string? attachmentFileName = item?.Attachments[item.Attachments.Count > 0 ? 1 : 0].FileName;

                        if (MailItemsToDisplay == null)
                            continue;

                        string? fileNameToUse = attachmentFileName;
                        int copyIterator = 1;

                        while (MailItemsToDisplay.ContainsKey(fileNameToUse))
                        {
                            fileNameToUse = $"{attachmentFileName} ({copyIterator})";
                            copyIterator++;
                        }

                        Debug.WriteLine($"Adding file: {fileNameToUse}");
                        MailItemsToDisplay.Add(fileNameToUse, item);
                    }
                    foreach (var kvp in MailItemsToDisplay!)
                    {
                        objectListBox.Items.Add($"{kvp.Key}");
                    }
                }
                else
                {
                    ObjectType = ObjectsToDisplay.FirstOrDefault()?.GetType() ?? typeof(object);
                    foreach (var item in ObjectsToDisplay)
                    {
                        objectListBox.Items.Add(item);
                    }
                }
            }
            else
            {
                objectListBox.Items.Add("No items to display.");

            }
            foreach (Control control in this.Controls)
            {
                AttachDragHandlers(control);
            }
            Debug.WriteLine($"ObjectType: {ObjectType?.Name}");


        }

        private void RefreshObjectListBoxMail()
        {
            objectListBox.Items.Clear();
            foreach (var kvp in MailItemsToDisplay!)
            {
                objectListBox.Items.Add($"{kvp.Key}");
            }
            objectListBox.Refresh();
        }

        private void FillMailItemsDictionary(List<MailItem>? items)
        {
            if (items == null || MailItemsToDisplay == null)
            {
                return; // No items to display
            }
            MailItemsToDisplay.Clear(); // Clear previous items
                                        // Clear the ListBox
            Debug.WriteLine($"Adding mails");
            foreach (MailItem? item in items)
            {
                if (item == null || item.Attachments.Count == 0)
                    continue;

                var attachmentFileName = item?.Attachments[item.Attachments.Count > 0 ? 1 : 0].FileName;

                if (MailItemsToDisplay == null)
                    continue;

                string? fileNameToUse = attachmentFileName;
                int copyIterator = 1;

                while (MailItemsToDisplay.ContainsKey(fileNameToUse))
                {
                    fileNameToUse = $"{attachmentFileName} ({copyIterator})";
                    copyIterator++;
                }

                Debug.WriteLine($"Adding file: {fileNameToUse}");
                MailItemsToDisplay.Add(fileNameToUse, item);
            }
        }

        private void ObjectListBox_MeasureItem(object? sender, MeasureItemEventArgs e)
        {
            ListBox listbox = (ListBox)sender!;
            e.ItemHeight = (int)listbox.Font.GetHeight(e.Graphics) + 4; // Set the item height to the font height plus some padding
        }

        private void ObjectListBox_DrawItem(object? sender, DrawItemEventArgs e)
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

        private void ObjectListBox_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (objectListBox.SelectedItem != null)
            {
                var Confirmation = DisplayMessageBox.Show($"Are you sure you want to select '{objectListBox.SelectedItem}'?", "Confirm Selection", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (Confirmation == DialogResult.Yes)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }

        public object? ShowAndGetSelectedObject()
        {           
            if (ShowDialog() == DialogResult.OK)
            {
                if (objectListBox.SelectedItem != null)
                {
                    if (ObjectType == typeof(MailItem))
                    {
                        var getMail = MailItemsToDisplay?.FirstOrDefault(kvp => kvp.Key == objectListBox.SelectedItem.ToString()).Value;
                        Debug.WriteLine($"Returning: {MailItemsToDisplay?.Keys.FirstOrDefault(kvp => kvp == objectListBox.SelectedItem.ToString())}");
                        return getMail ?? null;
                    }
                    return objectListBox.SelectedItem;
                }
            }
            return null;
        }

        public MailItem? ShowAndGetSelectedMails(string filter, string? sortByFilter = null, bool sortByDescending = false, string? sender = null, string? folderName = null)
        {            
            Filter = filter;
            SortByFilter = sortByFilter;
            SortByDescending = sortByDescending;
            Sender = sender;
            FolderName = folderName;
            CreateInboxSortDayBoxes();
            if (ShowDialog() == DialogResult.OK)
            {
                if (objectListBox.SelectedItem != null && MailItemsToDisplay != null)
                {
                    Debug.WriteLine($"{objectListBox.SelectedItem.ToString()}");
                    var selectedMail = MailItemsToDisplay[objectListBox.SelectedItem.ToString()];
                    Debug.WriteLine($"Returning: {objectListBox.SelectedItem.ToString()}");
                    return selectedMail;
                }
            }
            return null;
        }

        private static void CreateInboxSortDayBoxes()
        {
            while (Instance == null || Instance.IsDisposed)
            {
                Thread.SpinWait(15); // Wait for the form to be initialized
            }

            NumericUpDown dayBox = new NumericUpDown
            {
                Name = "dayBox",
                Width = 50,
                Height = 20,
                Location = new Point(10, 10),
                Value = 1,
                Minimum = 0,
                BackColor = Instance?.BackColor ?? Color.White,
                ForeColor = Instance?.ForeColor ?? Color.Black
            };

            Label dayBoxDescriptor = new Label
            {
                Text = "Sort by days:",
                Location = new Point(dayBox.Location.X - 70, dayBox.Location.Y + 2),
                AutoSize = true,
                ForeColor = Instance?.ForeColor ?? Color.Black
            };

            Instance?.bottomPanel.Controls.Add(dayBox);
            Instance?.bottomPanel.Controls.Add(dayBoxDescriptor);

            dayBox.Location = new Point(Instance!.bottomPanel.Width - dayBox.Width - 10, Instance.bottomPanel.Height - dayBox.Height - 10);
            dayBoxDescriptor.Location = new Point(dayBox.Location.X - dayBoxDescriptor.Width - 5, dayBox.Location.Y + 2);

            dayBox.ValueChanged += DayBox_ValueChanged;

            dayBox.BringToFront();
            dayBoxDescriptor.BringToFront();

        }

        private static void DayBox_ValueChanged(object? sender, EventArgs e)
        {
            // Change cursor on UI thread
            Instance?.Invoke(() => Cursor.Current = Cursors.WaitCursor);

            if (Instance == null || Instance.IsDisposed)
            {
                return; // Ensure the instance is valid
            }

            // Disable form on UI thread
            Instance.Invoke(() => Instance.Enabled = false);

            var numericControl = sender as NumericUpDown;
            decimal numericValue = numericControl?.Value ?? 1;
            double daysToSubtract = (double)Math.Ceiling(numericValue);

            var dateTime = DateTime.Now.AddDays(-daysToSubtract);
            var filter = Filter?.Replace("/dt:g", dateTime.ToString("g"));

            Debug.WriteLine($"Filter: {filter}");
            Debug.WriteLine($"SortByFilter: {SortByFilter}");
            Debug.WriteLine($"SortByDescending: {SortByDescending}");
            Debug.WriteLine($"Sender: {Sender}");

            var InboxItems = OutlookHandler.GetSpecificInboxItems(filter, SortByFilter, SortByDescending, Sender, FolderName);

            if (InboxItems != null && Instance != null)
            {
                // DisplayMailItems probably manipulates UI, so call via Invoke
                Instance.FillMailItemsDictionary(new List<MailItem>(InboxItems));
                Instance.Invoke(() => Instance.RefreshObjectListBoxMail());

            }

            if (Instance == null || Instance.IsDisposed)
            {
                return; // Ensure the instance is valid
            }

            // Re-enable form and reset cursor on UI thread
            Instance.Invoke(() =>
            {
                Instance.Enabled = true;
                Cursor.Current = Cursors.Default;
            });
        }

        private void close_Btn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Set the dialog result to Cancel
            this.Close();
            this.Dispose();
        }

        private void ObjectListBox_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is Control control)
            {
                SetControlStyles(control);
                Rectangle borderRectangle = control.ClientRectangle;
                borderRectangle.Inflate(-1, -1); // Thin border
                ControlPaint.DrawBorder3D(e.Graphics, borderRectangle, Border3DStyle.Raised);
            }
        }

        private void SetControlStyles(Control control)
        {
            // Use reflection to access the protected UpdateStyles method
            var updateStylesMethod = typeof(Control).GetMethod("UpdateStyles", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            updateStylesMethod?.Invoke(control, null);
        }
    }
}
