using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.Email
{
    public class PreSendEmail : INotifyPropertyChanged
    {
        private string _to = string.Empty;
        private string _cc = string.Empty;
        private string _subject = string.Empty;
        private string _body = string.Empty;
        private DateTime _sendTime = DateTime.UtcNow;

        // ✅ Use ObservableCollection so UI can react to changes in the collection
        private ObservableCollection<string> _filesAttached = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public PreSendEmail()
        {
            // Forward collection change notifications
            _filesAttached.CollectionChanged += (s, e) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilesAttached)));
        }

        public string To
        {
            get => _to;
            set
            {
                if (_to != value)
                {
                    _to = value;
                    OnPropertyChanged(nameof(To));
                }
            }
        }

        public string Cc
        {
            get => _cc;
            set
            {
                if (_cc != value)
                {
                    _cc = value;
                    OnPropertyChanged(nameof(Cc));
                }
            }
        }

        public string Subject
        {
            get => _subject;
            set
            {
                if (_subject != value)
                {
                    _subject = value;
                    OnPropertyChanged(nameof(Subject));
                }
            }
        }

        public string Body
        {
            get => _body;
            set
            {
                if (_body != value)
                {
                    _body = value;
                    OnPropertyChanged(nameof(Body));
                }
            }
        }

        public ObservableCollection<string> FilesAttached
        {
            get => _filesAttached;
            set
            {
                if (_filesAttached != value)
                {
                    if (_filesAttached != null)
                        _filesAttached.CollectionChanged -= FilesAttached_CollectionChanged;

                    _filesAttached = value;
                    _filesAttached.CollectionChanged += FilesAttached_CollectionChanged;
                    OnPropertyChanged(nameof(FilesAttached));
                }
            }
        }

        public DateTime SendTime
        {
            get => _sendTime;
            set
            {
                if (_sendTime != value)
                {
                    _sendTime = value;
                    OnPropertyChanged(nameof(SendTime));
                }
            }
        }

        private void FilesAttached_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(FilesAttached));
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    }
}
