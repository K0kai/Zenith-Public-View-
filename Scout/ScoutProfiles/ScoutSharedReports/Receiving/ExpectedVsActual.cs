using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ScoutProfiles.Receiving
{

    public class ExpectedVsActual : INotifyPropertyChanged, IPwhReport
    {
        private ReportTypeEnum _reportType = ReportTypeEnum.Pieces;
        private string _receipt = string.Empty;
        private string _release = string.Empty;
        public string Receipt
        {
            get => _receipt;
            set
            {
                if (_receipt != value)
                {
                    _receipt = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Release
        {
            get => _release;
            set
            {
                if (_release != value)
                {
                    _release = value;
                    OnPropertyChanged();
                }
            }
        }

        public ReportTypeEnum ReportType
        {
            get => _reportType;
            set
            {
                if (_reportType != value)
                {
                    _reportType = value;
                    OnPropertyChanged();
                }
            }
        }

        public ExpectedVsActual() { }

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public enum ReportTypeEnum
    {
        Pieces,
        Cases
    }
}
