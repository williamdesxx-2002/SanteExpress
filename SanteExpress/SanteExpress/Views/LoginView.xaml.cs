using System.Windows;
using System.Windows.Input;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            TxtEmail.Focus();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
        private void BtnMinimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void TxtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) TxtPassword.Focus();
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) DoLogin();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e) => DoLogin();

        private void DoLogin()
        {
            ErrorBanner.Visibility = Visibility.Collapsed;
            var email = TxtEmail.Text.Trim();
            var password = TxtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Veuillez remplir tous les champs.");
                return;
            }

            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "Connexion en cours...";

            var user = AuthService.Login(email, password);

            BtnLogin.IsEnabled = true;
            BtnLogin.Content = "Se connecter";

            if (user == null)
            {
                ShowError("Email ou mot de passe incorrect.");
                TxtPassword.Clear();
                return;
            }

            SessionService.SetUser(user);
            OpenDashboard(user);
        }

        private void ShowError(string msg)
        {
            ErrorMessage.Text = msg;
            ErrorBanner.Visibility = Visibility.Visible;
        }

        private void OpenDashboard(Utilisateur user)
        {
            Window dashboard = user.Role switch
            {
                Role.Administrateur or Role.Secretaire => new AdminDashboardView(),
                Role.Medecin => new MedecinDashboardView(),
                Role.Patient => new PatientDashboardView(),
                _ => new PatientDashboardView()
            };
            dashboard.Show();
            Close();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            var reg = new RegisterView
            {
                Owner = this
            };
            reg.ShowDialog();
            Show();
            Activate();
        }
    }
}
