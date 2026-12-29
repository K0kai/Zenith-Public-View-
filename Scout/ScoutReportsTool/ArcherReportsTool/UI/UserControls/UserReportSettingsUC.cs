using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using Scout.Connection;
using Scout.Extensions;
using Scout.Shared.Extensions;
using Scout.UI.Forms;
using ScoutProfiles.Attributes;
using ScoutProfiles.Tables;
using ScoutProfiles.User;
using static Scout.Extensions.MathExtension;
using static Scout.Shared.Extensions.FormUtilities;
using static ScoutProfiles.User.EmployeeTopLevel;
using static ScoutProfiles.User.UserReport;
using CheckBox = System.Windows.Forms.CheckBox;
using ExcelColumn = ScoutProfiles.Tables.ExcelColumn;
using TextBox = System.Windows.Forms.TextBox;

namespace Scout.UI.UserControls
{
    public partial class UserReportSettingsUC : UserControl
    {
        public static UserReportSettingsUC Instance { get; set; } = new UserReportSettingsUC();
        public UserReportSettings ReportSettings { get; set; } = new();
        public UserReport UserReport { get; set; } = new();
        public UserReportSettingsUC()
        {
            InitializeComponent();
            Load += UserReportSettingsUC_Load;
        }


        public void InitializeTabs()
        {
            List<DynamicTabButton> TabButtons = TabPagesFlowLayout.Controls.OfType<DynamicTabButton>().ToList();

            foreach (var tabBtn in TabButtons)
            {
                var ctrls = ButtonsFlowPanel.Controls.Cast<Control>().ToList();

                foreach (var ctrl in ctrls)
                {
                    if (ctrl.Name.StartsWith(tabBtn.Pseudonym))
                        tabBtn.AssociatedControls.Add(ctrl);
                }

                tabBtn.Click += (s, e) =>
                {

                    foreach (var ctrl in ctrls)
                    {
                        if (!ctrl.Name.StartsWith("General", StringComparison.OrdinalIgnoreCase))
                            ctrl.Visible = false;
                    }
                    foreach (var associatedCtrl in tabBtn.AssociatedControls)
                    {
                        associatedCtrl.Visible = true;
                    }
                    AdjustControlLocation();
                };
            }

            TabButtons.FirstOrDefault()?.PerformClick();

        }

        private void UserReportSettingsUC_Load(object? sender, EventArgs e)
        {
            mergeAndSumDupesChkBox.CheckedChanged += MergeAndSumDupesChkBox_CheckedChanged;
            repeatOverTimeChkBox.CheckedChanged += RepeatOverTimeChkBox_CheckedChanged;
            warnBeforeRepeatingChkBox.CheckedChanged += WarnBeforeRepeatingChkBox_CheckedChanged;
            frequencyNumericUpDown.ValueChanged += FrequencyNumericUpDown_ValueChanged;

            var form = Instance.FindForm();

            if (form != null)
                form.ResizeEnd += UserReportSettingsUC_SizeChanged;

            NotImplementedTip.SetToolTip(ReportDateTxtBox, "Not implemented yet");
            NotImplementedTip.SetToolTip(repeatOverTimeChkBox, "Not implemented yet");
            NotImplementedTip.SetToolTip(warnBeforeRepeatingChkBox, "Not implemented yet");
            NotImplementedTip.SetToolTip(frequencyNumericUpDown, "Not implemented yet");
            ToolTip toolTip = new() { ToolTipTitle = "Caution", ToolTipIcon = ToolTipIcon.Warning };
            toolTip.SetToolTip(ExtractAndRunReportBtn, "Function is still unstable, use with caution");

            void ImportTablesStrips()
            {
                var sharedAssembly = typeof(ICustomTable).Assembly;
                var Interfaces = new XPerYTable().GetType().GetInterfaces();
                var CustomTblInterface = Interfaces.FirstOrDefault(x => x.Name == nameof(ICustomTable));

                if (CustomTblInterface != null)
                {
                    var ImplementingMembers = sharedAssembly.GetTypes().Where(x => x.GetInterface(nameof(ICustomTable)) != null);

                    foreach (var ImplementingMember in ImplementingMembers)
                    {
                        var contextStripItem = new ToolStripMenuItem(ImplementingMember.Name.SplitCamelCase())
                        {
                            BackColor = TablesContextStrip.BackColor,
                            ForeColor = Color.LightGray,
                            Tag = ImplementingMember.FullName
                        };
                        contextStripItem.Click += CustomTablesStrip_Click;
                        TablesContextStrip.Items.Add(contextStripItem);
                    }
                }

            }
            ImportTablesStrips();
            ToggleSyncTime(true);
            BindDataWhereApplicable();
            Task.Run(() =>
            {
                LoadImageIntoPicBox(ExcelTableStylesPicBox, TableStylePreview.TryGetStyleFilePathFromFolder(ReportSettings.TableStyle.ToString()).Result);
                LoadImageIntoPicBox(ExcelPivotTableStylePicBox, TableStylePreview.TryGetStyleFilePathFromFolder(ReportSettings.PivotTableStyle.ToString(), IsPivot: true).Result);
            });
            InitializeTabs();
            AdjustControlLocation();
        }

        private void CustomTablesStrip_Click(object? sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem toolStrip)
                return;

            AddCustomTable(toolStrip.Tag!.ToString()!);
        }

        private void AddConditionalExpression(ConditionalExpression CE, Control ControlToAdd, int Index)
        {
            var ConditionalExprType = CE.GetType();
            var ConditionalExprProperties = ConditionalExprType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetCustomAttribute<DynamicControlDisplay>() != null);

            foreach (var property in ConditionalExprProperties)
            {
                if (property.PropertyType == typeof(string))
                {
                    var txtBox = new TextBox()
                    {
                        Name = $"{property.Name}_txtbox{Index}",
                        Location = new Point(ControlToAdd.Location.X + 15, ControlToAdd.Location.Y + 5),
                        PlaceholderText = $"{property.Name.SplitCamelCase()}",
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.FromArgb(36, 36, 36),
                        ForeColor = Color.LightGray,
                        Visible = true,
                        Text = property.GetValue(CE)?.ToString() ?? string.Empty,
                        Tag = CE
                    };
                    txtBox.DataBindings.Add("Text", CE, property.Name);
                    ControlToAdd.Controls.Add(txtBox);
                }
                if (property.PropertyType == typeof(bool))
                {
                    var chkBox = new CheckBox()
                    {
                        Name = $"{property.Name}_checkbox{Index}",
                        Location = new Point(ControlToAdd.Location.X + 15, ControlToAdd.Location.Y + 5),
                        Text = $"{property.Name.SplitCamelCase()}?",
                        BackColor = Color.FromArgb(24, 24, 24),
                        ForeColor = Color.LightGray,
                        Visible = true,
                        Checked = (bool?)property.GetValue(CE) ?? false,
                        Tag = CE
                    };
                    chkBox.DataBindings.Add("Checked", CE, property.Name);
                    ControlToAdd.Controls.Add(chkBox);
                }
                if (property.PropertyType.IsEnum)
                {
                    var EnumValues = Enum.GetValues(property.PropertyType);
                    var cbBox = new ComboBox()
                    {
                        Name = $"{property.Name}_combobox{Index}",
                        Location = new Point(ControlToAdd.Location.X + 15, ControlToAdd.Location.Y + 5),
                        BackColor = Color.FromArgb(24, 24, 24),
                        ForeColor = Color.LightGray,
                        Visible = true,
                        DataSource = EnumValues,
                        Tag = CE
                    };
                    cbBox.DataBindings.Add("SelectedItem", CE, property.Name);
                    ControlToAdd.Controls.Add(cbBox);
                }
                if (property.PropertyType == typeof(Color))
                {
                    var colorPicker = new Button()
                    {
                        Name = $"{property.Name}_colorpicker{Index}",
                        Location = new Point(ControlToAdd.Location.X + 15, ControlToAdd.Location.Y + 5),
                        BackColor = (Color?)property.GetValue(CE) ?? Color.White,
                        ForeColor = Color.LightGray,
                        Visible = true,
                        Text = $"{property.Name.SplitCamelCase()}",
                        AutoSize = true,
                        Tag = CE,
                        FlatStyle = FlatStyle.Flat
                    };
                    colorPicker.Click += (s, e) =>
                    {
                        if (s is not Button btn)
                            return;
                        var cd = new ColorDialog();
                        if (cd.ShowDialog() == DialogResult.OK)
                        {
                            btn.BackColor = cd.Color;
                            property.SetValue(CE, cd.Color);
                        }
                    };
                    colorPicker.DataBindings.Add("BackColor", CE, property.Name);
                    ControlToAdd.Controls.Add(colorPicker);
                }
            }
        }

        private void AddCustomTable(string? TypeOfTable = null, ICustomTable? Ct = null)
        {

            if (string.IsNullOrEmpty(TypeOfTable) && Ct == null)
                return;
            else if (string.IsNullOrEmpty(TypeOfTable) && Ct != null)
                TypeOfTable = Ct.GetType().FullName;

            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            Type? ConcreteTypeOfTable = assemblies
         .Select(a => a.GetType(TypeOfTable!))
         .FirstOrDefault(t => t != null);

            Debug.WriteLine($"type of table: {TypeOfTable}");

            if (ConcreteTypeOfTable != null)
            {
                Debug.WriteLine("concrete type not null");
                var queryableControls = Table_CustomTableList.Controls.OfType<Control>().ToList();
                var LastBoxIndex = queryableControls.Count > 0 ? queryableControls.Max(x => x.Name.Split('_').Last().StripStringsFromNumber()) : 0;
                var NextIndex = LastBoxIndex + 1;

                var Properties = ConcreteTypeOfTable.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetCustomAttribute(typeof(DynamicControlDisplay)) != null);
                var newTable = Ct ?? (Ct?.GetType().Assembly.CreateInstance(TypeOfTable!));

                var SeparatorPanel = new Panel()
                {
                    Location = new Point(Table_CustomTableList.Location.X + 15, Table_CustomTableList.Location.Y + 5),
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Bottom,
                    Size = new Size(Table_CustomTableList.ClientSize.Width, 35),
                    Name = $"separatorPanel{NextIndex}"
                };
                Table_CustomTableList.Controls.Add(SeparatorPanel);

                var SeparatorLabel = new Label()
                {
                    AutoSize = true,
                    ForeColor = Color.LightGray,
                    BackColor = Color.Transparent,
                    Text = $"{TypeOfTable!.Split('.').Last().SplitCamelCase()} {NextIndex}",
                    Name = $"separatorLabel{NextIndex}"

                };
                SeparatorPanel.Controls.Add(SeparatorLabel);
                SeparatorLabel.Location = new Point((SeparatorPanel.Size.Width / 2) - SeparatorLabel.Size.Width / 2, (SeparatorPanel.Size.Height / 2) - SeparatorLabel.Height / 2);

                foreach (var Prop in Properties)
                {
                    var ctrl = CreateControlBasedOnProperty(Prop, LastBoxIndex, newTable);
                    Table_CustomTableList.Controls.Add(ctrl);
                }
                /*if (ConditionalExprProp != null)
                {
                    var SeparatorPanel2 = new Panel()
                    {
                        Location = new Point(Table_CustomTableList.Location.X + 15, Table_CustomTableList.Location.Y + 5),
                        BorderStyle = BorderStyle.FixedSingle,
                        Dock = DockStyle.Bottom,
                        Size = new Size(Table_CustomTableList.ClientSize.Width, 35),
                        Name = $"separatorPanel2_{NextIndex}"
                    };
                    Table_CustomTableList.Controls.Add(SeparatorPanel2);
                    var SeparatorLabel2 = new Label()
                    {
                        AutoSize = true,
                        ForeColor = Color.LightGray,
                        BackColor = Color.Transparent,
                        Text = $"Conditional Expression {NextIndex}",
                        Name = $"separatorLabel2_{NextIndex}"

                    };
                    SeparatorPanel2.Controls.Add(SeparatorLabel2);
                    SeparatorLabel2.Location = new Point((SeparatorPanel2.Size.Width / 2) - SeparatorLabel2.Size.Width / 2, (SeparatorPanel2.Size.Height / 2) - SeparatorLabel2.Height / 2);

                    AddConditionalExpression(ConditionalExprProp, Table_CustomTableList, NextIndex);
                }*/
                if (Ct == null)
                    ReportSettings.CustomTables?.Add((ICustomTable)newTable!);

            }
        }

        private void UserReportSettingsUC_SizeChanged(object? sender, EventArgs e)
        {
            AdjustControlLocation();
        }

        private void AdjustControlLocation()
        {
            var form = Instance.FindForm();

            if (form == null)
                return;
            ButtonsFlowPanel.GetControlAspectRatio(out var WidthAR, out var HeightAR);
            ButtonsFlowPanel.Padding = new Padding((int)Math.Round((ButtonsFlowPanel.ClientSize.Width - ButtonsFlowPanel.Controls.OfType<Control>().Where(x => x.Visible).Max(x => x.ClientSize.Width)) * 0.5) - (int)Math.Round((WidthAR + HeightAR) / (decimal)RelativeHundred((uint)(WidthAR))), ButtonsFlowPanel.Padding.Top, ButtonsFlowPanel.Padding.Right, ButtonsFlowPanel.Padding.Bottom);
            TabPagesFlowLayout.GetControlAspectRatio(out var tabWar, out var tabHAr);
            TabPagesFlowLayout.Padding = new Padding((int)Math.Round((TabPagesFlowLayout.ClientSize.Width / 2f - TabPagesFlowLayout.Controls.OfType<Control>().Where(x => x.Visible).Max(x => x.ClientSize.Width) * 2f)) - (int)Math.Round((tabWar + tabHAr) / (decimal)RelativeHundred((uint)(tabWar))), TabPagesFlowLayout.Padding.Top, TabPagesFlowLayout.Padding.Right, TabPagesFlowLayout.Padding.Left);
        }

        private void BindDataWhereApplicable()
        {
            mergeAndSumDupesChkBox.DataBindings.Clear();
            mergeAndSumDupesChkBox.DataBindings.Add("Checked", ReportSettings, nameof(ReportSettings.MergeDuplicatesAndSum));
            repeatOverTimeChkBox.DataBindings.Clear();
            repeatOverTimeChkBox.DataBindings.Add("Checked", ReportSettings, nameof(ReportSettings.RepeatProcess));
            warnBeforeRepeatingChkBox.DataBindings.Clear();
            warnBeforeRepeatingChkBox.DataBindings.Add("Checked", ReportSettings, nameof(ReportSettings.WarnBeforeRestarting));
            frequencyNumericUpDown.DataBindings.Clear();
            frequencyNumericUpDown.DataBindings.Add("Value", ReportSettings, nameof(ReportSettings.FrequencyInSeconds));
            TimePickerTxtBox.DataBindings.Clear();
            TimePickerTxtBox.DataBindings.Add("Text", ReportSettings, nameof(ReportSettings.ActivityTime));
            User_IncludeUsersOutsideListChkBox.DataBindings.Clear();
            User_IncludeUsersOutsideListChkBox.DataBindings.Add("Checked", ReportSettings, nameof(ReportSettings.IncludeUsersNotInList));
            //UsernamesList.MouseWheel += ScrollablePanelMouseWheel;
            ReportDateTxtBox.Text = string.Empty;
            ReportDateTxtBox.DataBindings.Clear();
            var binding = new Binding("Text", ReportSettings, nameof(ReportSettings.ReportTime));
            binding.Format += (s, e) =>
            {
                if (e.DesiredType == typeof(string) && e.Value is DateOnly dt)
                {
                    e.Value = dt.ToString("d", CultureInfo.InvariantCulture);
                }
            };
            binding.Parse += (s, e) =>
            {
                if (e.DesiredType == typeof(DateOnly) && e.Value is string strValue)
                {
                    if (DateOnly.TryParseExact(
         strValue,
         "MM/dd/yyyy",
         CultureInfo.InvariantCulture,
         DateTimeStyles.None,
         out var date))
                    {
                        e.Value = date;
                    }
                }
            };
            ReportDateTxtBox.DataBindings.Add(binding);

        }

        private void ToggleSyncTime(bool MaintainTime = false)
        {
            var control = ReportDateSyncPicBox;
            if (ReportSettings?.SyncTime ?? false)
            {
                control.Image = GraphicsExtensions.ReplaceColorInImage(control.Image, Color.FromArgb(255, 255, 255), Color.Green);
                if (!MaintainTime)
                    ReportSettings.SyncTime = true;
            }
            else
            {
                control.Image = GraphicsExtensions.ReplaceColorInImage(control.Image, Color.Green, Color.FromArgb(255, 255, 255));
                if (!MaintainTime)
                    ReportSettings!.SyncTime = false;
            }
        }

        private void FrequencyNumericUpDown_ValueChanged(object? sender, EventArgs e)
        {
            var numericSender = sender as NumericUpDown;
            ReportSettings.FrequencyInSeconds = (int?)numericSender?.Value ?? 60;
        }

        private void WarnBeforeRepeatingChkBox_CheckedChanged(object? sender, EventArgs e)
        {
            ReportSettings.WarnBeforeRestarting = (sender as CheckBox)?.Checked ?? false;
        }

        private void RepeatOverTimeChkBox_CheckedChanged(object? sender, EventArgs e)
        {
            ReportSettings.RepeatProcess = (sender as CheckBox)?.Checked ?? false;
        }

        private void MergeAndSumDupesChkBox_CheckedChanged(object? sender, EventArgs e)
        {
            ReportSettings.MergeDuplicatesAndSum = (sender as CheckBox)?.Checked ?? false;
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            Main.Instance?.RevertControlChanges();
        }

        private void AddUsername_Click(object sender, EventArgs e)
        {
            AddEmployeeInputs();
        }

        private void RemoveUsername_Click(object sender, EventArgs e)
        {
            RemoveUsernameInputs();
        }

        private void ScrollablePanelMouseWheel(object? sender, MouseEventArgs e)
        {
            if (sender is not ScrollableControl panel)
                return;
            int scrollAmount = 2; // pixels per notch (adjust this)
            panel.AutoScrollPosition = new Point(
                -panel.AutoScrollPosition.X,
                -panel.AutoScrollPosition.Y - e.Delta / 120 * scrollAmount
            );
        }

        private void AddEmployeeInputs(Employee? employee = null)
        {
            var queryableControls = User_UsernamesList.Controls.OfType<TextBox>().ToList();
            var LastBoxIndex = queryableControls.Count > 0 ? queryableControls.Max(x => x.Name.StripStringsFromNumber()) : 1;
            try
            {
                var newEmployee = employee ?? new Employee();
                var empType = newEmployee.GetType();
                var propertiesInfo = empType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var property in propertiesInfo)
                {
                    var ctrl = CreateControlBasedOnProperty(property, LastBoxIndex, newEmployee);
                    User_UsernamesList.Controls.Add(ctrl);
                }
                var SeparatorPanel = new Panel()
                {
                    Location = new Point(User_UsernamesList.Location.X + 15, User_UsernamesList.Location.Y + 5),
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Bottom,
                    Size = new Size(User_UsernamesList.Size.Width, 15),
                    Name = $"separatorPanel{LastBoxIndex + 1}"
                };
                User_UsernamesList.Controls.Add(SeparatorPanel);
                if (!UserReport.Employees.Contains(newEmployee))
                    UserReport.Employees.Add(newEmployee);
            }

            /*
            var lastIndexedTextBox = new txtBox()
            {
                Name = $"username_txtbox{LastBoxIndex + 1}",
                Location = new Point(UsernamesList.Location.X + 15, UsernamesList.Location.Y + 5),
                PlaceholderText = "Username",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(36, 36, 36),
                ForeColor = Color.LightGray,
                Visible = true,
                Text = usernameInput,

            };
            var RealNameTextBox = new txtBox()
            {
                Name = $"realname_txtbox{LastBoxIndex + 1}",
                Location = new Point(UsernamesList.Location.X + 15, UsernamesList.Location.Y + 5),
                PlaceholderText = "Real Name",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(36, 36, 36),
                ForeColor = Color.LightGray,
                Visible = true,
                Text = realnameInput,

            };
            UsernamesList.Controls.Add(lastIndexedTextBox);
            UsernamesList.Controls.Add(RealNameTextBox);
            lastIndexedTextBox.BringToFront();
            RealNameTextBox.BringToFront();
            UsernamesList.Refresh();
            Debug.WriteLine(LastBoxIndex);
        }*/
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }

        private void RemoveUsernameInputs()
        {
            try
            {
                var queryableControls = User_UsernamesList.Controls.OfType<Control>();
                var LastBoxIndex = queryableControls.Max(x => x.Name.StripStringsFromNumber());
                var lastIndexedTextBox = queryableControls.FirstOrDefault(x => x.Name.StripStringsFromNumber() == LastBoxIndex);
                var lastIndex = lastIndexedTextBox?.Name.StripStringsFromNumber();
                try
                {
                    var FilterQuery = queryableControls.Where(x => x.Name.StripStringsFromNumber() == lastIndex).ToList();
                    foreach (var item in FilterQuery)
                    {
                        User_UsernamesList.Controls.Remove(item);
                        item.Dispose();
                    }
                    if (lastIndexedTextBox?.Tag is Employee TaggedEmployee && UserReport.Employees.Contains(TaggedEmployee))
                    {
                        UserReport.Employees.Remove(TaggedEmployee);
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }

        private void AddHeader_Click(object sender, EventArgs e)
        {
            AddHeaderInputs();
        }

        private static bool PropertyIsComplexObject(PropertyInfo property)
        {
            return property.GetType().IsClass || (property.GetType().IsValueType && !property.GetType().IsPrimitive && !property.GetType().IsEnum);
        }

        private List<Control>? CreateControlsBasedOnComplexProperty(PropertyInfo property, object? DataBindObject, int index = 0)
        {
            var ControlList = new List<Control>();


            var complexClassProperties = property.PropertyType.GetProperties()
                .Where(s => s.GetCustomAttribute(typeof(DynamicControlDisplay)) != null);

            foreach (var complexProperty in complexClassProperties)
            {
                var ctrl = CreateControlBasedOnProperty(complexProperty, index, complexProperty.GetValue(DataBindObject));
                if (ctrl != null)
                    ControlList.Add(ctrl);

            }


            return ControlList;
        }

        private Control? CreateControlBasedOnProperty(PropertyInfo property, int index = 0, object? DataBindObject = null)
        {
            Control? returnCtrl = null;

            // Handle string
            if (property.PropertyType == typeof(string))
            {
                var txtBox = new TextBox()
                {
                    Name = $"{property.Name}_txtbox{index}",
                    PlaceholderText = $"{property.Name.SplitCamelCase()}",
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(36, 36, 36),
                    ForeColor = Color.LightGray,
                    Visible = true,
                    Text = DataBindObject != null ? property.GetValue(DataBindObject)?.ToString() : string.Empty,
                    Tag = DataBindObject?.ToString(),
                };
                txtBox.DataBindings.Add("Text", DataBindObject, property.Name);
                Debug.WriteLine(txtBox.Name);
                returnCtrl = txtBox;
            }
            // Handle string array
            else if (property.PropertyType == typeof(string[]))
            {
                var txtBox = new TextBox()
                {
                    Name = $"{property.Name}_txtbox{index}",
                    PlaceholderText = $"{property.Name.SplitCamelCase()} (separated by \",\")",
                    ScrollBars = ScrollBars.Both,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(36, 36, 36),
                    ForeColor = Color.LightGray,
                    Visible = true,
                    Text = (DataBindObject != null ? property.GetValue(DataBindObject)?.ToString() : string.Empty),
                    Multiline = true,
                    Size = new Size(200, 100),
                    Tag = DataBindObject
                };
                var binding = new Binding("Text", DataBindObject, property.Name);
                binding.Parse += (s, e) =>
                {
                    if (e.DesiredType == typeof(string[]) && e.Value is string joinedString)
                    {
                        string[] strings = joinedString.Split(',', StringSplitOptions.TrimEntries);
                        e.Value = strings;
                    }
                };
                binding.Format += (s, e) =>
                {
                    if (e.DesiredType == typeof(string) && e.Value is string[] strings)
                    {
                        e.Value = string.Join(", ", strings);
                    }
                };
                txtBox.DataBindings.Add(binding);
                returnCtrl = txtBox;
            }
            // Handle bool
            else if (property.PropertyType == typeof(bool))
            {
                var chkBox = new CheckBox()
                {
                    Name = $"{property.Name}_checkbox{index}",
                    Text = $"{property.Name.SplitCamelCase()}?",
                    BackColor = Color.Transparent,
                    ForeColor = Color.LightGray,
                    Visible = true,
                    Checked = DataBindObject != null && ((bool?)property.GetValue(DataBindObject) ?? false),
                    Tag = DataBindObject?.ToString(),
                };
                chkBox.DataBindings.Add("Checked", DataBindObject, property.Name);
                returnCtrl = chkBox;
            }
            // Handle enum
            else if (property.PropertyType.IsEnum)
            {
                var EnumValues = Enum.GetValues(property.PropertyType);
                var cbBox = new ComboBox()
                {
                    Name = $"{property.Name}_combobox{index}",
                    BackColor = Color.FromArgb(24, 24, 24),
                    ForeColor = Color.LightGray,
                    Visible = true,
                    DataSource = EnumValues,
                    Tag = DataBindObject?.ToString()
                };
                cbBox.DataBindings.Add("SelectedItem", DataBindObject, property.Name);
                returnCtrl = cbBox;
            }
            // Handle color
            else if (property.PropertyType == typeof(Color))
            {
                var colorPicker = new Button()
                {
                    Name = $"{property.Name}_colorpicker{index}",
                    BackColor = (Color?)property.GetValue(DataBindObject) ?? Color.White,
                    ForeColor = Color.LightGray,
                    Visible = true,
                    Text = $"{property.Name.SplitCamelCase()}",
                    AutoSize = true,
                    Tag = DataBindObject,
                    FlatStyle = FlatStyle.Flat
                };
                colorPicker.Click += (s, e) =>
                {
                    var btn = s as Button;
                    if (btn == null)
                        return;
                    var cd = new ColorDialog();
                    if (cd.ShowDialog() == DialogResult.OK)
                    {
                        btn.BackColor = cd.Color;
                        property.SetValue(DataBindObject, cd.Color);
                    }
                };
                colorPicker.DataBindings.Add("BackColor", DataBindObject, property.Name);
                returnCtrl = colorPicker;
            }
            // Handle array or list of complex objects
            else if ((property.PropertyType.IsArray && property.PropertyType.GetElementType() != null && property.PropertyType.GetElementType()!.IsClass && property.PropertyType.GetElementType() != typeof(string))
                || (property.PropertyType.IsGenericType && typeof(System.Collections.IList).IsAssignableFrom(property.PropertyType) && property.PropertyType.GetGenericArguments()[0].IsClass && property.PropertyType.GetGenericArguments()[0] != typeof(string)))
            {
                Type elementType = property.PropertyType.IsArray
                    ? property.PropertyType.GetElementType()!
                    : property.PropertyType.GetGenericArguments()[0];

                var flowPanel = new NoAutoScrollFlowLayoutPanel()
                {
                    Name = $"{property.Name}_flowpanel{index}",
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    AutoScroll = true,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    BackColor = Color.FromArgb(32, 32, 32),
                    Tag = DataBindObject
                };

                // Get the collection from the parent object
                var collection = property.GetValue(DataBindObject);
                if (collection == null)
                {
                    if (property.PropertyType.IsArray)
                    {
                        collection = Array.CreateInstance(elementType, 0);
                        property.SetValue(DataBindObject, collection);
                    }
                    else
                    {
                        var listType = typeof(List<>).MakeGenericType(elementType);
                        collection = Activator.CreateInstance(listType);
                        property.SetValue(DataBindObject, collection);
                    }
                }

                // Add controls for each item
                int itemIndex = 0;
                var items = property.PropertyType.IsArray
                    ? (collection as Array).Cast<object>().ToList()
                    : ((System.Collections.IEnumerable)collection).Cast<object>().ToList();

                foreach (var item in items)
                {
                    var itemPanel = new NoAutoScrollFlowLayoutPanel()
                    {
                        Name = $"{property.Name}_itempanel{itemIndex}",
                        AutoSize = true,
                        FlowDirection = FlowDirection.TopDown,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        WrapContents = false,
                        AutoScroll = true,
                        BackColor = Color.FromArgb(40, 40, 40),
                        Tag = item
                    };
                    var complexProperties = elementType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.GetCustomAttribute(typeof(DynamicControlDisplay)) != null);
                    int yOffset = 5;
                    foreach (var subProp in complexProperties)
                    {
                        var subCtrl = CreateControlBasedOnProperty(subProp, itemIndex, item);
                        if (subCtrl != null)
                        {
                            subCtrl.Location = new Point(10, yOffset);
                            itemPanel.Controls.Add(subCtrl);
                            yOffset += subCtrl.Height + 5;
                        }
                    }
                    // Remove button
                    var removeBtn = new Button()
                    {
                        Text = "Remove",
                        AutoSize = true,
                        BackColor = Color.FromArgb(30, 30, 30),
                        ForeColor = Color.White,
                        Margin = new Padding(5),
                        FlatStyle = FlatStyle.Flat
                    };
                    removeBtn.FlatAppearance.BorderColor = Color.IndianRed;
                    removeBtn.Click += (s, e) =>
                    {
                        flowPanel.Controls.Remove(itemPanel);
                        if (property.PropertyType.IsArray)
                        {
                            var arr = ((Array)property.GetValue(DataBindObject)!).Cast<object>().ToList();
                            arr.Remove(item);
                            var newArr = Array.CreateInstance(elementType, arr.Count);
                            for (int i = 0; i < arr.Count; i++)
                                newArr.SetValue(arr[i], i);
                            property.SetValue(DataBindObject, newArr);
                        }
                        else
                        {
                            ((System.Collections.IList)property.GetValue(DataBindObject)!).Remove(item);
                        }
                    };
                    itemPanel.Controls.Add(removeBtn);
                    flowPanel.Controls.Add(itemPanel);
                    itemIndex++;
                }

                // Add button
                var addBtn = new Button()
                {
                    Text = $"Add {elementType.Name.SplitCamelCase()}",
                    AutoSize = true,
                    BackColor = Color.FromArgb(30, 30, 30),
                    ForeColor = Color.White,
                    Margin = new Padding(5),
                    FlatStyle = FlatStyle.Flat
                };
                addBtn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 128);
                addBtn.Click += (s, e) =>
                {
                    var newItem = Activator.CreateInstance(elementType);
                    if (property.PropertyType.IsArray)
                    {
                        var arr = ((Array)property.GetValue(DataBindObject)!).Cast<object>().ToList();
                        arr.Add(newItem!);
                        var newArr = Array.CreateInstance(elementType, arr.Count);
                        for (int i = 0; i < arr.Count; i++)
                            newArr.SetValue(arr[i], i);
                        property.SetValue(DataBindObject, newArr);
                    }
                    else
                    {
                        ((System.Collections.IList)property.GetValue(DataBindObject)!).Add(newItem!);
                    }
                    // Add controls for new item
                    var itemPanel = new NoAutoScrollFlowLayoutPanel()
                    {
                        Name = $"{property.Name}_itempanel{flowPanel.Controls.Count}",
                        AutoSize = true,
                        FlowDirection = FlowDirection.TopDown,
                        WrapContents = false,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = Color.FromArgb(40, 40, 40),
                        Tag = newItem
                    };
                    var complexProperties = elementType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.GetCustomAttribute(typeof(DynamicControlDisplay)) != null);
                    int yOffset = 5;
                    foreach (var subProp in complexProperties)
                    {
                        var subCtrl = CreateControlBasedOnProperty(subProp, flowPanel.Controls.Count, newItem);
                        if (subCtrl != null)
                        {
                            subCtrl.Location = new Point(10, yOffset);
                            itemPanel.Controls.Add(subCtrl);
                            yOffset += subCtrl.Height + 5;
                        }
                    }
                    // Remove button
                    var removeBtn = new Button()
                    {
                        Text = "Remove",
                        AutoSize = true,
                        BackColor = Color.FromArgb(30, 30, 30),
                        ForeColor = Color.White,
                        Margin = new Padding(5),
                        FlatStyle = FlatStyle.Flat
                    };
                    removeBtn.FlatAppearance.BorderColor = Color.IndianRed;
                    removeBtn.Click += (rs, re) =>
                    {
                        flowPanel.Controls.Remove(itemPanel);
                        if (property.PropertyType.IsArray)
                        {
                            var arr = ((Array)property.GetValue(DataBindObject)!).Cast<object>().ToList();
                            arr.Remove(newItem);
                            var newArr = Array.CreateInstance(elementType, arr.Count);
                            for (int i = 0; i < arr.Count; i++)
                                newArr.SetValue(arr[i], i);
                            property.SetValue(DataBindObject, newArr);
                        }
                        else
                        {
                            ((System.Collections.IList)property.GetValue(DataBindObject)!).Remove(newItem);
                        }
                    };
                    itemPanel.Controls.Add(removeBtn);
                    flowPanel.Controls.Add(itemPanel);
                };
                flowPanel.Controls.Add(addBtn);

                returnCtrl = flowPanel;
            }
            // Handle complex class with DynamicControlDisplay properties
            else if (property.PropertyType.IsClass && property.PropertyType != typeof(string) && !property.PropertyType.IsEnum)
            {
                var complexObj = property.GetValue(DataBindObject);
                if (complexObj == null)
                {
                    // Try to create an instance if possible
                    try
                    {
                        complexObj = Activator.CreateInstance(property.PropertyType);
                        property.SetValue(DataBindObject, complexObj);
                    }
                    catch { }
                }
                var complexProperties = property.PropertyType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute(typeof(DynamicControlDisplay)) != null);

                var panel = new Panel()
                {
                    Name = $"{property.Name}_panel{index}",
                    Location = new Point(Table_HeadersList.Location.X + 15, Table_HeadersList.Location.Y + 5),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(28, 28, 28),
                    ForeColor = Color.LightGray,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Tag = complexObj
                };

                int yOffset = 5;
                foreach (var subProp in complexProperties)
                {
                    var subCtrl = CreateControlBasedOnProperty(subProp, index, complexObj);
                    if (subCtrl != null)
                    {
                        subCtrl.Location = new Point(10, yOffset);
                        panel.Controls.Add(subCtrl);
                        yOffset += subCtrl.Height + 5;
                    }
                }
                returnCtrl = panel;
            }

            return returnCtrl;
        }

        private void AddFilterInputs(Filter? filter = null)
        {
            var queryableControls = Filter_FilterCtrlList.Controls.OfType<Control>().ToList();
            try
            {
                var LastBoxIndex = queryableControls.Count > 0 ? queryableControls.Max(x => x.Name.StripStringsFromNumber()) : 0;
                var newFilter = filter ?? new Filter();
                var colType = newFilter.GetType();
                var colProperties = colType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetCustomAttribute<DynamicControlDisplay>() != null);

                var HeaderPanel = new Panel()
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Bottom,
                    Size = new Size(Filter_FilterCtrlList.ClientSize.Width, 35),
                    Name = $"headerPanel{LastBoxIndex + 1}"                    
                };
                Filter_FilterCtrlList.Controls.Add(HeaderPanel);

                var HeaderLabel = new Label()
                {
                    AutoSize = true,
                    ForeColor = Color.LightGray,
                    BackColor = Color.Transparent,
                    Text = $"{(string.IsNullOrWhiteSpace(filter?.Column) ? "Filter" : filter.Column)} {LastBoxIndex + 1}",
                    Name = $"headerLabel{LastBoxIndex + 1}"

                };
                HeaderPanel.Controls.Add(HeaderLabel);
                HeaderPanel.Location = new Point((HeaderPanel.Size.Width / 2), (HeaderPanel.Size.Height / 2) - HeaderLabel.Height / 2);

                foreach (var property in colProperties)
                {
                    var ctrl = CreateControlBasedOnProperty(property, LastBoxIndex + 1, newFilter);
                    if (ctrl != null)
                        Filter_FilterCtrlList.Controls.Add(ctrl);

                }

                var filterColCtrl = Filter_FilterCtrlList.Controls.Find($"{nameof(filter.Column)}_txtbox{LastBoxIndex + 1}", true).FirstOrDefault() as TextBox;
                if (filterColCtrl != null)
                {
                    filterColCtrl.TextChanged += (s, e) =>
                    {
                        HeaderLabel.Text = $"{filterColCtrl.Text} Filter {LastBoxIndex + 1}";
                    };
                }


                var SeparatorPanel = new Panel()
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Bottom,
                    Size = new Size(Filter_FilterCtrlList.ClientSize.Width, 15),
                    Name = $"separatorPanel{LastBoxIndex + 1}"
                };
                Filter_FilterCtrlList.Controls.Add(SeparatorPanel);
                if (!ReportSettings.Filters.Contains(newFilter))
                    ReportSettings.Filters.Add(newFilter);

                Filter_FilterCtrlList.Refresh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }

        private void AddHeaderInputs(ExcelColumn? Column = null)
        {
            var queryableControls = Table_HeadersList.Controls.OfType<Control>().ToList();
            try
            {
                var LastBoxIndex = queryableControls.Count > 0 ? queryableControls.Max(x => x.Name.StripStringsFromNumber()) : 0;
                var excelColumn = Column ?? new ExcelColumn();
                var colType = excelColumn.GetType();
                var colProperties = colType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetCustomAttribute<DynamicControlDisplay>() != null);
                foreach (var property in colProperties)
                {
                    var ctrl = CreateControlBasedOnProperty(property, LastBoxIndex, excelColumn);
                    if (ctrl != null)
                        Table_HeadersList.Controls.Add(ctrl);

                }
                var SeparatorPanel = new Panel()
                {                   
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Bottom,
                    Size = new Size(Table_HeadersList.ClientSize.Width, 15),
                    Name = $"separatorPanel{LastBoxIndex + 1}"
                };
                Table_HeadersList.Controls.Add(SeparatorPanel);
                if (!ReportSettings.Headers.Contains(excelColumn))
                    ReportSettings.Headers.Add(excelColumn);

                Table_HeadersList.Refresh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }

        private void ExtractAndRunReport_Click(object sender, EventArgs e)
        {
            EnsureSettingsSync();
        }

        private void RemoveHeader_Click(object sender, EventArgs e)
        {
            RemoveHeaderInputs();
        }
        private void RemoveHeaderInputs()
        {
            try
            {
                var queryableControls = Table_HeadersList.Controls.OfType<Control>();
                var LastBoxIndex = queryableControls.Max(x => x.Name.StripStringsFromNumber());
                var lastIndexedTextBox = queryableControls.FirstOrDefault(x => x.Name.StripStringsFromNumber() == LastBoxIndex);
                var lastIndex = lastIndexedTextBox?.Name.StripStringsFromNumber();
                var TaggedColumn = lastIndexedTextBox?.Tag as ExcelColumn;
                try
                {
                    var FilterQuery = queryableControls.Where(x => x.Name.StripStringsFromNumber() == lastIndex).ToList();
                    foreach (var item in FilterQuery)
                    {
                        Table_HeadersList.Controls.Remove(item);
                        item.Dispose();
                    }
                    if (TaggedColumn != null && ReportSettings.Headers.Contains(TaggedColumn))
                    {
                        ReportSettings.Headers.Remove(TaggedColumn);
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }
        private void EnsureSettingsSync()
        {
            ReportSettings.RepeatProcess = repeatOverTimeChkBox.Checked;
            ReportSettings.WarnBeforeRestarting = warnBeforeRepeatingChkBox.Checked;
            ReportSettings.MergeDuplicatesAndSum = mergeAndSumDupesChkBox.Checked;
            var TempArguments = new Dictionary<string, string>();
            foreach (Control control in Pwh_LocOwnerPanel.Controls)
            {
                if (control.Name.Contains("Owner"))
                {
                    TempArguments.Add("Owner", control.Text.Trim());
                }
                if (control.Name.Contains("Location"))
                {
                    TempArguments.Add("Location", control.Text.Trim());
                }
            }
            ReportSettings.Arguments = TempArguments;
            ReportSettings.FrequencyInSeconds = (int)frequencyNumericUpDown.Value;
            UserReport.Settings = ReportSettings;
            /*if (!string.IsNullOrWhiteSpace(TimePickerTxtBox.Text.Trim()))
            {
                var TryParseTimeSpan = TimeSpan.TryParse(TimePickerTxtBox.Text.Trim(), out var timeSpan);
                if (!TryParseTimeSpan)
                {
                    throw new InvalidDataException($"Invalid timespan format");
                }
                var DtTime = DateTime.UtcNow.Date.Add(timeSpan);
                UserReport.ApplyTimeZoneToTime(ReportSettings.TimeZone, DtTime);
            }
            else
            {
                ReportSettings.ActivityTime = string.Empty;
            }*/
            UserReport.SplitActivityToRange();
            UserReport.SyncTime();
            ReportSettings.CustomTables?.ForEach(x => Debug.WriteLine(x.ToString()));
            BindDataWhereApplicable();
        }

        private void SaveReportButton_Click(object sender, EventArgs e)
        {
            EnsureSettingsSync();
            _ = UserReport.SerializeToFileAsync();
        }

        private void LoadReportButton_Click(object sender, EventArgs e)
        {
            User_UsernamesList.Controls.Clear();
            Table_HeadersList.Controls.Clear();
            Table_CustomTableList.Controls.Clear();
            var OPD = new OpenFileDialog() { Multiselect = false, Title = "Select Report .JSON", InitialDirectory = SavedReportProfilesDirectory };
            var dr = OPD.ShowDialog();
            var FilePath = OPD.FileName;
            if (dr == DialogResult.Yes || dr == DialogResult.OK)
            {
                UserReport = DeserializeFromFile(FilePath) ?? new UserReport();
                ReportSettings = UserReport.Settings ?? new UserReportSettings();
                LoadUserReportSpecifics();
            }
        }

        private void LoadUserReportSpecifics()
        {
            var employees = UserReport.Employees;
            var headers = ReportSettings.Headers;
            var arguments = ReportSettings.Arguments;
            var customTables = ReportSettings.CustomTables;
            var filters = ReportSettings.Filters;

            foreach (var user in employees)
            {
                AddEmployeeInputs(user);
            }
            foreach (var header in headers)
            {
                AddHeaderInputs(header);
            }
            foreach (var cTable in customTables)
            {
                AddCustomTable(null, cTable);
            }
            foreach (var filter in filters)
            {
                AddFilterInputs(filter);
            }

            Owner_Txtbox.Text = arguments.TryGetValue("Owner", out var owner) ? owner : string.Empty;
            Location_Txtbox.Text = arguments.TryGetValue("Location", out var loc) ? loc : string.Empty;
            Task.Run(() =>
            {
                LoadImageIntoPicBox(ExcelTableStylesPicBox, TableStylePreview.TryGetStyleFilePathFromFolder(ReportSettings.TableStyle.ToString()).Result);
                LoadImageIntoPicBox(ExcelPivotTableStylePicBox, TableStylePreview.TryGetStyleFilePathFromFolder(ReportSettings.PivotTableStyle.ToString(), IsPivot: true).Result);
            });

            UserReport.SplitActivityToRange();
            ToggleSyncTime(true);
            BindDataWhereApplicable();
        }

        private void RunReport_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureSettingsSync();
                try
                {
                    HttpClientHolder.RequestReport(UserReport);
                }
                catch
                {
                    MessageBox.Show("Connection to server lost", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex.StackTrace}");
            }
        }

        private void ReportDateSyncPicBox_Click(object sender, EventArgs e)
        {
            if (ReportSettings == null)
                return;

            if (ReportSettings?.SyncTime ?? false)
                ReportSettings.SyncTime = false;
            else
                ReportSettings!.SyncTime = true;

            ToggleSyncTime();
        }

        private void AddTable_Click(object? sender, EventArgs e)
        {
            if (sender != null && sender is Control ctrl)
                TablesContextStrip.Show(ctrl, new Point(5, 2));
        }

        public void LoadImageIntoPicBox(PictureBox picBox, string ImagePath)
        {
            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                if (File.Exists(ImagePath))
                    SetPropertySafely(picBox, "Image", Image.FromFile(ImagePath));
            }
            //picBox.Load();
        }

        private async void SelectPivotTableStyleBtn_Click(object sender, EventArgs e)
        {
            var tableStyleReturn = TableStylesFlowForm.Instance?.ShowTableStylesForm<PivotTableStyles>();
            if (tableStyleReturn != null)
            {
                _ = Task.Run(async () =>
                {
                    LoadImageIntoPicBox(ExcelPivotTableStylePicBox, await TableStylePreview.TryGetStyleFilePathFromFolder(tableStyleReturn.ToString()!, IsPivot: true));
                });
                ReportSettings.PivotTableStyle = tableStyleReturn ?? new();
            }
        }

        private async void SelectTableStyleBtn_Click(object sender, EventArgs e)
        {
            var tableStyleReturn = TableStylesFlowForm.Instance?.ShowTableStylesForm<TableStyles>();
            if (tableStyleReturn != null)
            {
                _ = Task.Run(async () =>
                {
                    LoadImageIntoPicBox(ExcelTableStylesPicBox, await TableStylePreview.TryGetStyleFilePathFromFolder(tableStyleReturn.ToString()!));
                });
                ReportSettings.TableStyle = tableStyleReturn ?? new();
            }
        }

        private void Filter_AddFilterBtn_Click(object sender, EventArgs e)
        {
            AddFilterInputs();
        }
    }
}
