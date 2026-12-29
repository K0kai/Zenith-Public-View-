using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using ArcherTools_0._0._1.forms.auxiliary;
using ArcherTools_0._0._1.navigation;
using Microsoft.Office.Interop.Outlook;
using Application = Microsoft.Office.Interop.Outlook.Application;
using Exception = System.Exception;

namespace ArcherTools_0._0._1.office
{
    public static class OutlookHandler
    {
        // This class is intended to handle Outlook-related operations.
        // Currently, it is empty and can be filled with methods to interact with Outlook.
        // For example, you might want to add methods to send emails, read calendar events, etc.
        private static Application _outlookApp = new Application();
        private static NameSpace _ns = _outlookApp.GetNamespace("MAPI");
        private static Explorer? _outlookExplorer = _ns.GetDefaultFolder(OlDefaultFolders.olFolderInbox).GetExplorer();
        private static bool OpenOnce = false;
        private static MAPIFolder _inbox = _ns.GetDefaultFolder(OlDefaultFolders.olFolderInbox);
        private static MAPIFolder? _rootFolder = _inbox.Parent as MAPIFolder;
        private static Dictionary<string, MAPIFolder> MAPIFolders = [];

        /// <summary>
        /// Attempts to return the current Outlook app, if an exception is thrown, tries to open a new app and return.
        /// </summary>
        /// <returns></returns>
        public static Application GetOutlookApp()
        {
            try
            {
                var value = _outlookApp.Application;
                return _outlookApp;
            }
            catch (COMException ex)
            {
                Debug.WriteLine($"{ex.Message} in attempt to return outlook app");
                _outlookApp = new Application();
                MAPIFolders.Clear();
                return _outlookApp;
            }
        }
        /// <summary>
        /// Ensures that the Outlook Inbox Explorer window is open.
        /// </summary>
        /// <returns></returns>
        ///         
        public static void EnsureInboxExplorerOpen()
        {
            try
            {
                Application outlookApp = _outlookApp;
                NameSpace outlookNamespace = _ns;
                MAPIFolder inbox = _inbox;
                if (!OpenOnce)
                {
                    inbox.Display();
                    OpenOnce = true;
                }
                // Check if any explorer exists
                if (outlookApp.Explorers.Count > 0)
                {
                    bool inboxOpen = false;

                    foreach (Explorer explorer in outlookApp.Explorers)
                    {
                        if (explorer.CurrentFolder.EntryID == inbox.EntryID)
                        {
                            inboxOpen = true;
                            //explorer.Activate(); // bring it to front if desired
                            break;
                        }
                    }

                    if (!inboxOpen)
                    {
                        inbox.Display(); // opens Inbox in a new explorer window
                    }
                }
                else
                {
                    inbox.Display(); // no explorers open, open Inbox
                }

                Process[] outlookProcesses = Process.GetProcessesByName("OUTLOOK");
                if (outlookProcesses.Length > 0)
                {
                    var outlookProcess = outlookProcesses[0];
                    IntPtr hWnd = outlookProcess.MainWindowHandle;

                    // Minimize it
                    WindowHandler.ManipulateWindowState(hWnd, WindowHandler.ShowWindowCommands.Minimize);
                }
            }
            catch (InvalidComObjectException ex)
            {
                ReinitializeOutlookObjects();
                _outlookExplorer?.Display();
                Debug.WriteLine($"An error occurred while attempting to display the outlook explorer.\n{ex.Message}");
            }
        }
        /// <summary>
        /// Gets or sets then returns the Outlook Explorer instance.
        /// </summary>
        /// <returns></returns>
        public static Explorer? GetOutlookExplorer(bool ForceDisplay = false)
        {
            return _outlookExplorer;
        }
        /// <summary>
        /// Returns the Inbox folder from the default Outlook profile.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static MAPIFolder GetInboxFolder()
        {

            return _ns.GetDefaultFolder(OlDefaultFolders.olFolderInbox);
        }
        /// <summary>
        /// Returns the Inbox items from the default Outlook profile.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static Items GetInboxItems()
        {
            try
            {
                return _inbox.Items;
            }
            catch (InvalidComObjectException ex)
            {
                ReinitializeOutlookObjects();
                return _inbox.Items;
            }
        }

        public static MAPIFolder GetTopLevelFolder(string folderName)
        {
            var outlookApp = GetOutlookApp();
            if (MAPIFolders.TryGetValue(folderName, out MAPIFolder? mapiFolder))
            {
                return mapiFolder;
            }
            if (outlookApp == null)
            {
                throw new Exception("Outlook application is not available.");
            }

            // Get the root folder (usually your email address)
            var rootFolder = _rootFolder;

            foreach (MAPIFolder folder in rootFolder!.Folders)
            {
                if (folder.Name.Equals(folderName, StringComparison.OrdinalIgnoreCase))
                {
                    MAPIFolders.TryAdd(folderName, folder);
                    return MAPIFolders[folderName];
                }
            }

            throw new Exception($"Folder '{folderName}' not found at the top level.");
        }

        public static Items GetTopLevelFolderItems(string folderName)
        {
            var Folder = GetTopLevelFolder(folderName);
            if (Folder == null)
            {
                throw new Exception($"The folder {folderName} does not exist or is not currrently available");
            }
            return Folder.Items;
        }

        public static MAPIFolder GetInboxInnerFolder(string folder)
        {
            var inboxFolder = GetInboxFolder();
            if (inboxFolder == null)
            {
                throw new Exception("Inbox folder is not available");

            }
            var inboxNestFolder = inboxFolder.Folders[folder];
            MAPIFolders.TryAdd(folder, inboxNestFolder);
            return MAPIFolders[folder];
        }

        public static Items GetInboxInnerFolderItems(string folder)
        {
            var innerFolder = GetInboxInnerFolder(folder);
            if (innerFolder == null)
            {
                throw new Exception($"Inner folder: {folder} is not available");
            }
            return innerFolder.Items;
        }

        /// <summary>
        /// Returns specific inbox items based on the provided filter, sorting, and sender criteria.
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="sortByFilter"></param>
        /// <param name="descendingOrder"></param>
        /// <param name="sender"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static List<MailItem>? GetSpecificInboxItems(string filter, string? sortByFilter = null, bool descendingOrder = false, string? sender = null, string? FolderName = null)
        {
            var inboxItems = FolderName == null ? GetInboxItems().Restrict(filter) : GetTopLevelFolderItems(FolderName).Restrict(filter);
            List<MailItem> trueInboxItems = new();
            if (inboxItems == null)
            {
                throw new Exception("Inbox items are not available.");
            }
            if (!string.IsNullOrEmpty(sortByFilter))
            {
                inboxItems.Sort(sortByFilter, descendingOrder); // Sort by the specified filter in descending order
            }
            if (!string.IsNullOrEmpty(sender))
            {
                foreach (MailItem item in inboxItems)
                {
                    if (item.SenderEmailAddress != null && item.SenderEmailAddress.Equals(sender, StringComparison.OrdinalIgnoreCase))
                    {
                        trueInboxItems.Add(item);
                    }
                }
            }
            else
            {
                foreach (MailItem item in inboxItems)
                {
                    trueInboxItems.Add(item);
                }
            }
            return trueInboxItems;
        }

        /*public static MailItemData ToMailData(MailItem mailItem)
        {
            MailItemData mailItemData = new MailItemData();
            mailItemData.Sender = mailItem.SenderEmailAddress;
            mailItemData.Body = mailItem.Body;
            mailItemData.Subject = mailItem.Subject;
            foreach (Attachment attachment in mailItem.Attachments)
            {
                mailItemData.AttachmentPaths.Add(Path.Combine(attachment.PathName, attachment.FileName));
            }
            mailItemData.ReceivedTime = mailItem.ReceivedTime;
            mailItemData.SentTime = mailItem.SentOn;
            return mailItemData;
        }*/

        /// <summary>
        /// Sends an email using Outlook.
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="cc"></param>
        /// <exception cref="Exception"></exception>
        public static void SendEmail(string to, string subject, string body, Attachments? attachments = null, string? cc = null)
        {
            try
            {
                var outlookApp = GetOutlookApp();
                if (outlookApp == null)
                {
                    throw new Exception("Outlook application is not available.");
                }
                var mailItem = (MailItem)outlookApp.CreateItem(OlItemType.olMailItem);
                mailItem.To = to;
                mailItem.Subject = subject;
                mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
                string safeBody = WebUtility.HtmlEncode(body).Replace("\n", "<br>");

                if (!string.IsNullOrEmpty(cc))
                {
                    mailItem.CC = cc;
                }
                try
                {
                    mailItem.Display();
                    mailItem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailItem.HTMLBody;
                    mailItem.Send();
                }
                catch (COMException ex)
                {
                    throw new Exception("Failed to send email.", ex);
                }
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error sending email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        /// <summary>
        /// Sends an email using the provided EmailProfile template.
        /// </summary>
        /// <param name="EmailProfile"></param>
        /// <exception cref="Exception"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public static void SendEmail(EmailProfile? EmailProfile, bool AskToReview = true)
        {
            try
            {
                var outlookApp = GetOutlookApp();
                if (outlookApp == null)
                {
                    throw new Exception("Outlook application is not available.");
                }
                if (EmailProfile == null)
                {
                    throw new ArgumentNullException(nameof(EmailProfile), "EmailProfile cannot be null.");
                }
                var mailItem = (MailItem)outlookApp.CreateItem(OlItemType.olMailItem);
                mailItem.To = EmailProfile.To;
                mailItem.Subject = EmailProfile.Subject;
                mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
                string safeBody = WebUtility.HtmlEncode(EmailProfile.Body).Replace("\n", "<br>");

                if (!string.IsNullOrEmpty(EmailProfile.Cc))
                {
                    mailItem.CC = EmailProfile.Cc;
                }
                if (EmailProfile.Attachments != null && EmailProfile.Attachments.Count > 0)
                {
                    foreach (var attachment in EmailProfile.Attachments)
                    {
                        Debug.WriteLine(attachment);
                        mailItem.Attachments.Add(attachment, OlAttachmentType.olByValue, Type.Missing, Type.Missing);
                    }
                }
                mailItem.Importance = EmailProfile.Importance;
                try
                {
                    if (AskToReview)
                    {
                        var dialogresult = DisplayMessageBox.Show("Do you want to review the email before sending?", "Confirm Send", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        mailItem.Display(false);
                        mailItem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailItem.HTMLBody;
                        if (dialogresult != DialogResult.Yes)
                            mailItem.Send();
                    }
                    else
                    {
                        mailItem.Display(false);
                        mailItem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailItem.HTMLBody;
                        mailItem.Send();
                    }
                }
                catch (COMException ex)
                {
                    throw new Exception("Failed to send email.", ex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                Debug.WriteLine(ex.StackTrace);

            }
        }

        /// <summary>
        /// Displays a form to send an email without sending it immediately.
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="cc"></param>
        /// <exception cref="Exception"></exception>
        public static void DisplaySendEmailForm(string to, string subject, string body, Attachments? attachments = null, string? cc = null)
        {
            try
            {
                var outlookApp = GetOutlookApp();
                if (outlookApp == null)
                {
                    throw new Exception("Outlook application is not available.");
                }
                var mailItem = (MailItem)outlookApp.CreateItem(OlItemType.olMailItem);
                mailItem.To = to;
                mailItem.Subject = subject;
                mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
                string safeBody = WebUtility.HtmlEncode(body).Replace("\n", "<br>");

                if (!string.IsNullOrEmpty(cc))
                {
                    mailItem.CC = cc;
                }
                try
                {
                    mailItem.Display(false); // false means it won't block the UI
                    mailItem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailItem.HTMLBody;
                }
                catch (COMException ex)
                {
                    throw new Exception("Failed to display email form.", ex);
                }
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error displaying email form: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        /// <summary>
        /// Schedules an email to be sent at a specified time.
        /// </summary>
        /// <param name="mailItem"></param>
        /// <param name="sendTime"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static void ScheduleSendEmail(MailItem mailItem, string body, DateTime sendTime)
        {
            try
            {
                if (mailItem == null)
                {
                    throw new ArgumentNullException(nameof(mailItem), "MailItem cannot be null.");
                }
                if (sendTime < DateTime.Now)
                {
                    throw new ArgumentException("Send time must be in the future.", nameof(sendTime));
                }
                string safeBody = WebUtility.HtmlEncode(body).Replace("\n", "<br>");
                mailItem.DeferredDeliveryTime = sendTime;
                mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
                mailItem.GetInspector.Activate();
                mailItem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailItem.HTMLBody;



                mailItem.Send();
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error scheduling email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine(ex.StackTrace);

                throw;
            }
        }

        /// <summary>
        /// Schedules an email to be sent at a specified time with the provided parameters.
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="sendTime"></param>
        /// <param name="attachments"></param>
        /// <param name="cc"></param>
        public static void ScheduleSendEmail(string to, string subject, string body, DateTime sendTime, Attachments? attachments = null, string? cc = null)
        {
            try
            {
                var outlookApp = GetOutlookApp();
                if (outlookApp == null)
                {
                    throw new Exception("Outlook application is not available.");
                }
                var mailItem = (MailItem)outlookApp.CreateItem(OlItemType.olMailItem);
                mailItem.To = to;
                mailItem.Subject = subject;
                mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
                string safeBody = WebUtility.HtmlEncode(body).Replace("\n", "<br>");
                if (!string.IsNullOrEmpty(cc))
                {
                    mailItem.CC = cc;
                }
                if (attachments != null && attachments.Count > 0)
                {
                    foreach (var attachment in attachments)
                    {
                        mailItem.Attachments.Add(attachment, OlAttachmentType.olByValue, Type.Missing, Type.Missing);
                    }
                }
                mailItem.Importance = OlImportance.olImportanceNormal; // Default importance
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error scheduling email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public static void DisplayForwardEmail(MailItem Email, string newTo, string? newCc = null, string? newSubj = null, string? bodyPrefix = null)
        {
            try
            {
                Application outlookApp = GetOutlookApp();
                Explorer? explorer = GetOutlookExplorer();

                if (explorer == null)
                {
                    Debug.WriteLine($"Explorer is null, unable to forward");
                    return;
                }

                if (explorer.Selection.Count > 0)
                {
                    var selectedItem = Email;
                    if (selectedItem != null)
                    {
                        MailItem forwardMail = selectedItem.Forward();

                        forwardMail.Display(false); // or forwardMail.Send();

                        forwardMail.To = newTo;
                        if (!string.IsNullOrEmpty(newCc))
                            forwardMail.CC = newCc;

                        if (!string.IsNullOrEmpty(newSubj))
                            forwardMail.Subject = newSubj;

                        string? safeBody = WebUtility.HtmlEncode(bodyPrefix)?.Replace("\n", "<br>");

                        if (!string.IsNullOrEmpty(safeBody))
                            forwardMail.HTMLBody = $"{safeBody}<br><br>{forwardMail.HTMLBody}";


                    }
                    else
                    {
                        Debug.WriteLine("Selected item is not a mail item.");
                    }
                }
                else
                {
                    Debug.WriteLine("No item selected to forward.");
                }
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error forwarding email: {ex.StackTrace}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        /// <summary>
        /// Displays a form forwarding the currently selected email in the outlook explorer without sending it immediately.
        /// </summary>
        /// <param name="newTo"></param>
        /// <param name="newCc"></param>
        /// <param name="bodyPrefix"></param>
        public static void DisplayForwardSelectedEmail(string newTo, string? newCc = null, string? newSubj = null, string? bodyPrefix = null)
        {
            try
            {
                Application outlookApp = GetOutlookApp();
                Explorer? explorer = GetOutlookExplorer();

                if (explorer == null)
                {
                    Debug.WriteLine($"Explorer is null, unable to forward");
                    return;
                }

                if (explorer.Selection.Count > 0)
                {
                    var selectedItem = explorer.Selection[1] as MailItem;
                    if (selectedItem != null)
                    {
                        MailItem forwardMail = selectedItem.Forward();

                        forwardMail.Display(false); // or forwardMail.Send();

                        forwardMail.To = newTo;
                        if (!string.IsNullOrEmpty(newCc))
                            forwardMail.CC = newCc;

                        if (!string.IsNullOrEmpty(newSubj))
                            forwardMail.Subject = newSubj;

                        string? safeBody = WebUtility.HtmlEncode(bodyPrefix)?.Replace("\n", "<br>");

                        if (!string.IsNullOrEmpty(safeBody))
                            forwardMail.HTMLBody = $"{safeBody}<br><br>{forwardMail.HTMLBody}" + forwardMail.HTMLBody;


                    }
                    else
                    {
                        Debug.WriteLine("Selected item is not a mail item.");
                    }
                }
                else
                {
                    Debug.WriteLine("No item selected to forward.");
                }
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error forwarding email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public static void DisplayForwardSelectedEmail(MailItem mail)
        {
            if (mail == null)
            {
                DisplayMessageBox.Show("The email entity was null during forwarding", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            GetOutlookExplorer();
            mail = PurifyAndSignEmailBody(mail);
            mail.Display(true);

        }

        /// <summary>
        /// Forwards specified email with new recipients and optional body prefix.
        /// </summary>
        /// <param name="originalEmail"></param>
        /// <param name="newTo"></param>
        /// <param name="newCc"></param>
        /// <param name="newSubj"></param>
        /// <param name="bodyPrefix"></param>
        public static void ForwardEmail(MailItem originalEmail, string newTo, string? newCc = null, string? newSubj = null, string? bodyPrefix = null)
        {
            try
            {
                Application outlookApp = GetOutlookApp();

                MailItem forwardMail = originalEmail.Forward();

                forwardMail.To = newTo;
                if (!string.IsNullOrEmpty(newCc))
                    forwardMail.CC = newCc;

                if (!string.IsNullOrEmpty(newSubj))
                    forwardMail.Subject = newSubj;

                forwardMail.Display(false); // or forwardMail.Send();

                if (!string.IsNullOrEmpty(bodyPrefix))
                    forwardMail.HTMLBody = $"{bodyPrefix}<br><br>{forwardMail.HTMLBody}";
            }
            catch (Exception ex)
            {
                DisplayMessageBox.Show($"Error forwarding email: {ex.Message}", ex.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }

        }
        /// <summary>
        /// Hashes an email through its subject, received time, sender, body and attachment names.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static string? HashEmail(MailItem email)
        {
            if (email != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(email.Subject ?? "");
                sb.Append(email.ReceivedTime.ToString("o")); // ISO 8601 format
                sb.Append(email.SenderEmailAddress ?? "");
                sb.Append(email.Body ?? "");
                foreach (Attachment attachment in email.Attachments)
                {
                    sb.Append(attachment.FileName ?? "");
                }

                using (SHA256 sha = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
                    byte[] hash = sha.ComputeHash(bytes);


                    return Convert.ToHexString(hash);
                }
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Returns an email from the inbox from a given hash and date.
        /// </summary>
        /// <param name="hash"></param>
        /// <param name="receivedDate"></param>
        /// <returns></returns>
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public static async Task<MailItem?> GetEmailFromHash(string hash, DateTime receivedDate)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            if (string.IsNullOrEmpty(hash))
            {
                Debug.WriteLine("Hash is null or empty, cannot retrieve email.");
                return null;
            }
            var inboxItems = GetInboxItems();
            inboxItems.Sort("[ReceivedTime]", true); // Sort by ReceivedTime for better performance
            inboxItems = inboxItems.Restrict($"[ReceivedTime] >= '{receivedDate.ToString("g")}'"); // Restrict to emails received after the specified date

            foreach (object item in inboxItems)
            {
                if (item is MailItem mailItem)
                {
                    string? emailHash = HashEmail(mailItem);
                    if (emailHash != null && emailHash.Equals(hash, StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.WriteLine($"Found email with hash: {hash}");
                        return mailItem;
                    }
                }
            }
            return null; // No email found with the specified hash
        }

        public static void InsertDefaultSignature(MailItem mailItem)
        {
            string signaturesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Signatures");

            if (Directory.Exists(signaturesPath))
            {
                var directory = new DirectoryInfo(signaturesPath);
                // Get the first signature (or implement logic to select specific one)
                FileInfo[] files = directory.GetFiles("*.htm");
                if (files.Length > 0)
                {
                    string signatureName = Path.GetFileNameWithoutExtension(files[0].Name);
                    string signatureFile = files[0].FullName;
                    string signatureHtml = File.ReadAllText(signatureFile);

                    // Adjust relative paths to absolute paths for images/resources
                    signatureHtml = signatureHtml.Replace("src=\"", $"src=\"{signaturesPath}\\{signatureName}_files\\");

                    // Append signature to body (or prepend depending on your preference)
                    mailItem.HTMLBody = mailItem.HTMLBody + signatureHtml;
                }
            }
        }

        /// <summary>
        /// Cleans a given email's HTMLBody and places the default email signature.
        /// </summary>
        /// <param name="mail"></param>
        /// <returns></returns>
        public static MailItem PurifyAndSignEmailBody(MailItem mail)
        {
            MailItem mailitem = (MailItem)GetOutlookApp().CreateItem(OlItemType.olMailItem);
            mailitem.Subject = mail.Subject;
            mailitem.To = mail.To;
            var body = mail.Body;
            string safeBody = WebUtility.HtmlEncode(body).Replace("\n", "<br>");
            mailitem.BodyFormat = OlBodyFormat.olFormatHTML;
            mailitem.GetInspector.Activate();
            mailitem.HTMLBody = $"<html><body><p>{safeBody}</p></body></html>" + mailitem.HTMLBody;
            if (mail.Attachments != null && mail.Attachments.Count > 0)
            {
                foreach (Attachment attachment in mail.Attachments)
                {
                    mailitem.Attachments.Add(attachment);
                }
            }
            mail.Delete();
            return mailitem;
        }

        public static void InsertSignatureWithImages(MailItem mailItem)
        {
            string signaturePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Signatures");
            DirectoryInfo dirInfo = new DirectoryInfo(signaturePath);

            FileInfo[] signatureFiles = dirInfo.GetFiles("*.htm");
            if (signatureFiles.Length == 0) return;

            string signatureName = Path.GetFileNameWithoutExtension(signatureFiles[0].Name);
            string signatureHtmlPath = signatureFiles[0].FullName;
            string signatureHtml = File.ReadAllText(signatureHtmlPath);

            string imagesFolder = Path.Combine(signaturePath, signatureName + "_files");

            // Add embedded images
            if (Directory.Exists(imagesFolder))
            {
                DirectoryInfo imagesDir = new DirectoryInfo(imagesFolder);
                foreach (FileInfo imageFile in imagesDir.GetFiles())
                {
                    // Add the image as an attachment
                    Attachment attachment = mailItem.Attachments.Add(imageFile.FullName, OlAttachmentType.olByValue, Type.Missing, Type.Missing);

                    // Set Content-ID property so it can be embedded
                    string contentId = imageFile.Name;
                    PropertyAccessor pa = attachment.PropertyAccessor;
                    pa.SetProperty("http://schemas.microsoft.com/mapi/proptag/0x3712001E", contentId);

                    // Replace src path in HTML with cid reference
                    signatureHtml = signatureHtml.Replace($"src=\"{signatureName}_files/{imageFile.Name}\"", $"src=\"cid:{contentId}\"");
                }
            }

            // Insert the HTML signature at the end or beginning
            mailItem.BodyFormat = OlBodyFormat.olFormatHTML;
            mailItem.HTMLBody = mailItem.HTMLBody + signatureHtml; // or signatureHtml + mailItem.HTMLBody to prepend
        }

        public static void ReinitializeOutlookObjects()
        {
            _outlookApp = new Application();
            _ns = _outlookApp.GetNamespace("MAPI");
            _outlookExplorer = _ns.GetDefaultFolder(OlDefaultFolders.olFolderInbox).GetExplorer();
            _inbox = _ns.GetDefaultFolder(OlDefaultFolders.olFolderInbox);
            _rootFolder = _inbox.Parent as MAPIFolder;
        }

        public static void ReleaseObjects()
        {
            try
            {
                // Release Explorer first
                if (_outlookExplorer != null)
                {
                    Marshal.FinalReleaseComObject(_outlookExplorer);
                    _outlookExplorer = null;
                }

                // Release MAPIFolders dictionary entries
                if (MAPIFolders != null)
                {
                    foreach (var kvp in MAPIFolders)
                    {
                        if (kvp.Value != null)
                            Marshal.FinalReleaseComObject(kvp.Value);
                    }
                    MAPIFolders.Clear();
                }

                // Release _rootFolder
                if (_rootFolder != null)
                {
                    Marshal.FinalReleaseComObject(_rootFolder);
                    _rootFolder = null;
                }

                // Release _inbox
                if (_inbox != null)
                {
                    Marshal.FinalReleaseComObject(_inbox);
                    _inbox = null;
                }

                // Release _ns (NameSpace)
                if (_ns != null)
                {
                    Marshal.FinalReleaseComObject(_ns);
                    _ns = null;
                }

                // Finally, release _outlookApp
                if (_outlookApp != null)
                {
                    Marshal.FinalReleaseComObject(_outlookApp);
                    _outlookApp = null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception releasing Outlook COM objects: {ex.Message}");
            }
        }

        public class MailItemData
        {
            public string? Sender { get; set; }
            public string? Subject { get; set; }
            public DateTime? ReceivedTime { get; set; }
            public DateTime? SentTime { get; set; }
            public string? Body { get; set; }
            public string? Cc { get; set; }
            public List<string> AttachmentPaths { get; set; } = new();

            public MailItemData(string? sender, string? subject, DateTime receivedTime, DateTime sentTime, string? body, string? cc, List<string> attachmentPaths)
            {
                Sender = sender;
                Subject = subject;
                ReceivedTime = receivedTime;
                SentTime = sentTime;
                Body = body;
                Cc = cc;
                AttachmentPaths = attachmentPaths;
            }



            public MailItemData() { }
        }
    }
}
