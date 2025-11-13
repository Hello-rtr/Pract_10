using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public Doctor DoctorInfo { get; set; }
        public ObservableCollection<Pacient> AllPacients { get; set; } = new ObservableCollection<Pacient>();
        public Pacient? SelectedPatient { get; set; }

        public MainPage(Doctor doctor)
        {
            InitializeComponent();
            DoctorInfo = doctor;
            LoadPatients();
        }

        private void LoadPatients()
        {
            AllPacients.Clear();
            var patientFiles = Directory.GetFiles(".", "P_*.json");
            foreach (var file in patientFiles)
            {
                string jsonString = File.ReadAllText(file);
                Pacient patient = JsonSerializer.Deserialize<Pacient>(jsonString);
                if (patient != null)
                {
                    AllPacients.Add(patient);
                }
            }
            DataContext = this;
        }

        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewPacient());
        }

        private void StartPriemButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(DoctorInfo, SelectedPatient, AllPacients));
            }
            else
            {
                MessageBox.Show("Выберите пациента для приема");
            }
        }

        private void EditInfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new RedactPacient(SelectedPatient));
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования");
            }
        }

        private void PatientList_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(DoctorInfo, SelectedPatient, AllPacients));
            }
        }

        private void UpdateInfo_Click(object sender, RoutedEventArgs e)
        {
            LoadPatients();
        }

        private void DeleteUser(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Пользователь не выбран");
                return;
            }
            bool confirm = MessageBox.Show("Вы действительно хотите удалить запись?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (confirm)
            {
                string filePath = $"P_{SelectedPatient.PacientId}.json";
                File.Delete(filePath);
                AllPacients.Remove(SelectedPatient);
            }
        }
    }
}
