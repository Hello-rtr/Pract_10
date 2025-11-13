using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace parct7_ver2
{
    public class Appointment : INotifyPropertyChanged
    {
        private string _date = "";
        public string Date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _doctorFIO = "";
        public string DoctorFIO
        {
            get => _doctorFIO;
            set
            {
                if (_doctorFIO != value)
                {
                    _doctorFIO = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _diagnos = "";
        public string Diagnos
        {
            get => _diagnos;
            set
            {
                if (_diagnos != value)
                {
                    _diagnos = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _recomendation = "";
        public string Recomendation
        {
            get => _recomendation;
            set
            {
                if (_recomendation != value)
                {
                    _recomendation = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}