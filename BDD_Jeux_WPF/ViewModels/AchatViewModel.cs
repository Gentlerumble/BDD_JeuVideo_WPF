using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BDD_Jeux_WPF.Helpers;
using BDD_Jeux_WPF.Services.Interfaces;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.Models;
using System.Collections.ObjectModel;
using BDD_Jeux_WPF.DataAccess;
using System.Configuration;

namespace BDD_Jeux_WPF.ViewModels
{
    public class AchatViewModel : ViewModelBase
    {
        #region ===SERVICES===
        private readonly IAchatsService _achatsService;
        private readonly IDialogService _dialogService;
        private readonly string _connectionString;
        #endregion

        #region ===COLLECTIONS OBSERVABLES===

        private ObservableCollection<C_Achats> _achats = new();

        public ObservableCollection<C_Achats> Achats
        {
            get => _achats;
            set => SetProperty(ref _achats, value);
        }

        private ObservableCollection<JeuDisplay> _jeuxDisponibles = new();

        public ObservableCollection<JeuDisplay> JeuxDisponibles
        {
            get => _jeuxDisponibles;
            set => SetProperty(ref _jeuxDisponibles, value);
        }

        private ObservableCollection<VendeurDisplay> _vendeursDisponibles = new();

        public ObservableCollection<VendeurDisplay> VendeursDisponibles
        {
            get => _vendeursDisponibles;
            set => SetProperty(ref _vendeursDisponibles, value);
        }
        #endregion

        #region ===ELEMENTS SELECTIONNE===
        private C_Achats? _achatSelectionne;
        public C_Achats? AchatSelectionne
        {
            get => _achatSelectionne;
            set
            {
                if (SetProperty(ref _achatSelectionne, value))
                {
                    ChargerAchatDansFormulaire();
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }
        #endregion

        #region ===PROPRIETES DU FORMULAIRE===

        private JeuDisplay? _jeuSelectionne;
        public JeuDisplay? JeuSelectionne
        {
            get => _jeuSelectionne;
            set => SetProperty(ref _jeuSelectionne, value);
        }

        private VendeurDisplay? _vendeurSelectionne;
        public VendeurDisplay? VendeurSelectionne
        {
            get => _vendeurSelectionne;
            set => SetProperty(ref _vendeurSelectionne, value);
        }

        private DateTime _dateAchat = DateTime.Today;
        public DateTime DateAchat
        {
            get => _dateAchat;
            set => SetProperty(ref _dateAchat, value);
        }

        private string _prix = string.Empty;
        public string Prix
        {
            get => _prix;
            set => SetProperty(ref _prix, value);
        }

        private string _idAchatRecherche = string.Empty;
        public string IdAchatRecherche
        {
            get => _idAchatRecherche;
            set => SetProperty(ref _idAchatRecherche, value);
        }

        #endregion

        #region ===== ÉTATS DU FORMULAIRE =====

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

        private ModeAction _modeActuel = ModeAction.Aucun;
        public ModeAction ModeActuel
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
            ModeAction.Ajout => "Ajouter un achat",
            ModeAction.Modification => "Modifier l'achat",
            ModeAction.Recherche => "Rechercher un achat",
            ModeAction.Suppression => "Supprimer un achat",
            _ => "Gestion des achats"
        };

        #endregion

        #region ===== COMMANDES =====

        public ICommand AjouterCommand { get; }
        public ICommand ListerCommand { get; }
        public ICommand ModifierCommand { get; }
        public ICommand RechercherCommand { get; }
        public ICommand SupprimerCommand { get; }
        public ICommand ValiderCommand { get; }
        public ICommand AnnulerCommand { get; }

        #endregion

        #region ===== CONSTRUCTEURS =====

        public AchatViewModel() : this(new AchatsService(), new DialogService())
        {
        }

        public AchatViewModel(IAchatsService achatsService, IDialogService dialogService)
        {
            _achatsService = achatsService ?? throw new ArgumentNullException(nameof(achatsService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;

            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeAction.Aucun);

            ChargerDonnees();
        }

        public AchatViewModel(string connectionString)
            : this(new AchatsService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        private void ChargerDonnees()
        {
            try
            {
                ChargerAchats();
                ChargerJeux();
                ChargerVendeurs();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données :  {ex.Message}");
            }
        }

        private void ChargerAchats()
        {
            var listeAchats = _achatsService.ListerAchats();
            Achats = new ObservableCollection<C_Achats>(listeAchats);
        }

        private void ChargerJeux()
        {
            var jeux = new G_JeuxVideos(_connectionString).ListerJeux();
            JeuxDisponibles = new ObservableCollection<JeuDisplay>(
                jeux.Select(j => new JeuDisplay { Id = j.IDJEUX, Affichage = $"{j.IDJEUX} - {j.TITRE}" })
            );
        }

        private void ChargerVendeurs()
        {
            var vendeurs = new G_Vendeur(_connectionString).ListerVendeur();
            VendeursDisponibles = new ObservableCollection<VendeurDisplay>(
                vendeurs.Select(v => new VendeurDisplay { Id = v.IDVENDEUR, Affichage = $"{v.IDVENDEUR} - {v.NOM} {v.PRENOM}" })
            );
        }

        private void ChargerAchatDansFormulaire()
        {
            if (AchatSelectionne == null)
            {
                ViderFormulaire();
                return;
            }

            JeuSelectionne = JeuxDisponibles.FirstOrDefault(j => j.Id == AchatSelectionne.IDJEUX);
            VendeurSelectionne = VendeursDisponibles.FirstOrDefault(v => v.Id == AchatSelectionne.IDVENDEUR);
            DateAchat = AchatSelectionne.DATEACHAT;
            Prix = AchatSelectionne.PRIX.ToString("F2");
        }

        private void ViderFormulaire()
        {
            JeuSelectionne = null;
            VendeurSelectionne = null;
            DateAchat = DateTime.Today;
            Prix = string.Empty;
            IdAchatRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION DES COMMANDES =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeAction.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeAction.Aucun && AchatSelectionne != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeAction.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        private void ExecuterAjouter()
        {
            ViderFormulaire();
            AchatSelectionne = null;
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            ModeActuel = ModeAction.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerAchats();
                _dialogService.ShowMessage($"{Achats.Count} achat(s) chargé(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (AchatSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un achat à modifier.");
                return;
            }

            ChargerAchatDansFormulaire();
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            ModeActuel = ModeAction.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = true;
            ModeActuel = ModeAction.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (AchatSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un achat à supprimer.");
                return;
            }

            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            ModeActuel = ModeAction.Suppression;

            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer l'achat N°{AchatSelectionne.IDACHAT} ?"))
            {
                try
                {
                    _achatsService.SupprimerAchat(AchatSelectionne.IDACHAT);
                    Achats.Remove(AchatSelectionne);
                    AchatSelectionne = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Achat supprimé avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeAction.Aucun;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeAction.Ajout:
                    ValiderAjout();
                    break;
                case ModeAction.Modification:
                    ValiderModification();
                    break;
                case ModeAction.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeAction.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;

            if (AchatSelectionne != null)
                ChargerAchatDansFormulaire();
            else
                ViderFormulaire();
        }

        #endregion

        #region ===== VALIDATION DES ACTIONS =====

        private void TerminerAction()
        {
            ModeActuel = ModeAction.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
        }


        private void ValiderAjout()
        {
            if (!ValiderFormulaire()) return;

            try
            {
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));

                int nouvelId = _achatsService.AjouterAchat(
                    JeuSelectionne!.Id,
                    VendeurSelectionne!.Id,
                    prixValue,
                    DateAchat
                );

                var nouvelAchat = new C_Achats(nouvelId, JeuSelectionne.Id, VendeurSelectionne.Id, prixValue, DateAchat);
                Achats.Add(nouvelAchat);
                AchatSelectionne = nouvelAchat;

                _dialogService.ShowMessage("Achat ajouté avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (AchatSelectionne == null)
            {
                _dialogService.ShowError("Aucun achat sélectionné.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));

                _achatsService.ModifierAchat(
                    AchatSelectionne.IDACHAT,
                    JeuSelectionne!.Id,
                    VendeurSelectionne!.Id,
                    prixValue,
                    DateAchat
                );

                AchatSelectionne.IDJEUX = JeuSelectionne.Id;
                AchatSelectionne.IDVENDEUR = VendeurSelectionne.Id;
                AchatSelectionne.PRIX = prixValue;
                AchatSelectionne.DATEACHAT = DateAchat;

                _dialogService.ShowMessage("Achat modifié avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la modification : {ex.Message}");
            }
        }

        private void ValiderRecherche()
        {
            if (!int.TryParse(IdAchatRecherche, out int idRecherche))
            {
                _dialogService.ShowError("Veuillez entrer un ID valide.");
                return;
            }

            try
            {
                var achatTrouve = _achatsService.RechercherAchat(idRecherche);

                if (achatTrouve != null)
                {
                    AchatSelectionne = Achats.FirstOrDefault(a => a.IDACHAT == idRecherche);

                    if (AchatSelectionne == null)
                    {
                        ChargerAchats();
                        AchatSelectionne = Achats.FirstOrDefault(a => a.IDACHAT == idRecherche);
                    }

                    _dialogService.ShowMessage($"Achat N°{idRecherche} trouvé.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucun achat trouvé avec l'ID {idRecherche}.");
                }

                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la recherche : {ex.Message}");
            }
        }

        private bool ValiderFormulaire()
        {
            if (JeuSelectionne == null)
            {
                _dialogService.ShowError("Veuillez sélectionner un jeu.");
                return false;
            }

            if (VendeurSelectionne == null)
            {
                _dialogService.ShowError("Veuillez sélectionner un vendeur.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Prix))
            {
                _dialogService.ShowError("Veuillez saisir un prix.");
                return false;
            }

            if (!decimal.TryParse(Prix.Replace('.', ','), out decimal prixValue) || prixValue < 0)
            {
                _dialogService.ShowError("Le prix doit être un nombre positif.");
                return false;
            }

            return true;
        }

        #endregion

        #region ===== CLASSES UTILITAIRES =====

        public enum ModeAction
        {
            Aucun,
            Ajout,
            Modification,
            Recherche,
            Suppression
        }

        public class JeuDisplay
        {
            public int Id { get; set; }
            public string Affichage { get; set; } = string.Empty;

            public override string ToString() => Affichage;
        }

        public class VendeurDisplay
        {
            public int Id { get; set; }
            public string Affichage { get; set; } = string.Empty;

            public override string ToString() => Affichage;
        }

        #endregion
    }
}


    
