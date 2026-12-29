using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ScoutProfiles.Receiving
{
    public class ReceiptsWithCF : INotifyPropertyChanged, IPwhReport
    {
        private string _owner = string.Empty;
        private string _receipt = string.Empty;
        private string _release = string.Empty;
        private SpecifyDate _dateMethod = SpecifyDate.AllDates;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today);
        private UOM _uom = UOM.Case;
        public string Owner
        {
            get => _owner;
            set
            {
                if (_owner != value)
                {
                    _owner = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public SpecifyDate DateMethod
        {
            get => _dateMethod;
            set
            {
                if (_dateMethod != value)
                {
                    _dateMethod = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateOnly StartDate
        {
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateOnly EndDate
        {
            get => _endDate;
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public UOM UOM
        {
            get => _uom;
            set
            {
                if (_uom != value)
                {
                    _uom = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public enum SpecifyDate
    {
        AllDates,
        Specify
    }
    public enum UOM
    {
        Case,
        Piece,
    }
}
