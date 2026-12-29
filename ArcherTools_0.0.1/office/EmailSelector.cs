using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using ArcherTools_0._0._1.utilities.classes;
using Microsoft.Office.Interop.Outlook;

namespace ArcherTools_0._0._1.office
{
    public class EmailSelector : INotifyPropertyChanged, IDisposable
    {
        /// <summary>
        /// The current outlook explorer selection.
        /// </summary>
        public MailItem? CurrentSelection { get; set; } = null;
        private Explorer? Explorer { get; set; } = OutlookHandler.GetOutlookExplorer();
        /// <summary>
        /// Command to execute when the explorer selection changes
        /// </summary>
        public Delegate? Command { get; set; } = null;
        /// <summary>
        /// Command args
        /// </summary>
        public IList<FileItem> AttachmentsAsFileItems { get; set; } = new List<FileItem>();
        private bool IsExecutable { get; set; } = true;
        private object? _commandResult = null;
        public object? CommandResult
        {
            get => _commandResult;
            set
            {
                if (_commandResult != value)
                {
                    _commandResult = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool Disposed { get; set; } = false;
        private int CooldownSeconds { get; set; } = 1;
        public object[] args { get; set; } = [];

        public EmailSelector()
        {

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public object? ExecuteAction()
        {
            object? Result = null;
            if (Command != null && args != null)
            {
                Result = Command.DynamicInvoke(args);
            }
            CommandResult = Result;
            return Result;
        }

        public void OpenOutlookForSelection()
        {
            var explorer = OutlookHandler.GetOutlookExplorer();
            if (explorer != null)
            {
                explorer.Activate();
                Explorer = explorer;
                explorer.SelectionChange += Explorer_SelectionChange;
            }

        }

        private async Task Cooldown()
        {
            IsExecutable = false;
            await Task.Delay(TimeSpan.FromSeconds(CooldownSeconds));
            IsExecutable = true;
        }

        private void SaveMailAttachments()
        {
            if (CurrentSelection != null)
            {
                lock (CurrentSelection)
                {
                    foreach (Attachment attachment in CurrentSelection.Attachments)
                    {
                        var path = Path.Combine(DirectoryControl.EmailCacheFolder, CurrentSelection.EntryID);

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        var fullpath = Path.Combine(path, attachment.FileName);

                        var fileItem = new FileItem(fullpath);
                        Debug.WriteLine(fullpath);
                        AttachmentsAsFileItems.Add(fileItem);

                        attachment.SaveAsFile(fullpath);
                    }
                }
            }
        }

        private void Explorer_SelectionChange()
        {
            void TryExecute()
            {
                if (IsExecutable)
                {                    
                    if (Explorer?.Selection is Selection selection && selection.Count > 0)
                    {
                        object item = selection[1];
                        if (item is MailItem mail)
                        {
                            Debug.WriteLine("Action executed");
                            CurrentSelection = mail;
                            AttachmentsAsFileItems.Clear();
                            SaveMailAttachments();
                            ExecuteAction();
                        }
                    }
                }
                _ = Cooldown();
            }
            
            TryExecute();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (Disposed)
                return;

            if (disposing)
            {
                // ✅ managed cleanup
                if (Explorer != null)
                {
                    Explorer.SelectionChange -= Explorer_SelectionChange;
                    Explorer = null;
                }
            }


            Disposed = true;
        }
    }
}
