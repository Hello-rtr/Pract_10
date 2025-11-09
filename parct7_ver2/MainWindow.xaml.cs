using parct7_ver2.Clases;
using parct7_ver2.Pages;
using System.ComponentModel;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace parct7_ver2
{
    public partial class MainWindow : Window
    {
        //bool DoctorRegistr = false;
        //public Pacient pacient = new Pacient();
        //public Doctor doctor = new Doctor();

        //private int _doctorsCount;
        //public int DoctorCount
        //{
        //    get => _doctorsCount;
        //    set
        //    {
        //        if (_doctorsCount != value)
        //        {
        //            _doctorsCount = value;
        //        }
        //    }
        //}
        //private int _pacientCount;
        //public int PacientCount
        //{
        //    get => _pacientCount;
        //    set
        //    {
        //        if (_pacientCount != value)
        //        {
        //            _pacientCount = value;
        //        }
        //    }
        //}


        //private void RegistrationDoctor(object sender, EventArgs e)
        //{
        //    doctor = (Doctor)Resources["DoctorVhod"];
        //    Random rnd = new Random();
        //    var options = new JsonSerializerOptions
        //    {
        //        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        //        WriteIndented = true
        //    };
        //    doctor.DoctorId = rnd.Next(10000, 100000);
        //    string jsonString = JsonSerializer.Serialize(doctor, options);
        //    File.WriteAllText($"D_{doctor.DoctorId}.json", jsonString);
        //    MessageBox.Show($"Регистрация успешна.\nID:{doctor.DoctorId}");
        //    Clipboard.SetText(doctor.DoctorId.ToString());
        //    DoctorRegistr = true;
        //    CountUsers();

        //}

        //private void RegistrationPacient(object sender, EventArgs e)
        //{
        //    if (DoctorRegistr)
        //    {
        //        pacient = (Pacient)Resources["PacientAllInformation"];

        //        Random rnd = new Random();
        //        var options = new JsonSerializerOptions
        //        {
        //            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        //            WriteIndented = true
        //        };
        //        pacient.PacientId = rnd.Next(1000000, 10000000);
        //        string jsonString = JsonSerializer.Serialize(pacient, options);
        //        File.WriteAllText($"P_{pacient.PacientId}.json", jsonString);
        //        MessageBox.Show($"Регистрация успешна.");
        //        CountUsers();
        //        UpdateDetale();
        //    }
        //    else 
        //    {
        //        MessageBox.Show("Пожалуйста войдите или зарегистрируйтесь");
        //    }
        //}

        //public void CountUsers()
        //{
        //    int doctorsCount = Directory.GetFiles(".", "D_*.json").Length;
        //    int pacientsCount = Directory.GetFiles(".", "P_*.json").Length;
        //    DoctorCount = doctorsCount;
        //    PacientCount = pacientsCount;
        //}

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Entrance());

            //DataContext = pacient;
            //DataContext = doctor;
            //DataContext = this;
            //CountUsers();
        }

        private async void test(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }

        //public void NewRecording(object sender, RoutedEventArgs e)
        //{
        //    if (DoctorRegistr) { 
        //    pacient = (Pacient)Resources["PacientAllInformation"];
        //    var options = new JsonSerializerOptions
        //    {
        //        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        //        WriteIndented = true
        //    };
        //    var pacientJson = new Pacient
        //    {
        //        PacientId = pacient.PacientId,
        //        Name = pacient.Name,
        //        Midname = pacient.Midname,
        //        LastName = pacient.LastName,
        //        Birthday = pacient.Birthday,
        //        LastAppoitment = DateTime.Now.ToString(),
        //        Doctor = $"{doctor.Name} {doctor.Midname} {doctor.LastName} Врач: {doctor.Speciality}",
        //        Diagnos = pacient.Diagnos,
        //        Recomendation = pacient.Recomendation
        //    };
        //    string jsonString = JsonSerializer.Serialize(pacientJson, options);
        //    File.WriteAllText($"P_{pacient.PacientId}.json", jsonString);
        //    MessageBox.Show($"Запись добавлена успешно.");
        //    UpdateDetale();
        //    }
        //    else
        //    {
        //        MessageBox.Show("Пожалуйста войдите или зарегистрируйтесь");
        //    }
        //}

        //private void SignIn(object sender, RoutedEventArgs e)
        //{
        //    doctor = (Doctor)Resources["DoctorVhod"];
        //    string doctorSignIn = $"D_{doctor.DoctorId}.json";
        //    string doctorJsonString = File.ReadAllText(doctorSignIn);
        //    var doctorJsonRead = JsonSerializer.Deserialize<Doctor>(doctorJsonString);
        //    if (doctor.Password == doctorJsonRead.Password)
        //    {
        //        doctor.Name = doctorJsonRead.Name;
        //        doctor.Midname = doctorJsonRead.Midname;
        //        doctor.LastName = doctorJsonRead.LastName;
        //        doctor.Speciality = doctorJsonRead.Speciality;
        //        MessageBox.Show($"Добро пожаловать, {doctor.Name} {doctor.Midname}.");
        //        DoctorRegistr = true;
        //    }
        //    else 
        //    {
        //        MessageBox.Show("Неверный пароль");
        //        DoctorRegistr = false;
        //    }
        //}

        //private void Serch(object sender, RoutedEventArgs e)
        //{
        //    if (DoctorRegistr) {
        //    var pacient = (Pacient)Resources["PacientAllInformation"];
        //    var nameFilePacient = $"P_{pacient.PacientId}.json";
        //    string jsonPacient = File.ReadAllText(nameFilePacient);
        //    var pacientInfo = JsonSerializer.Deserialize<Pacient>(jsonPacient);
        //    pacient.Name = pacientInfo.Name;
        //    pacient.Midname = pacientInfo.Midname;
        //    pacient.LastName = pacientInfo.LastName;
        //    pacient.Birthday = pacientInfo.Birthday;
        //    pacient.LastAppoitment = pacientInfo.LastAppoitment;
        //    pacient.Doctor = pacientInfo.Doctor;
        //    pacient.Diagnos = pacientInfo.Diagnos;
        //    pacient.Recomendation = pacientInfo.Recomendation;
        //    }
        //    else
        //    {
        //        MessageBox.Show("Пожалуйста войдите или зарегистрируйтесь");
        //    }
        //}
        //private void UpdateDetale()
        //{
        //    if (DoctorRegistr)
        //    {
        //        var pacient = (Pacient)Resources["PacientAllInformation"];
        //        var nameFilePacient = $"P_{pacient.PacientId}.json";
        //        string jsonPacient = File.ReadAllText(nameFilePacient);
        //        var pacientInfo = JsonSerializer.Deserialize<Pacient>(jsonPacient);
        //        pacient.Name = pacientInfo.Name;
        //        pacient.Midname = pacientInfo.Midname;
        //        pacient.LastName = pacientInfo.LastName;
        //        pacient.Birthday = pacientInfo.Birthday;
        //        pacient.LastAppoitment = pacientInfo.LastAppoitment;
        //        pacient.Doctor = pacientInfo.Doctor;
        //        pacient.Diagnos = pacientInfo.Diagnos;
        //        pacient.Recomendation = pacientInfo.Recomendation;
        //    }
        //    else
        //    {
        //        MessageBox.Show("Пожалуйста войдите или зарегистрируйтесь");
        //    }
        //}

        //private void ChangeDetails(object sender, RoutedEventArgs e)
        //{
        //    if (DoctorRegistr) {
        //    pacient = (Pacient)Resources["PacientAllInformation"];
        //    var options = new JsonSerializerOptions
        //    {
        //        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        //        WriteIndented = true
        //    };
        //    pacient.PacientId = pacient.PacientId;
        //    string jsonString = JsonSerializer.Serialize(pacient, options);
        //    File.WriteAllText($"P_{pacient.PacientId}.json", jsonString);
        //    MessageBox.Show($"Данные изменены успешно.");
        //    UpdateDetale();
        //    }
        //    else
        //    {
        //        MessageBox.Show("Пожалуйста войдите или зарегистрируйтесь");
        //    }
        //}

        //private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        //{

        //}
    }
}