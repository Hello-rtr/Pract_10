using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Page
    {
        public Doctor doctor = new Doctor();

        public Registration()
        {
            InitializeComponent();
        }

        private void RegistrationDoctor(object sender, RoutedEventArgs e)
        {
            doctor = (Doctor)Resources["DoctorVhod"];
            Random rnd = new Random();
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            doctor.DoctorId = rnd.Next(10000, 100000);
            string jsonString = JsonSerializer.Serialize(doctor, options);
            File.WriteAllText($"D_{doctor.DoctorId}.json", jsonString);
            MessageBox.Show($"Регистрация успешна.\nID:{doctor.DoctorId}");
            Clipboard.SetText(doctor.DoctorId.ToString());
            NavigationService.GoBack();
        }
    }
}
