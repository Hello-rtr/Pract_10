using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    /// Логика взаимодействия для RedactPacient.xaml
    /// </summary>
    public partial class RedactPacient : Page
    {
        Pacient PacientInformation;

        public RedactPacient(Pacient pacientinfo)
        {
            PacientInformation = pacientinfo;
            DataContext = PacientInformation;
            InitializeComponent();
        }

        private void ChangeDetails(object sender, RoutedEventArgs e)
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            PacientInformation.PacientId = PacientInformation.PacientId;
            string jsonString = JsonSerializer.Serialize(PacientInformation, options);
            File.WriteAllText($"P_{PacientInformation.PacientId}.json", jsonString);
            MessageBox.Show($"Данные изменены успешно.");
            NavigationService.GoBack();
        }
    }
}
