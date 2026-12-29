namespace ArcherTools_0._0._1.utilities
{
    class ClipboardHelper
    {
        [STAThread]
        internal static string? GetClipboardData(TextDataFormat format)
        {
            try
            {
                string? clipboardData = null;
                Exception? threadEx = null;
                Thread staThread = new Thread(
                    delegate ()
                    {
                        try
                        {
                            clipboardData = Clipboard.GetText(format);
                        }

                        catch (Exception ex)
                        {
                            threadEx = ex;
                        }
                    });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join();
                return clipboardData;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        internal static string? GetClipboardData()
        {
            try
            {
                string? clipboardData = null;
                Exception? threadEx = null;
                Thread staThread = new Thread(
                    delegate ()
                    {
                        try
                        {
                            clipboardData = Clipboard.GetText();
                        }

                        catch (Exception ex)
                        {
                            threadEx = ex;
                        }
                    });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join();
                return clipboardData;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        [STAThread]
        internal static void SetClipboardData(object data)
        {
            try
            {
                Exception? threadEx = null;
                Thread staThread = new Thread(
                    delegate ()
                    {
                        try
                        {
                            Clipboard.SetDataObject(data);
                        }

                        catch (Exception ex)
                        {
                            threadEx = ex;
                        }
                    });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join();
            }
            catch (Exception)
            {
            }
        }

        internal static void SetClipboardData(string data)
        {
            try
            {
                Exception? threadEx = null;
                Thread staThread = new Thread(
                    delegate ()
                    {
                        try
                        {
                            Clipboard.SetText(data);
                        }

                        catch (Exception ex)
                        {
                            threadEx = ex;
                        }
                    });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join();
            }
            catch (Exception)
            {
            }
        }

        [STAThread]
        internal static void ClearClipboardData()
        {
            try
            {
                Exception? threadEx = null;
                Thread staThread = new Thread(
                    delegate ()
                    {
                        try
                        {
                            Clipboard.Clear();
                        }

                        catch (Exception ex)
                        {
                            threadEx = ex;
                        }
                    });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join();
            }
            catch (Exception)
            {
            }
        }
    }


}
