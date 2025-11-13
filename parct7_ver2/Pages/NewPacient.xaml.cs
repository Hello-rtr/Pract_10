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
    /// Логика взаимодействия для NewPacient.xaml
    /// </summary>
    public partial class NewPacient : Page
    {
        public Pacient pacient = new Pacient();

        public NewPacient()
        {
            Random rnd = new Random();
            pacient.PacientId = rnd.Next(1000000, 10000000);
            DataContext = pacient;
            InitializeComponent();
        }

        private void RegistrationPacient(object sender, EventArgs e)
        {

            
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            
            string jsonString = JsonSerializer.Serialize(pacient, options);
            File.WriteAllText($"P_{pacient.PacientId}.json", jsonString);
            MessageBox.Show($"Регистрация успешна.");
            NavigationService.GoBack();
        }
    }
}
