using System.ComponentModel;
using System.Diagnostics;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes;
using ArcherTools_0._0._1.utilities.strings;
using static ArcherTools_0._0._1.classes.Container;
using static ArcherTools_0._0._1.utilities.FormUtilities;
using Container = ArcherTools_0._0._1.classes.Container;
namespace ArcherTools_0._0._1.forms.auxiliary
{
    public partial class AutoContainerCreationForm : DraggableFormBase
    {
        public static AutoContainerCreationForm? Instance;
        public BindingList<KeyValuePair<Container, string>> Containers = new();
        public static BindingList<KeyValuePair<Container, string>> RejectedContainers = new();
        private Queue<Action> QueuedUIActions = new Queue<Action>();
        private bool _Debug { get; set; }
        public AutoContainerCreationForm(string title, string subTitle, IEnumerable<PDFContainerResult>? ContainerSourceList = null, bool debug = false)
        {
            _Debug = debug;
            InitializeComponent();
            InitializeTitleLabels(title, subTitle);
            Load += AutoContainerCreationForm_Load;
            if (ContainerSourceList != null)
                SortAndCleanContainerResult(ContainerSourceList);
        }

        private void SortAndCleanContainerResult(IEnumerable<PDFContainerResult> ContainerSourceList)
        {
            var ExistingCounter = 0;
            foreach (var ctn in ContainerSourceList)
            {
                if (!ctn.AlreadyExists)
                {
                    Containers.Add(new KeyValuePair<Container, string>(ctn.Container, ctn.Source));
                }
                else
                {
                    ExistingCounter++;
                }
            }
            if (ExistingCounter > 0)
                QueuedUIActions.Enqueue(() => { SetPropertySafely(finalStatus_lbl, "Text", $"There already {(ExistingCounter > 1 ? "are" : "is")} {ExistingCounter} container{(ExistingCounter > 1 ? "s" : "")} found within the main list."); });
            else
                QueuedUIActions.Enqueue(() => { SetPropertySafely(finalStatus_lbl, "Text", $"No abnormality to report."); });
        }

        private void AutoContainerCreationForm_Load(object? sender, EventArgs e)
        {
            Instance = this;

            Task.Run(() =>
            {
                while (QueuedUIActions.Count > 0)
                {
                    try
                    {
                        var action = QueuedUIActions.Dequeue();
                        action();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"{ex.Message} in the UI queue");
                    }
                }
            });

            foreach (Control ctrl in Controls)
            {
                AttachDragHandlers(ctrl);
            }
            close_Btn.Click += CloseForm;
            Containers.ListChanged += Containers_ListChanged;
            if (_Debug)
                InitializeTestContainer();
            if (!_Debug)
            {
                foreach (var ctn in Containers)
                {
                    CreateNewContainerPanel(ctn.Key, ctn.Value);
                }
            }
            InvokeMethodSafely(Instance, "Activate", null);
        }

        private void Containers_ListChanged(object? sender, ListChangedEventArgs e)
        {
            if (e.ListChangedType == ListChangedType.ItemAdded)
            {
                var newCtn = Containers[e.NewIndex];
                Instance?.CreateNewContainerPanel(newCtn.Key, newCtn.Value);
            }
            if (e.ListChangedType == ListChangedType.ItemDeleted)
            {
                int index = e.NewIndex;

                if (index >= 0 && index < containerBoxFlowPanel.Controls.Count)
                {
                    containerBoxFlowPanel.Controls.RemoveAt(index);
                    Debug.WriteLine($"Removed visual panel at index {index}");
                }
                Debug.WriteLine(index);
            }
            InvokeMethodSafely(Instance?.containerBoxFlowPanel, "Refresh", null);
        }

        public void AddContainer(Container container, string source)
        {
            var newId = container.ContainerId?.Trim();

            bool exists = SelectedContainer.AllContainers.Any(x =>
                string.Equals(x.ContainerId?.Trim(), newId, StringComparison.OrdinalIgnoreCase)) || RejectedContainers.Any(kvp =>
    string.Equals(kvp.Key.ContainerId?.Trim(), newId, StringComparison.OrdinalIgnoreCase)) || Containers.Any(kvp =>
    string.Equals(kvp.Key.ContainerId?.Trim(), newId, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return;
            Debug.WriteLine("sex");
            var kvp = new KeyValuePair<Container, string>(container, source);
            Containers.Add(kvp);
        }

        public static void InitializeTestContainer()
        {
            var ctn = new Container("TESTCTN123", "TEST", new List<Release>() { new Release(1) })
            {
                AllowSerialization = false
            };
            var ctn2 = new Container("TESTCTN321", "TEST2", new List<Release> { new Release(1), new Release(2) })
            {
                AllowSerialization = false
            };
            var ctn3 = new Container("TESTCTN1423", "TEST", new List<Release>() { new Release(1) })
            {
                AllowSerialization = false
            };
            var ctn4 = new Container("TESTCTN3221", "TEST2", new List<Release> { new Release(1), new Release(2) })
            {
                AllowSerialization = false
            };
            var source = "Program";
            Instance?.AddContainer(ctn2, source);
            Instance?.AddContainer(ctn, source);
            Instance?.AddContainer(ctn3, source);
            Instance?.AddContainer(ctn4, source);
        }

        private void ApproveContainer(object? sender, EventArgs e)
        {
            if (sender is PictureBox pictureBox)
            {
                var ctnKvp = Containers.FirstOrDefault(x => x.Key.ToString()?.Trim() == pictureBox.Name.Split('_')[0].Trim());
                if (ctnKvp.Key != null)
                {
                    ctnKvp.Key.AllowSerialization = true;
                    SelectedContainer.AddContainerToList(ctnKvp.Key);
                    Containers.Remove(ctnKvp);
                }
            }
        }

        private void RejectContainer(object? sender, EventArgs e)
        {
            if (sender is PictureBox pictureBox)
            {
                var ctnKvp = Containers.FirstOrDefault(x => x.Key.ToString()?.Trim() == pictureBox.Name.Split('_')[0].Trim());
                if (ctnKvp.Key != null)
                {
                    RejectedContainers.Add(ctnKvp);
                    Containers.Remove(ctnKvp);
                }
            }
        }

        private bool ContainerAlreadyExists(object? ContainerOrProperty)
        {
            if (ContainerOrProperty is string containerId)
            {
                containerId = containerId.Trim();
                var allContainersAny = SelectedContainer.AllContainers.Any(x => x.ContainerId == containerId);
                var thisListContainersAny = Containers.Any(x => x.Key.ContainerId == containerId);
                var thisListRejectedContainersAny = RejectedContainers.Any(x => x.Key.ContainerId == containerId);
                return allContainersAny || thisListContainersAny || thisListRejectedContainersAny;
            }
            if (ContainerOrProperty is Container container)
            {
                var allContainersAny = SelectedContainer.AllContainers.Any(x => x.Equals(container));
                var thisListContainersAny = Containers.Any(x => x.Key.Equals(container));
                var thisListRejectedContainersAny = RejectedContainers.Any(x => x.Key.Equals(container));
                return allContainersAny || thisListContainersAny || thisListRejectedContainersAny;
            }
            else
            {
                throw new InvalidOperationException($"The given object is not an accepted type. {ContainerOrProperty?.GetType().Name}");
            }
        }

        private void ReplaceLabelWithTextBox(object? sender, EventArgs e)
        {
            var labelSender = sender as Label;
            var labelSplitName = labelSender?.Name.Split('_');
            TextBox textBox = new TextBox()
            {
                Name = $"{labelSplitName?[0]}_{labelSplitName?[1]}_txtbox",
                Text = labelSender?.Text.Trim(),
                Location = labelSender.Location,
                Size = labelSender.Size,
                BorderStyle = BorderStyle.None,
                Font = labelSender.Font,
                BackColor = labelSender.BackColor,
                ForeColor = labelSender.ForeColor,
            };

            textBox.Tag = labelSender.Text.Split(':')[0];

            textBox.Leave += TextBox_Leave;
            textBox.KeyDown += TextBox_KeyDown;

            SetPropertySafely(labelSender, "Visible", false);
            labelSender.Parent?.Controls.Add(textBox);

            textBox.Focus();
            textBox.SelectAll();

        }

        private void TextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
            {
                TextBox? tb = sender as TextBox;

                if (tb != null)
                {

                    Label? lbl = (Label?)tb?.Parent?.Controls.Find($"{tb.Name.Split('_')[0]}_{tb.Name.Split('_')[1]}", true).FirstOrDefault();

                    if (lbl != null)
                    {
                        var txtBoxNormalizedText = !tb!.Text.StartsWith(tb.Tag?.ToString(), StringComparison.OrdinalIgnoreCase) ? $"{tb.Tag}: {tb.Text}" : tb.Text;
                        SetPropertySafely(lbl, "Text", txtBoxNormalizedText);
                        SetPropertySafely(tb, "Visible", false);
                        SetPropertySafely(lbl, "Visible", true);
                        tb?.Parent?.Controls.Remove(tb);
                        tb?.Dispose();
                        RenameProperty(lbl, IsUnique: true);
                    }
                }
            }
        }

        private void TextBox_Leave(object? sender, EventArgs e)
        {
            TextBox? tb = sender as TextBox;

            if (tb != null)
            {
                Label? lbl = (Label?)tb?.Parent?.Controls.Find($"{tb.Name.Split('_')[0]}_{tb.Name.Split('_')[1]}", true).FirstOrDefault();

                if (lbl != null)
                {
                    var txtBoxNormalizedText = !tb!.Text.StartsWith(tb.Tag?.ToString(), StringComparison.OrdinalIgnoreCase) ? $"{tb.Tag}: {tb.Text}" : tb.Text;
                    SetPropertySafely(lbl, "Text", txtBoxNormalizedText);
                    SetPropertySafely(tb, "Visible", false);
                    SetPropertySafely(lbl, "Visible", true);
                    tb?.Parent?.Controls.Remove(tb);
                    tb?.Dispose();
                    RenameProperty(lbl, IsUnique: true);
                }
            }
        }

        private void RenameProperty(object? sender, bool IsUnique = false)
        {
            var control = sender as Control;
            if (control != null)
            {
                var ctrlSplitName = control.Name.Split('_');
                if (ctrlSplitName.Length > 0)
                {
                    if (ctrlSplitName.Contains("idLabel"))
                    {
                        var isContainerExist = Instance?.ContainerAlreadyExists(control.Text) ?? true;
                        if (!isContainerExist)
                        {
                            var old_ctnId = Containers.FirstOrDefault(x => x.Key.ToString() == ctrlSplitName[0].Trim()).Key.ToString()?.Trim();
                            var new_ctnId = control.Text.Substring(control.Text.IndexOf(':') + 1).Trim();
                            Containers.FirstOrDefault(x => x.Key.ToString() == ctrlSplitName[0].Trim()).Key.SetContainerId(new_ctnId);
                            foreach (Control ctrl in control.Parent!.Controls)
                            {
                                SetPropertySafely(ctrl, "Name", ctrl.Name.Replace(old_ctnId, new_ctnId));
                            }
                            SetPropertySafely(control.Parent, "Name", control.Parent.Name.Replace(old_ctnId, new_ctnId));
                        }
                    }
                    if (ctrlSplitName.Contains("ownerLabel"))
                    {
                        Containers.FirstOrDefault(x => x.Key.ToString()?.Trim() == ctrlSplitName[0].Trim()).Key.SetOwner(control.Text.Substring(control.Text.IndexOf(':') + 1).Trim());
                    }
                }
            }
        }

        private void CreateNewContainerPanel(Container container, string source)
        {
            Panel mainCtnPanel = new Panel()
            {
                Name = $"{container.ToString()}_panel",
                Size = new Size(172, 151),
                Dock = DockStyle.None,
                Location = new Point(containerBoxFlowPanel.Location.X, containerBoxFlowPanel.Location.Y),
            };
            Label sourceInfoLabel = new Label()
            {
                Name = $"{container.ToString()}_sourceLbl",
                Text = $"Source: {source}",
                Location = new Point(mainCtnPanel.Location.X, mainCtnPanel.Location.Y),
                Font = new Font("Calibri", 9, FontStyle.Underline),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Label containerIdLabel = new Label()
            {
                Name = $"{container.ToString()}_idLabel",
                Text = $"Container: {container.ContainerId}",
                Location = new Point(mainCtnPanel.Location.X, mainCtnPanel.Location.Y),
                Font = new Font("Arial Rounded MT Bold", 8f),
                AutoSize = true,
            };
            Label releaseIdLabel = new Label()
            {
                Name = $"{container.ToString()}_rlsIdLabel",
                Text = $"Release{(container.Releases.Count > 1 ? "s" : "")}: {container.Releases.ProjectReleases()}",
                Location = new Point(mainCtnPanel.Location.X, mainCtnPanel.Location.Y),
                Font = new Font("Arial Rounded MT Bold", 8f),
                AutoSize = true,
            };
            Label ownerLabel = new Label()
            {
                Name = $"{container.ToString()}_ownerLabel",
                Text = $"Owner: {container.Owner}",
                Location = new Point(mainCtnPanel.Location.X, mainCtnPanel.Location.Y),
                Font = new Font("Arial Rounded MT Bold", 8.25f),
                AutoSize = true,
            };
            PictureBox approveButtonBox = new PictureBox()
            {
                Name = $"{container.ToString()}_approveBox",
                Image = Properties.Resources.check,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(16, 16),
                Location = new Point(16, 120),
                Cursor = Cursors.Hand
            };
            PictureBox rejectButtonBox = new PictureBox()
            {
                Name = $"{container.ToString()}_rejectBox",
                Image = Properties.Resources.close,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(16, 16),
                Location = new Point(136, 120),
                Cursor = Cursors.Hand
            };

            approveButtonBox.Click += ApproveContainer;
            rejectButtonBox.Click += RejectContainer;

            mainCtnPanel.Controls.Add(sourceInfoLabel);

            sourceInfoLabel.Dock = DockStyle.Top;
            mainCtnPanel.Controls.Add(containerIdLabel);
            mainCtnPanel.Controls.Add(releaseIdLabel);
            mainCtnPanel.Controls.Add(ownerLabel);
            mainCtnPanel.Controls.Add(approveButtonBox);
            mainCtnPanel.Controls.Add(rejectButtonBox);
            containerIdLabel.DoubleClick += ReplaceLabelWithTextBox;
            ownerLabel.DoubleClick += ReplaceLabelWithTextBox;
            containerIdLabel.Location = new Point(3, 27);
            releaseIdLabel.Location = new Point(containerIdLabel.Location.X + 10, containerIdLabel.Location.Y * 2);
            ownerLabel.Location = new Point(releaseIdLabel.Location.X, (int)Math.Round(releaseIdLabel.Location.Y * 1.5));

            mainCtnPanel.Paint += (s, e) =>
            {
                var panel = (Panel)s!;
                var g = e.Graphics;

                // Define border color and thickness
                Color borderColor = (Color?)ColorPreset.Instance?.GetCurrentPreset()?.ButtonColors["BorderColor"] ?? Color.DarkRed;
                int borderThickness = 2;
                mainCtnPanel.Padding = new Padding(borderThickness + 1);

                using (var pen = new Pen(borderColor, borderThickness))
                {
                    pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                    g.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
            containerBoxFlowPanel.Controls.Add(mainCtnPanel);


        }
    }
}
