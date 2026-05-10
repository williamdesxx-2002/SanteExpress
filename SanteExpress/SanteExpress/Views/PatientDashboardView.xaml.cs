using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class PatientDashboardView : Window
    {
        private int _patientId;

        public PatientDashboardView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user == null) return;

            TxtPatientName.Text = $"{user.Prenom} {user.Nom}";
            TxtPatientEmail.Text = user.Email;
            TxtBienvenue.Text = $"Bonjour, {user.Prenom} 👋";

            using var db = new AppDbContext();
            var patient = db.Patients.FirstOrDefault(p => p.UtilisateurId == user.Id);
            if (patient != null) _patientId = patient.Id;

            LoadAccueil();
            LoadFormRdv();
        }

        private void LoadAccueil()
        {
            if (_patientId == 0) return;
            var rdvs = RdvService.GetRdvPatient(_patientId)
                .Where(r => r.DateHeure >= DateTime.Today)
                .OrderBy(r => r.DateHeure).ToList();
            DgRdvPatient.ItemsSource = rdvs;

            var next = rdvs.FirstOrDefault();
            if (next == null)
            {
                PanelNextRdv.Visibility = Visibility.Collapsed;
            }
            else
            {
                PanelNextRdv.Visibility = Visibility.Visible;
                var medPrenom = next.Medecin?.Utilisateur?.Prenom ?? "";
                var medNom = next.Medecin?.Utilisateur?.Nom ?? "";
                var medLabel = $"{medPrenom} {medNom}".Trim();
                TxtNextRdv.Text =
                    $"Le {next.DateHeure:dd/MM/yyyy} à {next.DateHeure:HH:mm} — Dr. {medLabel}";
            }

            var notifs = RdvService.GetNotificationsNonLues(SessionService.CurrentUser!.Id);
            if (notifs.Count > 0)
            {
                ListNotifs.ItemsSource = notifs;
                PanelNotifs.Visibility = Visibility.Visible;
            }
        }

        private void LoadFormRdv()
        {
            CbSpecialite.ItemsSource = RdvService.GetSpecialites();
            CbSpecialite.DisplayMemberPath = "Libelle";

            var medecins = RdvService.GetMedecins();
            CbMedecin.ItemsSource = medecins.Select(m => new
            {
                m.Id,
                DisplayName = $"Dr. {m.Utilisateur?.Prenom} {m.Utilisateur?.Nom} — {m.Specialite?.Libelle}"
            }).Prepend(new { Id = 0, DisplayName = "Pas de préférence" }).ToList();
            CbMedecin.DisplayMemberPath = "DisplayName";
            CbMedecin.SelectedIndex = 0;
        }

        private void LoadHistorique()
        {
            if (_patientId == 0) return;
            DgHistorique.ItemsSource = RdvService.GetRdvPatient(_patientId);
        }

        private void SetActiveNav(Button active)
        {
            foreach (var btn in new[] { BtnNavAccueil, BtnNavDemande, BtnNavHistorique })
                btn.Style = FindResource("SidebarMenuItem") as Style;
            active.Style = FindResource("SidebarMenuItemActive") as Style;
        }

        private void NavAccueil_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavAccueil);
            TxtPageTitle.Text = "Mon espace";
            MainTabs.SelectedIndex = 0;
        }

        private void NavDemande_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavDemande);
            TxtPageTitle.Text = "Nouveau rendez-vous";
            MainTabs.SelectedIndex = 1;
        }

        private void NavHistorique_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavHistorique);
            TxtPageTitle.Text = "Historique de mes RDV";
            MainTabs.SelectedIndex = 2;
            LoadHistorique();
        }

        private void BtnSoumettreRdv_Click(object sender, RoutedEventArgs e)
        {
            if (_patientId == 0) return;

            var specialite = CbSpecialite.SelectedItem as SanteExpress.Models.Specialite;
            var motif = TxtMotif.Text.Trim();
            var creneaux = TxtCreneaux.Text.Trim();

            if (specialite == null || string.IsNullOrEmpty(motif))
            {
                MessageBox.Show("Veuillez sélectionner une spécialité et saisir un motif.", "Champs requis");
                return;
            }

            dynamic? med = CbMedecin.SelectedItem;
            int? medecinId = med?.Id == 0 ? (int?)null : med?.Id;

            RdvService.SoumettreDemandeRDV(_patientId, specialite.Id, medecinId, motif, creneaux);

            MessageBox.Show("Votre demande a été envoyée ! La secrétaire vous confirmera votre créneau.",
                "Demande envoyée", MessageBoxButton.OK, MessageBoxImage.Information);

            TxtMotif.Clear();
            TxtCreneaux.Clear();
            CbSpecialite.SelectedIndex = -1;

            NavAccueil_Click(sender, e);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Logout();
            new LoginView().Show();
            Close();
        }
    }
}
