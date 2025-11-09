using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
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
    /// Логика взаимодействия для Entrance.xaml
    /// </summary>
    public partial class Entrance : Page
    {
        public Doctor doctor = new Doctor();

        private void SignIn(object sender, RoutedEventArgs e)
        {
            doctor = (Doctor)Resources["DoctorVhod"];
            string doctorSignIn = $"D_{doctor.DoctorId}.json";
            string doctorJsonString = File.ReadAllText(doctorSignIn);
            var doctorJsonRead = JsonSerializer.Deserialize<Doctor>(doctorJsonString);
            if (doctor.Password == doctorJsonRead.Password)
            {
                doctor.Name = doctorJsonRead.Name;
                doctor.Midname = doctorJsonRead.Midname;
                doctor.LastName = doctorJsonRead.LastName;
                doctor.Speciality = doctorJsonRead.Speciality;
                MessageBox.Show($"Добро пожаловать, {doctor.Name} {doctor.Midname}.");
                NavigationService.Navigate(new MainPage(doctor));
            }
            else
            {
                MessageBox.Show("Неверный пароль");
            }
        }

        public Entrance()
        {
            InitializeComponent();
        }

        private void Registration(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registration());
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void IdTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
