using System.Diagnostics;
using ArcherTools_0._0._1.audio;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.logging;
using ArcherTools_0._0._1.methods.powerhouse;
using ArcherTools_0._0._1.office;
using ArcherTools_0._0._1.Properties.audio;
using ArcherTools_0._0._1.utilities.strings;
using OfficeOpenXml;
using static ArcherTools_0._0._1.DirectoryControl;
using static ArcherTools_0._0._1.utilities.FormUtilities;

namespace ArcherTools_0._0._1.forms
{
    public partial class ReceivingGUI : DraggableFormBase
    {

        private string Title;
        private string Description;
        private string StatusDefaultText;
        private static ReceivingGUI? Instance { get; set; }

        public static ReceivingRulesGUI ReceivingRulesForm { get; set;} = new(ReceivingRulesManager.MainInstance);
        public Stopwatch? ReceivingStopwatch { get; set; } = new();
        internal static Form? containerListForm;
        internal bool containerWindowEnabled = false;
        internal bool Pinned = false;

        internal Color PinnedFalseColor = Color.FromArgb(255, 255, 255);
        internal Color PinnedTrueColor = Color.FromArgb(184, 44, 95);
        internal Color ClockDefaultColor = Color.FromArgb(74, 85, 104);
        public ReceivingGUI(string title, string desc)
        {
            InitializeComponent();
            Title = title;
            Description = desc;
            StatusDefaultText = status_Label.Text;
            Instance = this;

            this.Load += onLoad;
            this.LocationChanged += receivingGUI_WindowMoved;
        }

        private void close_Btn_Click(object? sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void onLoad(object? sender, EventArgs e)
        {
            title_Label.Text = Title;
            description_Label.Text = Description;
            overlayTip_lbl.Visible = false;
            this.StartPosition = FormStartPosition.Manual;
            this.FormClosing += ReceivingGUI_FormClosing;
            var MainForm = this.FindForm();
            SetPropertySafely(close_Btn, "Location", new Point(MainForm.Size.Width - close_Btn.Size.Width, 0));
            SetPropertySafely(MainForm, "TopMost", Pinned);
            this.putaway_Btn.DragEnter += Putaway_Btn_DragEnter;
            this.putaway_Btn.DragDrop += Putaway_Btn_DragDrop;

            foreach (Control control in this.Controls)
            {
                AttachDragHandlers(control);
            }


            if (Properties.Settings.Default.ReceivingFormMaximized)
            {
                SetPropertySafely(MainForm, "Location", Properties.Settings.Default.ReceivingFormLocation);
                SetPropertySafely(MainForm, "WindowState", FormWindowState.Maximized);
            }
            else if (Properties.Settings.Default.ReceivingFormMinimized)
            {
                SetPropertySafely(MainForm, "Location", Properties.Settings.Default.ReceivingFormLocation);
                SetPropertySafely(MainForm, "WindowState", FormWindowState.Minimized);
            }
            else
            {
                SetPropertySafely(MainForm, "Location", Properties.Settings.Default.ReceivingFormLocation);
            }
            if (Properties.Settings.Default.ReceivingFormLocation == new Point(0, 0))
            {
                SetPropertySafely(MainForm, "Location", new Point(Screen.PrimaryScreen.WorkingArea.X / 2, Screen.PrimaryScreen.WorkingArea.Y / 2));
            }
        }



        private void ReceivingGUI_FormClosing(object? sender, FormClosingEventArgs e)
        {

            Form? form = Instance?.FindForm();
            if (form != null && Instance != null)
            {
                if (form?.WindowState == FormWindowState.Maximized)
                {
                    Properties.Settings.Default.ReceivingFormLocation = form.RestoreBounds.Location;
                    Properties.Settings.Default.ReceivingFormMaximized = true;
                    Properties.Settings.Default.ReceivingFormMinimized = false;
                }
                else if (form?.WindowState == FormWindowState.Normal)
                {
                    Properties.Settings.Default.ReceivingFormLocation = form.Location;
                    Properties.Settings.Default.ReceivingFormMaximized = false;
                    Properties.Settings.Default.ReceivingFormMinimized = false;
                }
                else
                {
                    Properties.Settings.Default.ReceivingFormLocation = form.RestoreBounds.Location;
                    Properties.Settings.Default.ReceivingFormMaximized = false;
                    Properties.Settings.Default.ReceivingFormMinimized = true;
                }
                Properties.Settings.Default.Save();
            }
            Instance = null;
        }

        internal void UpdateVisibility(Control ctrl, bool visibility)
        {
            SetPropertySafely(ctrl, "Visible", visibility);
        }

        private void startscript_Btn_Click(object? sender, EventArgs e)
        {
            if (!Pinned)
            {
                Pinned = true;
                pinbox.Image = GraphicsExtensions.ReplaceColorInImage(pinbox.Image, PinnedFalseColor, PinnedTrueColor);
                SetPropertySafely(Instance?.FindForm(), "TopMost", true);
            }
            var boxNames = new List<string> { "Container", "Release", "Owner" };


            Thread thread = new Thread(() =>
            {
                var ReceivingTask = new Receiving();
                _ = ReceivingTask.ConfigureContainer();
            });
            thread.IsBackground = true;
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();

        }

        public static ReceivingGUI? GetInstance()
        {
            return Instance;
        }

        private void itemToExcel_Btn_Click(object sender, EventArgs e)
        {

            ItemDumpingGUI itDmpGui = new ItemDumpingGUI("Item-to-Container UI", "Follow the placeholder formatting pcs/case_depth/case_width/case_height/case_weight");
            itDmpGui.Show();
        }

        private void Form_closing(object sender, FormClosingEventArgs e)
        {
            if (containerListForm != null)
            {
                containerListForm.Close();
                containerListForm.Dispose();
                containerListForm = null;
            }
        }

        public async Task UpdateStatusLabel(string text, int delay = 0)
        {
            if (delay > 0)
            {
                await Task.Delay(delay);
            }
            SetPropertySafely(status_Label, "Text", text);
        }

        public void SetProgressBar(int value)
        {
            SetPropertySafely(rcvProgress_pgBar, "Value", value > rcvProgress_pgBar.Maximum ? rcvProgress_pgBar.Maximum : value);
        }

        public void IncrementProgressBar(int value)
        {
            SetPropertySafely(rcvProgress_pgBar, "Value", rcvProgress_pgBar.Value += value);
        }

        public void SetProgressBarMaximum(int value)
        {
            SetPropertySafely(rcvProgress_pgBar, "Maximum", value);
        }




        private void viewCtn_btn_Click(object sender, EventArgs e)
        {
            ColorConfig? currentPreset = ColorPreset.Instance?.GetCurrentPreset();
            /*if (currentPreset == null)
            {
                status_Label.Text = "Warning" + ": Select a theme in settings before displaying containers.";
                return;
            }*/
            if (ContainerListGUI.Instance == null)
            {
                ContainerListGUI ctlgui = new ContainerListGUI("Container List GUI");
                ctlgui.Show(this);
                containerListForm = ContainerListGUI.InstanceForm;
                SetPropertySafely(containerListForm, "Location", new Point(Instance.FindForm().Location.X + Instance.FindForm().Size.Width, Instance.FindForm().Location.Y));
                containerWindowEnabled = true;
            }
            else
            {
                if (containerWindowEnabled)
                {
                    ContainerListGUI.Instance.ToggleForm();
                    containerWindowEnabled = false;
                }
                else
                {
                    ContainerListGUI.Instance.ToggleForm();
                    containerWindowEnabled = true;
                }
            }
        }

        public async void UpdateExpectedTime(TimeSpan time)
        {
            var SimplifiedTimeSpan = new TimeSpan(time.Hours, time.Minutes, time.Seconds);
            SetPropertySafely(expected_time_lbl, "Text", expected_time_lbl.Text.Split(':')[0] + ": " + SimplifiedTimeSpan);
            await Task.Delay(100);
        }

        public async void StartStopwatch()
        {
            ReceivingStopwatch?.Reset();
            ReceivingStopwatch?.Start();
            while (ReceivingStopwatch?.IsRunning ?? false)
            {
                TimeSpan TruncatedTimeSpan = new TimeSpan(ReceivingStopwatch.Elapsed.Hours, ReceivingStopwatch.Elapsed.Minutes, ReceivingStopwatch.Elapsed.Seconds);
                SetPropertySafely(elapsed_time_lbl, "Text", elapsed_time_lbl.Text.Split(':')[0] + ": " + TruncatedTimeSpan);
                await Task.Delay(100);
            }
        }

        public async void StopStopwatch()
        {
            ReceivingStopwatch?.Stop();
            await Task.Delay(25);
        }

        private async void receivingGUI_WindowMoved(object? sender, EventArgs e)
        {
            if (containerListForm != null)
            {
                SetPropertySafely(containerListForm, "Location", new Point(this.FindForm().Location.X + this.FindForm().Size.Width, this.FindForm().Location.Y));
                await Task.Delay(10);
            }
        }

        private void receivingClock_Tick(object sender, EventArgs e)
        {
        }

        private void pinbox_Click(object? sender, EventArgs e)
        {
            var picturebox = (sender as PictureBox);
            if (Pinned)
            {
                Pinned = false;
                SetPropertySafely(Instance?.FindForm(), "TopMost", Pinned);
                SetPropertySafely(picturebox, "Image", GraphicsExtensions.ReplaceColorInImage((sender as PictureBox)?.Image, PinnedTrueColor, PinnedFalseColor));
                picturebox?.Refresh();
            }
            else
            {
                Pinned = true;
                SetPropertySafely(Instance?.FindForm(), "TopMost", Pinned);
                SetPropertySafely(picturebox, "Image", GraphicsExtensions.ReplaceColorInImage((sender as PictureBox)?.Image, PinnedFalseColor, PinnedTrueColor));
                picturebox?.Refresh();

            }
        }

        private void putaway_Btn_Click(object sender, EventArgs e)
        {
            var user_date_input = DynamicInputBoxForm.Show("Date", new List<string>() { "(dd/mm/yyyy)" }, null, true).Values;
            if (user_date_input != null && user_date_input.Count > 0 && !string.IsNullOrEmpty(user_date_input[0]))
            {
                var foldername = user_date_input[0].Replace('/', '-');
                if (user_date_input[0].Equals("today", StringComparison.OrdinalIgnoreCase) || user_date_input[0].Equals("hoje", StringComparison.OrdinalIgnoreCase) || user_date_input[0].Equals("hj", StringComparison.OrdinalIgnoreCase))
                {
                    foldername = DateTime.Today.ToString("dd-MM-yyyy");
                }
                if (user_date_input[0].Equals("*") || user_date_input[0].Equals("all") || user_date_input[0].Equals("td"))
                {
                    foldername = "*";
                }
                var ReceivingTask = new Receiving();

                _ = ReceivingTask.DoPutawayReport(foldername);
            }
        }

        private void Putaway_Btn_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) ?? false)
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files.All(f => Path.GetExtension(f).Equals(".csv", StringComparison.OrdinalIgnoreCase) || Path.GetExtension(f).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)))
                    e.Effect = DragDropEffects.Copy;
                else
                    e.Effect = DragDropEffects.None;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private async void Putaway_Btn_DragDrop(object? sender, DragEventArgs e)
        {
            _ = UpdateStatusLabel($"Generating report, do not panic if it looks frozen.");
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var pdfOutputPath = Path.Combine(ContainerReport.ReportFilePath, "PutawayReport", DateTime.Today.ToString("dd-MM-yyyy") + "_putaway_report.pdf");

            _ = Task.Run(async () =>
            {
                foreach (string file in files)
                {
                    if (Path.GetExtension(file).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        var result = await ExcelHandler.ConvertCsvToXlsx(file);
                        if (result)
                        {
                            _ = UpdateStatusLabel($"CSV To XLSX Conversion: {Path.GetFileNameWithoutExtension(file)} successful.");
                            await GeneratePutawayReport(Path.GetDirectoryName(file) + "\\" + Path.GetFileNameWithoutExtension(file) + ".xlsx", Path.GetDirectoryName(file) + "\\" + DateTime.Today.ToString("dd-MM-yyyy") + "_putaway_report.xlsx");

                        }
                        else
                        {
                            _ = UpdateStatusLabel($"CSV To XLSX Conversion: {Path.GetFileNameWithoutExtension(file)} failed.");
                        }
                        await Task.Delay(1500);

                    }
                    else if (Path.GetExtension(file).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {

                        await GeneratePutawayReport(file, Path.GetDirectoryName(file) + "\\" + DateTime.Today.ToString("dd-MM-yyyy") + "_putaway_report.xlsx");
                    }
                    else
                    {
                        MessageBox.Show("Only .csv && xlsx files are accepted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    }
                }
                ExcelHandler.ConvertXlsxToPdf((Path.GetDirectoryName(files[0]) + "\\" + DateTime.Today.ToString("dd-MM-yyyy") + "_putaway_report.xlsx"), pdfOutputPath);
                _ = AudioPlayer.PlayAudioAsync(OperationsAudioResources.operation_complete);
                _ = UpdateStatusLabel($"Status: Report Complete.");
            });
        }

        private bool ValidateRealLocation(string location)
        {
            var split_loc = location.Split('-');
            if (split_loc.Length == 4)
            {
                int string_as_int = 0;
                if (int.TryParse(split_loc[0], out string_as_int) && int.TryParse(split_loc[1], out string_as_int) && int.TryParse(split_loc[2], out string_as_int))
                {
                    if (char.IsDigit(split_loc[3][0]) && char.IsLetter(split_loc[3][1]))
                    {
                        return true;
                    }

                }
            }
            return false;
        }
        private async Task GeneratePutawayReport(string input_filepath, string output_filepath)
        {
            var LabelTitle = Path.GetFileNameWithoutExtension(input_filepath);
            _ = UpdateStatusLabel($"Generating Report: {LabelTitle}");
            FileInfo fileInfo = new FileInfo(output_filepath);
            ExcelPackage.License.SetNonCommercialPersonal("Kokai");
            if (!File.Exists(output_filepath))
            {

                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add(Path.GetFileNameWithoutExtension(input_filepath));
                    worksheet.Cells["A2:C2"].Merge = true;
                    worksheet.Cells["A2"].Value = "REAL LOCATIONS";
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 14;
                    worksheet.Cells["A2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Value = $"Disclaimer: This report was generated programmatically.";
                    worksheet.Cells["A3"].Value = "CONTAINER:";
                    worksheet.Cells["B3"].Value = "LOCATION:";
                    worksheet.Cells["C3"].Value = "PALLET:";
                    worksheet.Cells[2, 1, 3, 3].Style.Font.Bold = true;
                    worksheet.Cells[2, 1, 3, 3].Style.Font.Size = 14;
                    worksheet.Cells[2, 1, 3, 3].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells[2, 1, 3, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells.AutoFitColumns();

                    excelPackage.SaveAs(output_filepath);
                }
            ;
            }



            ExcelHandler ExHandler = new ExcelHandler(input_filepath);
            var Headers = ExHandler.GetRow(ExHandler.GetWorksheets()[0].Name, 1);
            var ImportantHeaders = new Dictionary<string, string>();
            var iterator = 1;
            foreach (var header in Headers)
            {
                if (header.Equals("location_id") || header.Equals("pallet_id") || header.Equals("rec_rel"))
                {
                    ImportantHeaders.Add(header, iterator.ToString());
                }
                iterator++;
            }
            if (ImportantHeaders.Count > 0)
            {
                var location_id = int.Parse(ImportantHeaders["location_id"]);
                var pallet_id = int.Parse(ImportantHeaders["pallet_id"]);
                var receipt_id = int.Parse(ImportantHeaders["rec_rel"]);
                var location_id_col = ExHandler.GetColumn(ExHandler.GetWorksheets()[0].Name, location_id, 2);
                var pallet_id_col = ExHandler.GetColumn(ExHandler.GetWorksheets()[0].Name, pallet_id, 2);
                var receipt_and_location = new Dictionary<string, string>();
                var pallet_and_receipt = new Dictionary<string, Dictionary<string, string>>();
                var fantasy_pallet_and_receipt = new Dictionary<string, Dictionary<string, string>>();
                using (ExcelPackage inputPackage = new ExcelPackage(new FileInfo(input_filepath)))
                {
                    var worksheet = inputPackage.Workbook.Worksheets[0];

                    var lastRow = worksheet.Dimension.End.Row;

                    for (int i = worksheet.Dimension.End.Row; i >= 1; i--)
                    {
                        if (!string.IsNullOrEmpty(worksheet.Cells[i, location_id].GetValue<string>()))
                        {
                            lastRow = i;
                            break;
                        }
                    }

                    var range = worksheet.Cells[2, location_id, lastRow, location_id];

                    var cell_it = 1;
                    var range_count = range.Count();
                    foreach (var cell in range)
                    {
                        receipt_and_location.Clear();
                        var locationValue = cell.GetValue<string>();
                        _ = UpdateStatusLabel($"{LabelTitle}: Checking cell: {cell_it} of {range_count}.");

                        if (!string.IsNullOrEmpty(locationValue) &&
                            !ValidateRealLocation(locationValue))
                        {
                            var palletValue = worksheet.Cells[cell.Start.Row, pallet_id].GetValue<string>().Trim();
                            var receiptValue = worksheet.Cells[cell.Start.Row, receipt_id].GetValue<string>().Trim();

                            if (!string.IsNullOrEmpty(palletValue))
                            {
                                receipt_and_location.TryAdd(receiptValue, locationValue);
                                pallet_and_receipt.TryAdd(palletValue, new(receipt_and_location));
                            }
                        }
                        cell_it++;
                    }
                }

                var Stopwatch = new Stopwatch();
                Stopwatch.Start();

                while (!File.Exists(output_filepath) && Stopwatch.Elapsed < TimeSpan.FromSeconds(6))
                {
                    await Task.Delay(500);
                }

                _ = UpdateStatusLabel($"{LabelTitle}: Writing to report...");
                using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(output_filepath)))
                {
                    var worksheet = excelPackage.Workbook.Worksheets[0];
                    int lastRealRow = 1;

                    for (int i = worksheet.Dimension.End.Row; i >= 1; i--)
                    {
                        if (!string.IsNullOrEmpty(worksheet.Cells[i, 1].GetValue<string>()))
                        {
                            lastRealRow = i;
                            if (!worksheet.Cells[i, 1].GetValue<string>().Contains("CONTAINER"))
                                lastRealRow = lastRealRow + 1;
                            break;
                        }
                    }

                    int row = lastRealRow + 1;

                    foreach (var pallet in pallet_and_receipt)
                    {
                        foreach (var item in pallet.Value)
                        {
                            var IsFantasy = Inventory.IsFantasyLocation(item.Value);
                            _ = UpdateStatusLabel($"Real Locations: {item.Value} - {item.Key}");
                            if (!IsFantasy)
                            {
                                worksheet.Cells[row, 1].Value = item.Key;
                                worksheet.Cells[row, 2].Value = item.Value;
                                worksheet.Cells[row, 3].Value = pallet.Key;
                                row++;
                            }
                            else if (IsFantasy)
                            {
                                fantasy_pallet_and_receipt.TryAdd(pallet.Key, pallet.Value);
                            }

                        }
                    }
                    var range = worksheet.Cells[2, 1, row - 1, 3];
                    foreach (var cell in range)
                    {
                        var border = cell.Style.Border;
                        border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }
                    if (fantasy_pallet_and_receipt.Count > 0)
                    {


                        worksheet.Cells[row + 1, 1, row + 1, 3].Merge = true;
                        worksheet.Cells[row + 1, 1].Value = "FANTASY LOCATIONS";
                        worksheet.Cells[row + 1, 1].Style.Font.Bold = true;
                        worksheet.Cells[row + 1, 1].Style.Font.Size = 14;

                        worksheet.Cells[row + 2, 1].Value = "CONTAINER:";
                        worksheet.Cells[row + 2, 2].Value = "LOCATION:";
                        worksheet.Cells[row + 2, 3].Value = "PALLET:";
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Font.Bold = true;
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Font.Size = 14;
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        worksheet.Cells[row + 2, 1, row + 2, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        worksheet = excelPackage.Workbook.Worksheets[0];

                        for (int i = worksheet.Dimension.End.Row; i >= 1; i--)
                        {
                            if (!string.IsNullOrEmpty(worksheet.Cells[i, 1].GetValue<string>()))
                            {
                                lastRealRow = i;
                                if (!worksheet.Cells[i, 1].GetValue<string>().Contains("CONTAINER"))
                                    lastRealRow = lastRealRow + 1;
                                break;
                            }
                        }
                        row = lastRealRow + 1;

                        foreach (var pallet in fantasy_pallet_and_receipt)
                        {
                            foreach (var item in pallet.Value)
                            {
                                worksheet.Cells[row, 1].Value = item.Key;
                                worksheet.Cells[row, 2].Value = item.Value;
                                worksheet.Cells[row, 3].Value = pallet.Key;

                                row++;
                            }
                        }
                        range = worksheet.Cells[2, 1, row - 1, 3];
                        foreach (var cell in range)
                        {
                            var border = cell.Style.Border;
                            border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                    }
                    worksheet.Cells.AutoFitColumns();
                    excelPackage.Save();
                }

            }
            else
            {
                MessageBox.Show("No valid headers found.");
            }
        }

        private void overlayTip_lbl_Click(object sender, EventArgs e)
        {

        }

        private void RcvRules_Btn_Click(object sender, EventArgs e)
        {
            if (ReceivingRulesForm.IsDisposed)
            {
                ReceivingRulesForm = new ReceivingRulesGUI(ReceivingRulesManager.MainInstance);
            }
            ReceivingRulesForm.Show();
        }
    }
}


