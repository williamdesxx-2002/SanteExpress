using System.Windows;
using System.Windows.Input;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            ErrorBanner.Visibility = Visibility.Collapsed;

            var nom = TxtNom.Text.Trim();
            var prenom = TxtPrenom.Text.Trim();
            var email = TxtEmail.Text.Trim();
            var password = TxtPassword.Password;
            var tel = TxtTel.Text.Trim();
            var adresse = TxtAdresse.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(prenom) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Veuillez remplir tous les champs obligatoires.");
                return;
            }

            if (DpNaissance.SelectedDate == null)
            {
                ShowError("Veuillez sélectionner votre date de naissance.");
                return;
            }

            var sexe = CbSexe.SelectedIndex == 1 ? Sexe.Feminin :
                       CbSexe.SelectedIndex == 2 ? Sexe.Autre : Sexe.Masculin;

            var ok = AuthService.Register(nom, prenom, email, password,
                DpNaissance.SelectedDate.Value, sexe, tel, adresse);

            if (!ok)
            {
                ShowError("Cet email est déjà utilisé. Veuillez en choisir un autre.");
                return;
            }

            MessageBox.Show("Compte créé avec succès ! Vous pouvez maintenant vous connecter.",
                "Inscription réussie", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void ShowError(string msg)
        {
            ErrorMessage.Text = msg;
            ErrorBanner.Visibility = Visibility.Visible;
        }

    }
}
