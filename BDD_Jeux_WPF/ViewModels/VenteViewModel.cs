using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Helpers;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.Services.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BDD_Jeux_WPF.ViewModels
{
    public class VenteViewModel : ViewModelBase
    {
        // ==================== SERVICES ====================

        private readonly IVenteService _venteService;
        private readonly IDialogService _dialogService;
        private readonly IEmailService _emailService;
        private readonly string _connectionString;

        // ==================== COLLECTIONS ====================

        private ObservableCollection<C_Ventes> _ventes = new();
        public ObservableCollection<C_Ventes> Ventes
        {
            get => _ventes;
            set => SetProperty(ref _ventes, value);
        }

        private ObservableCollection<AcheteurComboItem> _acheteursDisponibles = new();
        public ObservableCollection<AcheteurComboItem> AcheteursDisponibles
        {
            get => _acheteursDisponibles;
            set => SetProperty(ref _acheteursDisponibles, value);
        }

        // ==================== SÉLECTION ====================

        private C_Ventes? _venteSelectionnee;
        public C_Ventes? VenteSelectionnee
        {
            get => _venteSelectionnee;
            set
            {
                if (SetProperty(ref _venteSelectionnee, value))
                {
                    ChargerVenteDansFormulaire();
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        // ==================== FORMULAIRE ====================

        private string _titreJeux = string.Empty;
        public string TitreJeux
        {
            get => _titreJeux;
            set => SetProperty(ref _titreJeux, value);
        }

        private AcheteurComboItem? _acheteurSelectionne;
        public AcheteurComboItem? AcheteurSelectionne
        {
            get => _acheteurSelectionne;
            set
            {
                if (SetProperty(ref _acheteurSelectionne, value))
                {
                    EmailAcheteur = value?.Email ?? string.Empty;
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _prix = string.Empty;
        public string Prix
        {
            get => _prix;
            set => SetProperty(ref _prix, value);
        }

        private DateTime _dateVente = DateTime.Today;
        public DateTime DateVente
        {
            get => _dateVente;
            set => SetProperty(ref _dateVente, value);
        }

        private string _idVenteRecherche = string.Empty;
        public string IdVenteRecherche
        {
            get => _idVenteRecherche;
            set => SetProperty(ref _idVenteRecherche, value);
        }

        private string _emailAcheteur = string.Empty;
        public string EmailAcheteur
        {
            get => _emailAcheteur;
            set
            {
                if (SetProperty(ref _emailAcheteur, value))
                {
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private bool _isEnvoiEnCours;
        public bool IsEnvoiEnCours
        {
            get => _isEnvoiEnCours;
            set
            {
                if (SetProperty(ref _isEnvoiEnCours, value))
                {
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        // ==================== ÉTATS ====================

        private bool _isFormEnabled;
        public bool IsFormEnabled
        {
            get => _isFormEnabled;
            set => SetProperty(ref _isFormEnabled, value);
        }

        private bool _isIdRechercheEnabled;
        public bool IsIdRechercheEnabled
        {
            get => _isIdRechercheEnabled;
            set => SetProperty(ref _isIdRechercheEnabled, value);
        }

        private ModeActionVente _modeActuel = ModeActionVente.Aucun;
        public ModeActionVente ModeActuel
        {
            get => _modeActuel;
            set
            {
                if (SetProperty(ref _modeActuel, value))
                {
                    OnPropertyChanged(nameof(TitreAction));
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string TitreAction => ModeActuel switch
        {
            ModeActionVente.Ajout => "Ajouter une vente",
            ModeActionVente.Modification => "Modifier la vente",
            ModeActionVente.Recherche => "Rechercher une vente",
            ModeActionVente.Suppression => "Supprimer une vente",
            ModeActionVente.Ticket => "Générer un ticket",
            _ => "Gestion des ventes"
        };

        // ==================== COMMANDES ====================

        public ICommand AjouterCommand { get; }
        public ICommand ListerCommand { get; }
        public ICommand ModifierCommand { get; }
        public ICommand RechercherCommand { get; }
        public ICommand SupprimerCommand { get; }
        public ICommand ValiderCommand { get; }
        public ICommand AnnulerCommand { get; }
        public ICommand TicketCommand { get; }
        public ICommand EnvoyerEmailCommand { get; }


        // ==================== CONSTRUCTEURS ====================
        public VenteViewModel() : this(new VenteService(), new DialogService(), new EmailService())
        {
        }

        public VenteViewModel(IVenteService venteService, IDialogService dialogService, IEmailService emailService)
        {
            _venteService = venteService ?? throw new ArgumentNullException(nameof(venteService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));

            var cs = ConfigurationManager.ConnectionStrings["maConnexion"];
            _connectionString = cs?.ConnectionString ?? string.Empty;

            // Commandes standards
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => ModeActuel == ModeActionVente.Aucun);
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => ModeActuel == ModeActionVente.Aucun && VenteSelectionnee != null);
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => ModeActuel == ModeActionVente.Aucun);
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => ModeActuel == ModeActionVente.Aucun && VenteSelectionnee != null);
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => ModeActuel != ModeActionVente.Aucun);
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionVente.Aucun);
            TicketCommand = new RelayCommand(_ => ExecuterTicket(), _ => ModeActuel == ModeActionVente.Aucun);

            // Commande Email
            EnvoyerEmailCommand = new RelayCommand(
                _ => EnvoyerEmailWrapper(),
                _ => VenteSelectionnee != null && !IsEnvoiEnCours && !string.IsNullOrWhiteSpace(EmailAcheteur)
            );

            ChargerDonnees();
        }

        public VenteViewModel(string connectionString)
            : this(new VenteService(connectionString), new DialogService(), new EmailService())
        {
        }

        // ==================== MÉTHODES DE CHARGEMENT ====================
        private void ChargerDonnees()
        {
            try
            {
                ChargerVentes();
                ChargerAcheteurs();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ChargerVentes()
        {
            var liste = _venteService.ListerVentes();
            Ventes = new ObservableCollection<C_Ventes>(liste);
        }

        private void ChargerAcheteurs()
        {
            var acheteurs = new G_Acheteur(_connectionString).ListerAcheteur();
            AcheteursDisponibles = new ObservableCollection<AcheteurComboItem>(
                acheteurs.Select(a => new AcheteurComboItem
                {
                    Id = a.IDACHETEUR,
                    Nom = a.NOM ?? string.Empty,
                    Prenom = a.PRENOM ?? string.Empty,
                    Email = a.EMAIL ?? string.Empty,
                    Affichage = $"{a.IDACHETEUR} - {a.NOM} {a.PRENOM}"
                })
            );
        }

        private void ChargerVenteDansFormulaire()
        {
            if (VenteSelectionnee == null)
            {
                ViderFormulaire();
                return;
            }

            TitreJeux = VenteSelectionnee.JEUX ?? string.Empty;
            AcheteurSelectionne = AcheteursDisponibles.FirstOrDefault(a => a.Id == VenteSelectionnee.IDACHETEUR);
            Prix = VenteSelectionnee.PRIX.ToString("F2");
            DateVente = VenteSelectionnee.DATEVENTE;
        }

        private void ViderFormulaire()
        {
            TitreJeux = string.Empty;
            AcheteurSelectionne = null;
            Prix = string.Empty;
            DateVente = DateTime.Today;
            IdVenteRecherche = string.Empty;
            EmailAcheteur = string.Empty;
        }

        // ==================== COMMANDES CRUD ====================
        private void ExecuterAjouter()
        {
            ViderFormulaire();
            VenteSelectionnee = null;
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            ModeActuel = ModeActionVente.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerVentes();
                _dialogService.ShowMessage($"{Ventes.Count} vente(s) chargée(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (VenteSelectionnee == null) return;
            ChargerVenteDansFormulaire();
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            ModeActuel = ModeActionVente.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = true;
            ModeActuel = ModeActionVente.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (VenteSelectionnee == null) return;

            string info = $"Vente N°{VenteSelectionnee.IDVENTE} - {VenteSelectionnee.JEUX}";
            if (_dialogService.ShowConfirmation($"Supprimer \"{info}\" ?"))
            {
                try
                {
                    _venteService.SupprimerVente(VenteSelectionnee.IDVENTE);
                    Ventes.Remove(VenteSelectionnee);
                    VenteSelectionnee = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Vente supprimée.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur : {ex.Message}");
                }
            }
        }

        private void ExecuterTicket()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = true;
            ModeActuel = ModeActionVente.Ticket;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionVente.Ajout: ValiderAjout(); break;
                case ModeActionVente.Modification: ValiderModification(); break;
                case ModeActionVente.Recherche: ValiderRecherche(); break;
                case ModeActionVente.Ticket: ValiderTicket(); break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionVente.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            if (VenteSelectionnee != null)
                ChargerVenteDansFormulaire();
            else
                ViderFormulaire();
        }

        // ==================== EMAIL ====================
        // Wrapper synchrone pour appeler la méthode async depuis RelayCommand. 

        private async void EnvoyerEmailWrapper()
        {
            await EnvoyerEmailAsync();
        }

        // Envoie le ticket par email à l'acheteur.
        private async Task EnvoyerEmailAsync()
        {
            if (VenteSelectionnee == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner une vente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailAcheteur))
            {
                _dialogService.ShowWarning("L'adresse email est requise.");
                return;
            }

            if (!_emailService.EstConfigure())
            {
                _dialogService.ShowError(
                    "Service email non configuré.\n\n" +
                    "Ouvrez Services/EmailService.cs et configurez :\n" +
                    "- _smtpUsername = votre email\n" +
                    "- _smtpPassword = mot de passe d'application\n" +
                    "- _expediteurEmail = votre email\n\n" +
                    "Pour Gmail : https://myaccount.google.com/apppasswords");
                return;
            }

            IsEnvoiEnCours = true;

            try
            {
                var acheteur = AcheteursDisponibles.FirstOrDefault(a => a.Id == VenteSelectionnee.IDACHETEUR);

                var ticketInfo = new TicketEmailInfo
                {
                    IdVente = VenteSelectionnee.IDVENTE,
                    DateVente = VenteSelectionnee.DATEVENTE,
                    TitreJeu = VenteSelectionnee.JEUX ?? string.Empty,
                    NomAcheteur = acheteur?.Nom ?? "Client",
                    PrenomAcheteur = acheteur?.Prenom ?? "",
                    Prix = VenteSelectionnee.PRIX
                };

                bool succes = await _emailService.EnvoyerTicketVenteAsync(EmailAcheteur, ticketInfo);

                if (succes)
                {
                    _dialogService.ShowMessage($"Email envoyé à {EmailAcheteur} !");
                }
                else
                {
                    _dialogService.ShowError("Échec de l'envoi.  Vérifiez la configuration.");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur :  {ex.Message}");
            }
            finally
            {
                IsEnvoiEnCours = false;
            }
        }

        // ==================== VALIDATIONS ====================

        private void ValiderAjout()
        {
            if (!ValiderFormulaire()) return;

            try
            {
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));
                int nouvelId = _venteService.AjouterVente(TitreJeux, AcheteurSelectionne!.Id, prixValue, DateVente);

                var nouvelle = new C_Ventes(nouvelId, TitreJeux, AcheteurSelectionne.Id, prixValue, DateVente);
                Ventes.Add(nouvelle);
                VenteSelectionnee = nouvelle;

                _dialogService.ShowMessage("Vente ajoutée.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur :  {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (VenteSelectionnee == null || !ValiderFormulaire()) return;

            try
            {
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));
                _venteService.ModifierVente(VenteSelectionnee.IDVENTE, TitreJeux, AcheteurSelectionne!.Id, prixValue, DateVente);

                VenteSelectionnee.JEUX = TitreJeux;
                VenteSelectionnee.IDACHETEUR = AcheteurSelectionne.Id;
                VenteSelectionnee.PRIX = prixValue;
                VenteSelectionnee.DATEVENTE = DateVente;

                _dialogService.ShowMessage("Vente modifiée.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void ValiderRecherche()
        {
            if (!int.TryParse(IdVenteRecherche, out int id))
            {
                _dialogService.ShowError("ID invalide.");
                return;
            }

            var vente = Ventes.FirstOrDefault(v => v.IDVENTE == id);
            if (vente != null)
            {
                VenteSelectionnee = vente;
                _dialogService.ShowMessage($"Vente N°{id} trouvée.");
            }
            else
            {
                _dialogService.ShowWarning($"Aucune vente avec l'ID {id}.");
            }
            TerminerAction();
        }

        private void ValiderTicket()
        {
            if (!int.TryParse(IdVenteRecherche, out int id))
            {
                _dialogService.ShowError("ID invalide.");
                return;
            }

            var vente = Ventes.FirstOrDefault(v => v.IDVENTE == id);
            if (vente == null)
            {
                _dialogService.ShowError("Vente non trouvée.");
                TerminerAction();
                return;
            }

            var acheteur = AcheteursDisponibles.FirstOrDefault(a => a.Id == vente.IDACHETEUR);

            var sb = new StringBuilder();
            sb.AppendLine("╔═══════════════════════════════════════╗");
            sb.AppendLine("║         TICKET DE CAISSE              ║");
            sb.AppendLine("╠═══════════════════════════════════════╣");
            sb.AppendLine($"║  N° Vente  : {vente.IDVENTE,-24}     ║");
            sb.AppendLine($"║  Date      : {vente.DATEVENTE: dd/MM/yyyy,-21}║");
            sb.AppendLine($"║  Jeu       : {vente.JEUX,-24}        ║");
            sb.AppendLine($"║  Acheteur  : {acheteur?.Prenom} {acheteur?.Nom,-15}║");
            sb.AppendLine("╠═══════════════════════════════════════╣");
            sb.AppendLine($"║  TOTAL     : {vente.PRIX,10: N2} €   ║");
            sb.AppendLine("╚═══════════════════════════════════════╝");

            var sfd = new SaveFileDialog
            {
                Filter = "Texte (*.txt)|*.txt",
                FileName = $"Ticket_{id}.txt"
            };

            if (sfd.ShowDialog() == true)
            {
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                _dialogService.ShowMessage($"Ticket enregistré :  {sfd.FileName}");
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true }); } catch { }
            }

            TerminerAction();
        }

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(TitreJeux))
            {
                _dialogService.ShowError("Le titre est obligatoire.");
                return false;
            }
            if (AcheteurSelectionne == null)
            {
                _dialogService.ShowError("Sélectionnez un acheteur.");
                return false;
            }
            if (!decimal.TryParse(Prix.Replace('.', ','), out decimal p) || p < 0)
            {
                _dialogService.ShowError("Prix invalide.");
                return false;
            }
            return true;
        }

        private void TerminerAction()
        {
            ModeActuel = ModeActionVente.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
        }
    }

    // ==================== ÉNUMÉRATION ====================
    public enum ModeActionVente
    {
        Aucun,
        Ajout,
        Modification,
        Recherche,
        Suppression,
        Ticket
    }

    // ==================== CLASSE UTILITAIRE ====================
    public class AcheteurComboItem
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Affichage { get; set; } = string.Empty;
        public override string ToString() => Affichage;
    }
}