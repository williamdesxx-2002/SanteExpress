using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class AdminDashboardView : Window
    {
        public AdminDashboardView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user != null)
            {
                TxtUserName.Text = $"{user.Prenom} {user.Nom}";
                TxtUserEmail.Text = user.Email;
                TxtRole.Text = user.Role.ToString();
            }
            TxtDateHeader.Text = DateTime.Now.ToString("dddd dd MMMM yyyy");
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            var stats = RdvService.GetStats();
            TxtStatRdv.Text = stats.rdvAujourdhui.ToString();
            TxtStatAttente.Text = stats.enAttente.ToString();
            TxtStatAnnules.Text = stats.annules.ToString();
            TxtStatMedecins.Text = stats.medecins.ToString();

            DgRdvJour.ItemsSource = RdvService.GetRdvDuJour();

            var notifs = RdvService.GetNotificationsNonLues(SessionService.CurrentUser!.Id);
            TxtNotifBadge.Text = $"🔔 {notifs.Count} notification(s)";
        }

        private void LoadDemandes()
        {
            DgDemandes.ItemsSource = RdvService.GetDemandesEnAttente();
            var medecins = RdvService.GetMedecins();
            CbMedecinConfirm.ItemsSource = medecins.Select(m => new
            {
                m.Id,
                DisplayName = $"Dr. {m.Utilisateur?.Prenom} {m.Utilisateur?.Nom} — {m.Specialite?.Libelle}"
            }).ToList();
        }

        private void LoadPlanning()
        {
            DgPlanning.ItemsSource = RdvService.GetPlanningGeneral();
        }

        private void LoadMedecins()
        {
            DgMedecins.ItemsSource = RdvService.GetMedecins();
        }

        private void SetActiveNav(Button active)
        {
            foreach (var btn in new[] { BtnNavDashboard, BtnNavDemandes, BtnNavPlanning, BtnNavMedecins })
                btn.Style = FindResource("SidebarMenuItem") as Style;
            active.Style = FindResource("SidebarMenuItemActive") as Style;
        }

        private void NavDashboard_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavDashboard);
            TxtPageTitle.Text = "Tableau de bord";
            MainTabs.SelectedIndex = 0;
            LoadDashboard();
        }

        private void NavDemandes_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavDemandes);
            TxtPageTitle.Text = "Demandes de Rendez-vous";
            MainTabs.SelectedIndex = 1;
            LoadDemandes();
        }

        private void NavPlanning_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavPlanning);
            TxtPageTitle.Text = "Planning général";
            MainTabs.SelectedIndex = 2;
            LoadPlanning();
        }

        private void NavMedecins_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavMedecins);
            TxtPageTitle.Text = "Gestion des Médecins";
            MainTabs.SelectedIndex = 3;
            LoadMedecins();
        }

        private void BtnConfirmerRdv_Click(object sender, RoutedEventArgs e)
        {
            var demande = DgDemandes.SelectedItem as DemandeRDV;
            if (demande == null) { MessageBox.Show("Veuillez sélectionner une demande.", "Avertissement"); return; }
            if (DpConfirm.SelectedDate == null) { MessageBox.Show("Veuillez sélectionner une date.", "Avertissement"); return; }

            dynamic? med = CbMedecinConfirm.SelectedItem;
            if (med == null) { MessageBox.Show("Veuillez sélectionner un médecin.", "Avertissement"); return; }

            if (!TimeSpan.TryParse(TxtHeureConfirm.Text, out var heure))
            { MessageBox.Show("Format heure invalide (HH:mm).", "Erreur"); return; }

            var dateHeure = DpConfirm.SelectedDate.Value.Add(heure);
            bool ok = RdvService.ConfirmerRdv(demande.Id, med.Id, dateHeure);

            if (!ok) { MessageBox.Show("Conflit de créneau détecté !", "Erreur"); return; }

            MessageBox.Show("Rendez-vous confirmé avec succès !", "Succès",
                MessageBoxButton.OK, MessageBoxImage.Information);
            LoadDemandes();
            LoadDashboard();
        }

        private void BtnAjouterMedecin_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = SessionService.CurrentUser;
            if (currentUser == null ||
                (currentUser.Role != Role.Administrateur && currentUser.Role != Role.Secretaire))
            {
                MessageBox.Show("Accès refusé.", "Sécurité",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var form = new AddMedecinView
            {
                Owner = this
            };

            var created = form.ShowDialog();
            if (created == true)
            {
                LoadMedecins();
                LoadDashboard();
            }
        }

        private void BtnModifierMedecin_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = SessionService.CurrentUser;
            if (currentUser == null ||
                (currentUser.Role != Role.Administrateur && currentUser.Role != Role.Secretaire))
            {
                MessageBox.Show("Accès refusé.", "Sécurité",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DgMedecins.SelectedItem is not Medecin selected)
            {
                MessageBox.Show("Veuillez sélectionner un médecin à modifier.", "Information",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var form = new EditMedecinView(selected) { Owner = this };
            var updated = form.ShowDialog();
            if (updated == true)
            {
                LoadMedecins();
                LoadDashboard();
            }
        }

        private void BtnDesactiverMedecin_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = SessionService.CurrentUser;
            if (currentUser == null ||
                (currentUser.Role != Role.Administrateur && currentUser.Role != Role.Secretaire))
            {
                MessageBox.Show("Accès refusé.", "Sécurité",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DgMedecins.SelectedItem is not Medecin selected)
            {
                MessageBox.Show("Veuillez sélectionner un médecin à désactiver.", "Information",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Confirmer la désactivation du Dr. {selected.Utilisateur?.Prenom} {selected.Utilisateur?.Nom} ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            var result = AuthService.DesactiverMedecin(selected.Id);
            if (!result.success)
            {
                MessageBox.Show(result.message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show(result.message, "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadMedecins();
            LoadDashboard();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Logout();
            new LoginView().Show();
            Close();
        }
    }
}
