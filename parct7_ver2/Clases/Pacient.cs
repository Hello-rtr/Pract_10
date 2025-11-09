using parct7_ver2.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace parct7_ver2
{
    public class Pacient : INotifyPropertyChanged
    {
        private string _name = "";
        private string _midname = "";
        private string _lastName = "";
        private DateTime _birthday;
        private string _lastAppoitment = "";
        private string _diagnos = "";
        private Int64 _number;
        private string _recomendation = "";


        public int PacientId
        {
            get;
            set;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Midname
        {
            get => _midname;
            set
            {
                if (_midname != value)
                {
                    _midname = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastAppoitment
        {
            get => _lastAppoitment;
            set
            {
                if (_lastAppoitment != value)
                {
                    _lastAppoitment = value;
                    OnPropertyChanged();
                }
            }
        }
        public Int64 Number
        {
            get => _number;
            set
            {
                if (_number != value)
                {
                    _number = value;
                    OnPropertyChanged();
                }
            }
        }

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

        //public string Recomendation
        //{
        //    get => _recomendation;
        //    set
        //    {
        //        if (_recomendation != value)
        //        {
        //            _recomendation = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}

        private ObservableCollection<Appointment> _appointmentStories = new ObservableCollection<Appointment>();
        public ObservableCollection<Appointment> AppointmentStories
        {
            get => _appointmentStories;
            set
            {
                if (_appointmentStories != value)
                {
                    _appointmentStories = value;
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
