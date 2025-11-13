using parct7_ver2.Clases;
using System.Configuration;
using System.Data;
using System.Windows;

namespace parct7_ver2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeHelper.ApplySaved();
        }
    }

}
