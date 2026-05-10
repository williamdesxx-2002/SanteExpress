using System.Windows;
using SanteExpress.Services;

namespace SanteExpress
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DatabaseService.Initialize();
        }
    }
}
