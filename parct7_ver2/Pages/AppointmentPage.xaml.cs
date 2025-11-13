using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace parct7_ver2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public Pacient CurrentPacient { get; set; }
        public ObservableCollection<Pacient> AllPacients { get; set; }
        public Appointment NewAppointment { get; set; } = new Appointment();

        public AppointmentPage(Doctor DoctorInfo,Pacient SelectedPacient, ObservableCollection<Pacient> pacients)
        {
            InitializeComponent();
            CurrentDoctor = DoctorInfo;
            CurrentPacient = SelectedPacient;
            AllPacients = pacients;
            NewAppointment.Date = DateTime.Now.ToString();
            NewAppointment.DoctorFIO = $"{DoctorInfo.Midname} {DoctorInfo.Name} {DoctorInfo.LastName}";
            coming_of_age.Text = " "+ControlComingOfAge(CurrentPacient.Birthday).ToString();

            DataContext = this;
        }

        public string ControlComingOfAge(DateTime paacient) 
        {
            DateTime today = DateTime.Today;
            int dop = 0;
            if (today.Year == paacient.Year)
            {
                if (today.Month <= paacient.Month)
                {
                    if (today.Day <= paacient.Day)
                        dop = 1;
                }
            }
            int age = (today.Year - paacient.Year) + dop;
            MessageBox.Show(age.ToString());
            if (age >= 18)
                return $"{age} (Совершеннолетний)";
            else
                return $"{age} (Не совершеннолетний)";
            
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            CurrentPacient.AppointmentStories.Add(new Appointment
            {
                Date = NewAppointment.Date,
                DoctorFIO = $"{CurrentDoctor.Midname} {CurrentDoctor.Name} {CurrentDoctor.LastName}",
                Diagnos = NewAppointment.Diagnos,
                Recomendation = NewAppointment.Recomendation
            });


            SavePatientToFile(CurrentPacient);

            var index = AllPacients.IndexOf(CurrentPacient);
            if (index >= 0)
            {
                AllPacients[index] = CurrentPacient;
            }

            NewAppointment = new Appointment
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorFIO = $"{CurrentDoctor.Midname} {CurrentDoctor.Name} {CurrentDoctor.LastName}"
            };
            OnPropertyChanged(nameof(NewAppointment));

            MessageBox.Show("Прием сохранен");
        }

        private void SavePatientToFile(Pacient patient)
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            string fileName = $"P_{patient.PacientId}.json";
            patient.Diagnos = NewAppointment.Diagnos;
  
            string jsonString = JsonSerializer.Serialize(patient, options);
            File.WriteAllText(fileName, jsonString);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
