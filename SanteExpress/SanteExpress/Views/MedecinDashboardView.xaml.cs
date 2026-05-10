using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using SanteExpress.Models;
using SanteExpress.Services;

namespace SanteExpress.Views
{
    public partial class MedecinDashboardView : Window
    {
        private Medecin? _medecin;

        public MedecinDashboardView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user == null) return;

            using var db = new AppDbContext();
            _medecin = db.Medecins
                .Include(m => m.Utilisateur)
                .Include(m => m.Specialite)
                .FirstOrDefault(m => m.UtilisateurId == user.Id);

            TxtMedecinName.Text = $"Dr. {user.Prenom} {user.Nom}";
            TxtMedecinSpec.Text = _medecin?.Specialite?.Libelle ?? "";
            LoadPlanning();
        }

        private void LoadPlanning()
        {
            if (_medecin == null) return;
            DgPlanning.ItemsSource = RdvService.GetRdvMedecin(_medecin.Id)
                .Where(r => r.DateHeure >= DateTime.Today)
                .OrderBy(r => r.DateHeure).ToList();
        }

        private void LoadDispos()
        {
            if (_medecin == null) return;
            using var db = new AppDbContext();
            DgDispos.ItemsSource = db.Disponibilites
                .Where(d => d.MedecinId == _medecin.Id).ToList();
        }

        private void LoadProfil()
        {
            var user = SessionService.CurrentUser;
            if (user == null || _medecin == null) return;
            TxtProfilNom.Text = $"Nom : Dr. {user.Prenom} {user.Nom}";
            TxtProfilEmail.Text = $"Email : {user.Email}";
            TxtProfilSpec.Text = $"Spécialité : {_medecin.Specialite?.Libelle}";
            TxtProfilOrdre.Text = $"N° Ordre : {_medecin.NumeroOrdre}";
            TxtProfilCabinet.Text = $"Cabinet : {_medecin.Cabinet}";
        }

        private void SetActiveNav(Button active)
        {
            foreach (var btn in new[] { BtnNavPlanning, BtnNavDispos, BtnNavProfil })
                btn.Style = FindResource("SidebarMenuItem") as Style;
            active.Style = FindResource("SidebarMenuItemActive") as Style;
        }

        private void NavPlanning_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavPlanning);
            TxtPageTitle.Text = "Mon planning";
            MainTabs.SelectedIndex = 0;
            LoadPlanning();
        }

        private void NavDispos_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavDispos);
            TxtPageTitle.Text = "Mes disponibilités";
            MainTabs.SelectedIndex = 1;
            LoadDispos();
        }

        private void NavProfil_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(BtnNavProfil);
            TxtPageTitle.Text = "Mon profil";
            MainTabs.SelectedIndex = 2;
            LoadProfil();
        }

        private void BtnAjouterDispo_Click(object sender, RoutedEventArgs e)
        {
            if (_medecin == null) return;
            if (!TimeSpan.TryParse(TxtDebut.Text, out var debut) ||
                !TimeSpan.TryParse(TxtFin.Text, out var fin))
            {
                MessageBox.Show("Format heure invalide (HH:mm).", "Erreur");
                return;
            }

            if (fin <= debut)
            {
                MessageBox.Show("L'heure de fin doit être supérieure à l'heure de début.", "Erreur");
                return;
            }

            using var db = new AppDbContext();
            db.Disponibilites.Add(new Disponibilite
            {
                MedecinId = _medecin.Id,
                JourSemaine = CbJour.SelectedIndex + 1,
                HeureDebut = debut,
                HeureFin = fin
            });
            db.SaveChanges();
            MessageBox.Show("Disponibilité ajoutée.", "Succès");
            LoadDispos();
        }

        private void BtnModifierDispo_Click(object sender, RoutedEventArgs e)
        {
            if (_medecin == null) return;
            if (DgDispos.SelectedItem is not Disponibilite selected)
            {
                MessageBox.Show("Veuillez sélectionner une disponibilité à modifier.", "Information");
                return;
            }

            if (!TimeSpan.TryParse(TxtDebut.Text, out var debut) ||
                !TimeSpan.TryParse(TxtFin.Text, out var fin))
            {
                MessageBox.Show("Format heure invalide (HH:mm).", "Erreur");
                return;
            }

            if (fin <= debut)
            {
                MessageBox.Show("L'heure de fin doit être supérieure à l'heure de début.", "Erreur");
                return;
            }

            using var db = new AppDbContext();
            var dispo = db.Disponibilites.FirstOrDefault(d => d.Id == selected.Id && d.MedecinId == _medecin.Id);
            if (dispo == null)
            {
                MessageBox.Show("Disponibilité introuvable.", "Erreur");
                return;
            }

            dispo.JourSemaine = CbJour.SelectedIndex + 1;
            dispo.HeureDebut = debut;
            dispo.HeureFin = fin;
            db.SaveChanges();

            MessageBox.Show("Disponibilité modifiée.", "Succès");
            LoadDispos();
        }

        private void BtnSupprimerDispo_Click(object sender, RoutedEventArgs e)
        {
            if (_medecin == null) return;
            if (DgDispos.SelectedItem is not Disponibilite selected)
            {
                MessageBox.Show("Veuillez sélectionner une disponibilité à supprimer.", "Information");
                return;
            }

            var confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette disponibilité ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var dispo = db.Disponibilites.FirstOrDefault(d => d.Id == selected.Id && d.MedecinId == _medecin.Id);
            if (dispo == null)
            {
                MessageBox.Show("Disponibilité introuvable.", "Erreur");
                return;
            }

            db.Disponibilites.Remove(dispo);
            db.SaveChanges();

            MessageBox.Show("Disponibilité supprimée.", "Succès");
            LoadDispos();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Logout();
            new LoginView().Show();
            Close();
        }
    }
}
