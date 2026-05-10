using System.Linq;
using System.Windows;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class EditMedecinView : Window
    {
        private readonly int _medecinId;

        public EditMedecinView(Medecin medecin)
        {
            _medecinId = medecin.Id;
            InitializeComponent();
            Loaded += (_, _) => LoadData(medecin);
        }

        private void LoadData(Medecin medecin)
        {
            var specialites = RdvService.GetSpecialites();
            CbSpecialite.ItemsSource = specialites;
            CbSpecialite.SelectedItem = specialites.FirstOrDefault(s => s.Id == medecin.SpecialiteId);

            TxtNom.Text = medecin.Utilisateur?.Nom ?? "";
            TxtPrenom.Text = medecin.Utilisateur?.Prenom ?? "";
            TxtEmail.Text = medecin.Utilisateur?.Email ?? "";
            TxtNumeroOrdre.Text = medecin.NumeroOrdre;
            TxtCabinet.Text = medecin.Cabinet;
            TxtExperience.Text = medecin.Experience.ToString();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ErrorBanner.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(TxtNom.Text) ||
                string.IsNullOrWhiteSpace(TxtPrenom.Text) ||
                string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                ShowError("Nom, prénom et email sont obligatoires.");
                return;
            }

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

            var result = AuthService.UpdateMedecin(
                _medecinId,
                TxtNom.Text.Trim(),
                TxtPrenom.Text.Trim(),
                TxtEmail.Text.Trim(),
                specialite.Id,
                TxtNumeroOrdre.Text.Trim(),
                TxtCabinet.Text.Trim(),
                experience,
                TxtPassword.Password.Trim());

            if (!result.success)
            {
                ShowError(result.message);
                return;
            }

            MessageBox.Show("Le médecin a été modifié avec succès.", "Succès",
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
