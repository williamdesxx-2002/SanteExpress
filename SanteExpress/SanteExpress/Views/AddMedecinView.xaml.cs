using System.Linq;
using System.Windows;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class AddMedecinView : Window
    {
        public AddMedecinView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var specialites = RdvService.GetSpecialites();
            CbSpecialite.ItemsSource = specialites;
            if (specialites.Any()) CbSpecialite.SelectedIndex = 0;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            ErrorBanner.Visibility = Visibility.Collapsed;

            var nom = TxtNom.Text.Trim();
            var prenom = TxtPrenom.Text.Trim();
            var email = TxtEmail.Text.Trim();
            var password = TxtPassword.Password;
            var numeroOrdre = TxtNumeroOrdre.Text.Trim();
            var cabinet = TxtCabinet.Text.Trim();

            if (CbSpecialite.SelectedItem is not Specialite specialite)
            {
                ShowError("Veuillez sélectionner une spécialité.");
                return;
            }

            if (!int.TryParse(TxtExperience.Text.Trim(), out var experience) || experience < 0)
            {
                ShowError("L'expérience doit être un nombre positif.");
                return;
            }

            var result = AuthService.RegisterMedecin(
                nom,
                prenom,
                email,
                password,
                specialite.Id,
                numeroOrdre,
                cabinet,
                experience);

            if (!result.success)
            {
                ShowError(result.message);
                return;
            }

            MessageBox.Show("Le médecin a été créé avec succès.", "Succès",
                MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorBanner.Visibility = Visibility.Visible;
        }
    }
}
