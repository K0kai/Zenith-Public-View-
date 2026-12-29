using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ScoutProfiles.Receiving
{
    public class AllRcvReports : INotifyPropertyChanged, IPwhReport
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Dictionary<string, string> _receiptForm = [];

        public Dictionary<string, string> ReceiptForm
        {
            get => _receiptForm;
            set
            {
                if (_receiptForm != value)
                {
                    _receiptForm = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _rawString = string.Empty;
        public string RawString
        {
            get => _rawString;
            set
            {
                if (_rawString != value)
                {
                    _rawString = value;
                    ReceiptsFromRawString();
                    OnPropertyChanged();
                }
            }
        }
        private SpecifyDate _specifyDate = SpecifyDate.AllDates;

        public SpecifyDate SpecifyDate
        {
            get => _specifyDate;
            set
            {
                if (_specifyDate != value)
                {
                    _specifyDate = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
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
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today);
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

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ReceiptsFromRawString()
        {
            try
            {
                var dict = new Dictionary<string, string>();
                var lines = RawString.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var containerSubstring = line[..line.LastIndexOf('-')].Trim();
                    var releaseSubstring = line[(line.LastIndexOf('-') + 1)..].Trim();
                    var receipt = containerSubstring;
                    var release = releaseSubstring;
                    dict[receipt] = release;

                }
                ReceiptForm = dict;
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
                Console.WriteLine($"Error parsing RawString: {ex.Message}");
            }
        }

        public AllRcvReports(string rawString, SpecifyDate specifyDate, DateOnly startDate, DateOnly endDate)
        {
            RawString = rawString;
            StartDate = startDate;
            EndDate = endDate;
            SpecifyDate = specifyDate;
        }

        public AllRcvReports()
        {
        }
    }
}
