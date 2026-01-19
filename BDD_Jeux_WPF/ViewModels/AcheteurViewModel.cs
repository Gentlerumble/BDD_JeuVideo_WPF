using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Helpers;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Windows.Input;

namespace BDD_Jeux_WPF.ViewModels
{
    public class AcheteurViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IAcheteurService _acheteurService;
        private readonly IDialogService _dialogService;
        private readonly string _connectionString;

        #endregion

        #region ===== COLLECTIONS OBSERVABLES =====

        private ObservableCollection<C_Acheteur> _acheteurs = new();
        public ObservableCollection<C_Acheteur> Acheteurs
        {
            get => _acheteurs;
            set => SetProperty(ref _acheteurs, value);
        }

        private ObservableCollection<GenreDisplay> _genresDisponibles = new();
        public ObservableCollection<GenreDisplay> GenresDisponibles
        {
            get => _genresDisponibles;
            set => SetProperty(ref _genresDisponibles, value);
        }

        #endregion

        #region ===== ÉLÉMENT SÉLECTIONNÉ =====

        private C_Acheteur? _acheteurSelectionne;
        public C_Acheteur? AcheteurSelectionne
        {
            get => _acheteurSelectionne;
            set
            {
                if (SetProperty(ref _acheteurSelectionne, value))
                {
                    ChargerAcheteurDansFormulaire();
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region ===== PROPRIÉTÉS DU FORMULAIRE =====

        private string _nom = string.Empty;
        public string Nom
        {
            get => _nom;
            set => SetProperty(ref _nom, value);
        }

        private string _prenom = string.Empty;
        public string Prenom
        {
            get => _prenom;
            set => SetProperty(ref _prenom, value);
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _telephone = string.Empty;
        public string Telephone
        {
            get => _telephone;
            set => SetProperty(ref _telephone, value);
        }

        private string _adresse = string.Empty;
        public string Adresse
        {
            get => _adresse;
            set => SetProperty(ref _adresse, value);
        }

        private string _ville = string.Empty;
        public string Ville
        {
            get => _ville;
            set => SetProperty(ref _ville, value);
        }

        private string _pays = string.Empty;
        public string Pays
        {
            get => _pays;
            set => SetProperty(ref _pays, value);
        }

        private GenreDisplay? _genreSelectionne;
        public GenreDisplay? GenreSelectionne
        {
            get => _genreSelectionne;
            set => SetProperty(ref _genreSelectionne, value);
        }

        private string _idAcheteurRecherche = string.Empty;
        public string IdAcheteurRecherche
        {
            get => _idAcheteurRecherche;
            set => SetProperty(ref _idAcheteurRecherche, value);
        }

        private string _nomRecherche = string.Empty;
        public string NomRecherche
        {
            get => _nomRecherche;
            set => SetProperty(ref _nomRecherche, value);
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

        private bool _isNomRechercheEnabled;
        public bool IsNomRechercheEnabled
        {
            get => _isNomRechercheEnabled;
            set => SetProperty(ref _isNomRechercheEnabled, value);
        }

        private ModeActionAcheteur _modeActuel = ModeActionAcheteur.Aucun;
        public ModeActionAcheteur ModeActuel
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
            ModeActionAcheteur.Ajout => "Ajouter un acheteur",
            ModeActionAcheteur.Modification => "Modifier l'acheteur",
            ModeActionAcheteur.Recherche => "Rechercher un acheteur",
            ModeActionAcheteur.Suppression => "Supprimer un acheteur",
            _ => "Gestion des acheteurs"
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

        public AcheteurViewModel() : this(new AcheteurService(), new DialogService())
        {
        }

        public AcheteurViewModel(IAcheteurService acheteurService, IDialogService dialogService)
        {
            _acheteurService = acheteurService ?? throw new ArgumentNullException(nameof(acheteurService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;

            // Initialisation des commandes
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionAcheteur.Aucun);

            // Chargement initial des données
            ChargerDonnees();
        }

        public AcheteurViewModel(string connectionString)
            : this(new AcheteurService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        private void ChargerDonnees()
        {
            try
            {
                ChargerAcheteurs();
                ChargerGenres();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données :  {ex.Message}");
            }
        }

        private void ChargerAcheteurs()
        {
            var listeAcheteurs = _acheteurService.ListerAcheteurs();
            Acheteurs = new ObservableCollection<C_Acheteur>(listeAcheteurs);
        }

        private void ChargerGenres()
        {
            var genres = new G_Genre(_connectionString).ListerGenre();
            GenresDisponibles = new ObservableCollection<GenreDisplay>(
                genres.Select(g => new GenreDisplay { Id = g.IDGENRE, Nom = g.NOM })
            );
        }

        private void ChargerAcheteurDansFormulaire()
        {
            if (AcheteurSelectionne == null)
            {
                ViderFormulaire();
                return;
            }

            Nom = AcheteurSelectionne.NOM ?? string.Empty;
            Prenom = AcheteurSelectionne.PRENOM ?? string.Empty;
            Email = AcheteurSelectionne.EMAIL ?? string.Empty;
            Telephone = AcheteurSelectionne.TELEPHONE ?? string.Empty;
            Adresse = AcheteurSelectionne.ADRESSE ?? string.Empty;
            Ville = AcheteurSelectionne.VILLE ?? string.Empty;
            Pays = AcheteurSelectionne.PAYS ?? string.Empty;
            GenreSelectionne = GenresDisponibles.FirstOrDefault(g => g.Nom == AcheteurSelectionne.GENRE);
        }

        private void ViderFormulaire()
        {
            Nom = string.Empty;
            Prenom = string.Empty;
            Email = string.Empty;
            Telephone = string.Empty;
            Adresse = string.Empty;
            Ville = string.Empty;
            Pays = string.Empty;
            GenreSelectionne = null;
            IdAcheteurRecherche = string.Empty;
            NomRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeActionAcheteur.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeActionAcheteur.Aucun && AcheteurSelectionne != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeActionAcheteur.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        private void ExecuterAjouter()
        {
            ViderFormulaire();
            AcheteurSelectionne = null;
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionAcheteur.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerAcheteurs();
                _dialogService.ShowMessage($"{Acheteurs.Count} acheteur(s) chargé(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (AcheteurSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un acheteur à modifier.");
                return;
            }

            ChargerAcheteurDansFormulaire();
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionAcheteur.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = true;
            ModeActuel = ModeActionAcheteur.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (AcheteurSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un acheteur à supprimer.");
                return;
            }

            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionAcheteur.Suppression;

            string nomComplet = $"{AcheteurSelectionne.NOM} {AcheteurSelectionne.PRENOM}";
            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer l'acheteur \"{nomComplet}\" ?"))
            {
                try
                {
                    _acheteurService.SupprimerAcheteur(AcheteurSelectionne.IDACHETEUR);
                    Acheteurs.Remove(AcheteurSelectionne);
                    AcheteurSelectionne = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Acheteur supprimé avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeActionAcheteur.Aucun;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionAcheteur.Ajout:
                    ValiderAjout();
                    break;
                case ModeActionAcheteur.Modification:
                    ValiderModification();
                    break;
                case ModeActionAcheteur.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionAcheteur.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;

            if (AcheteurSelectionne != null)
                ChargerAcheteurDansFormulaire();
            else
                ViderFormulaire();
        }

        #endregion


        #region ===== VALIDATION DES ACTIONS =====

        private void ValiderAjout()
        {
            if (!ValiderFormulaire()) return;

            try
            {
                string genreNom = GenreSelectionne?.Nom ?? string.Empty;

                int nouvelId = _acheteurService.AjouterAcheteur(
                    Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);

                var nouvelAcheteur = new C_Acheteur(nouvelId, Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);
                Acheteurs.Add(nouvelAcheteur);
                AcheteurSelectionne = nouvelAcheteur;

                _dialogService.ShowMessage("Acheteur ajouté avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (AcheteurSelectionne == null)
            {
                _dialogService.ShowError("Aucun acheteur sélectionné.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                string genreNom = GenreSelectionne?.Nom ?? string.Empty;

                _acheteurService.ModifierAcheteur(
                    AcheteurSelectionne.IDACHETEUR,
                    Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);

                // Mettre à jour l'objet local
                AcheteurSelectionne.NOM = Nom;
                AcheteurSelectionne.PRENOM = Prenom;
                AcheteurSelectionne.EMAIL = Email;
                AcheteurSelectionne.TELEPHONE = Telephone;
                AcheteurSelectionne.ADRESSE = Adresse;
                AcheteurSelectionne.VILLE = Ville;
                AcheteurSelectionne.PAYS = Pays;
                AcheteurSelectionne.GENRE = genreNom;

                _dialogService.ShowMessage("Acheteur modifié avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la modification : {ex.Message}");
            }
        }

        private void ValiderRecherche()
        {
            if (string.IsNullOrWhiteSpace(NomRecherche))
            {
                _dialogService.ShowError("Veuillez entrer un nom à rechercher.");
                return;
            }

            try
            {
                var acheteurTrouve = Acheteurs.FirstOrDefault(a =>
                    a.NOM != null && a.NOM.Contains(NomRecherche, StringComparison.OrdinalIgnoreCase));

                if (acheteurTrouve != null)
                {
                    AcheteurSelectionne = acheteurTrouve;
                    _dialogService.ShowMessage($"Acheteur \"{acheteurTrouve.NOM} {acheteurTrouve.PRENOM}\" trouvé.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucun acheteur trouvé avec le nom \"{NomRecherche}\".");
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
            if (string.IsNullOrWhiteSpace(Nom))
            {
                _dialogService.ShowError("Le nom est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Prenom))
            {
                _dialogService.ShowError("Le prénom est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                _dialogService.ShowError("L'email est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Telephone))
            {
                _dialogService.ShowError("Le téléphone est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Adresse))
            {
                _dialogService.ShowError("L'adresse est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Ville))
            {
                _dialogService.ShowError("La ville est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Pays))
            {
                _dialogService.ShowError("Le pays est obligatoire.");
                return false;
            }

            if (GenreSelectionne == null)
            {
                _dialogService.ShowError("Veuillez sélectionner un genre.");
                return false;
            }

            return true;
        }

        private void TerminerAction()
        {
            ModeActuel = ModeActionAcheteur.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
        }

        #endregion

        #region ===== CLASSES UTILITAIRES =====

        public enum ModeActionAcheteur
        {
            Aucun,
            Ajout,
            Modification,
            Recherche,
            Suppression
        }

        public class GenreDisplay
        {
            public int Id { get; set; }
            public string Nom { get; set; } = string.Empty;

            public override string ToString() => Nom;
        }

        #endregion
    }
}
