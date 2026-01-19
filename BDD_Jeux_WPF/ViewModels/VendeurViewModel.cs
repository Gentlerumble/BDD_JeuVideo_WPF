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
    public class VendeurViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IVendeurService _vendeurService;
        private readonly IDialogService _dialogService;
        private readonly string _connectionString;

        #endregion

        #region ===== COLLECTIONS OBSERVABLES =====

        private ObservableCollection<C_Vendeur> _vendeurs = new();
        public ObservableCollection<C_Vendeur> Vendeurs
        {
            get => _vendeurs;
            set => SetProperty(ref _vendeurs, value);
        }

        private ObservableCollection<GenreVendeurDisplay> _genresDisponibles = new();
        public ObservableCollection<GenreVendeurDisplay> GenresDisponibles
        {
            get => _genresDisponibles;
            set => SetProperty(ref _genresDisponibles, value);
        }

        #endregion

        #region ===== ÉLÉMENT SÉLECTIONNÉ =====

        private C_Vendeur? _vendeurSelectionne;
        public C_Vendeur? VendeurSelectionne
        {
            get => _vendeurSelectionne;
            set
            {
                if (SetProperty(ref _vendeurSelectionne, value))
                {
                    ChargerVendeurDansFormulaire();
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

        private GenreVendeurDisplay? _genreSelectionne;
        public GenreVendeurDisplay? GenreSelectionne
        {
            get => _genreSelectionne;
            set => SetProperty(ref _genreSelectionne, value);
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

        private bool _isNomRechercheEnabled;
        public bool IsNomRechercheEnabled
        {
            get => _isNomRechercheEnabled;
            set => SetProperty(ref _isNomRechercheEnabled, value);
        }

        private ModeActionVendeur _modeActuel = ModeActionVendeur.Aucun;
        public ModeActionVendeur ModeActuel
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
            ModeActionVendeur.Ajout => "Ajouter un vendeur",
            ModeActionVendeur.Modification => "Modifier le vendeur",
            ModeActionVendeur.Recherche => "Rechercher un vendeur",
            ModeActionVendeur.Suppression => "Supprimer un vendeur",
            _ => "Gestion des vendeurs"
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

        public VendeurViewModel() : this(new VendeurService(), new DialogService())
        {
        }

        public VendeurViewModel(IVendeurService vendeurService, IDialogService dialogService)
        {
            _vendeurService = vendeurService ?? throw new ArgumentNullException(nameof(vendeurService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            // Vérification null pour la chaîne de connexion
            var cs = ConfigurationManager.ConnectionStrings["maConnexion"];
            _connectionString = cs?.ConnectionString ?? string.Empty;

            // Initialisation des commandes
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionVendeur.Aucun);

            // Chargement initial des données (seulement si connexion disponible)
            if (!string.IsNullOrEmpty(_connectionString))
            {
                ChargerDonnees();
            }
        }

        public VendeurViewModel(string connectionString)
            : this(new VendeurService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        private void ChargerDonnees()
        {
            try
            {
                ChargerVendeurs();
                ChargerGenres();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données :  {ex.Message}");
            }
        }

        private void ChargerVendeurs()
        {
            var listeVendeurs = _vendeurService.ListerVendeurs();
            Vendeurs = new ObservableCollection<C_Vendeur>(listeVendeurs);
        }

        private void ChargerGenres()
        {
            var genres = new G_Genre(_connectionString).ListerGenre();
            GenresDisponibles = new ObservableCollection<GenreVendeurDisplay>(
                genres.Select(g => new GenreVendeurDisplay { Id = g.IDGENRE, Nom = g.NOM ?? string.Empty })
            );
        }

        private void ChargerVendeurDansFormulaire()
        {
            if (VendeurSelectionne == null)
            {
                ViderFormulaire();
                return;
            }

            Nom = VendeurSelectionne.NOM ?? string.Empty;
            Prenom = VendeurSelectionne.PRENOM ?? string.Empty;
            Email = VendeurSelectionne.EMAIL ?? string.Empty;
            Telephone = VendeurSelectionne.TELEPHONE ?? string.Empty;
            Adresse = VendeurSelectionne.ADRESSE ?? string.Empty;
            Ville = VendeurSelectionne.VILLE ?? string.Empty;
            Pays = VendeurSelectionne.PAYS ?? string.Empty;
            GenreSelectionne = GenresDisponibles.FirstOrDefault(g => g.Nom == VendeurSelectionne.GENRE);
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
            NomRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION DES COMMANDES =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeActionVendeur.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeActionVendeur.Aucun && VendeurSelectionne != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeActionVendeur.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        private void ExecuterAjouter()
        {
            ViderFormulaire();
            VendeurSelectionne = null;
            IsFormEnabled = true;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionVendeur.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerVendeurs();
                _dialogService.ShowMessage($"{Vendeurs.Count} vendeur(s) chargé(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (VendeurSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un vendeur à modifier.");
                return;
            }

            ChargerVendeurDansFormulaire();
            IsFormEnabled = true;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionVendeur.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsNomRechercheEnabled = true;
            ModeActuel = ModeActionVendeur.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (VendeurSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un vendeur à supprimer.");
                return;
            }

            IsFormEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionVendeur.Suppression;

            string nomComplet = $"{VendeurSelectionne.NOM} {VendeurSelectionne.PRENOM}";
            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer le vendeur \"{nomComplet}\" ?"))
            {
                try
                {
                    _vendeurService.SupprimerVendeur(VendeurSelectionne.IDVENDEUR);
                    Vendeurs.Remove(VendeurSelectionne);
                    VendeurSelectionne = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Vendeur supprimé avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeActionVendeur.Aucun;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionVendeur.Ajout:
                    ValiderAjout();
                    break;
                case ModeActionVendeur.Modification:
                    ValiderModification();
                    break;
                case ModeActionVendeur.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionVendeur.Aucun;
            IsFormEnabled = false;
            IsNomRechercheEnabled = false;

            if (VendeurSelectionne != null)
                ChargerVendeurDansFormulaire();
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

                int nouvelId = _vendeurService.AjouterVendeur(
                    Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);

                var nouveauVendeur = new C_Vendeur(nouvelId, Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);
                Vendeurs.Add(nouveauVendeur);
                VendeurSelectionne = nouveauVendeur;

                _dialogService.ShowMessage("Vendeur ajouté avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (VendeurSelectionne == null)
            {
                _dialogService.ShowError("Aucun vendeur sélectionné.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                string genreNom = GenreSelectionne?.Nom ?? string.Empty;

                _vendeurService.ModifierVendeur(
                    VendeurSelectionne.IDVENDEUR,
                    Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, genreNom);

                // Mettre à jour l'objet local
                VendeurSelectionne.NOM = Nom;
                VendeurSelectionne.PRENOM = Prenom;
                VendeurSelectionne.EMAIL = Email;
                VendeurSelectionne.TELEPHONE = Telephone;
                VendeurSelectionne.ADRESSE = Adresse;
                VendeurSelectionne.VILLE = Ville;
                VendeurSelectionne.PAYS = Pays;
                VendeurSelectionne.GENRE = genreNom;

                _dialogService.ShowMessage("Vendeur modifié avec succès.");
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
                var vendeurTrouve = Vendeurs.FirstOrDefault(v =>
                    v.NOM != null && v.NOM.Contains(NomRecherche, StringComparison.OrdinalIgnoreCase));

                if (vendeurTrouve != null)
                {
                    VendeurSelectionne = vendeurTrouve;
                    _dialogService.ShowMessage($"Vendeur \"{vendeurTrouve.NOM} {vendeurTrouve.PRENOM}\" trouvé.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucun vendeur trouvé avec le nom \"{NomRecherche}\".");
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
            ModeActuel = ModeActionVendeur.Aucun;
            IsFormEnabled = false;
            IsNomRechercheEnabled = false;
        }

        #endregion
    }

    #region ===== CLASSES UTILITAIRES =====

    public enum ModeActionVendeur
    {
        Aucun,
        Ajout,
        Modification,
        Recherche,
        Suppression
    }

    public class GenreVendeurDisplay
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;

        public override string ToString() => Nom;
    }

    #endregion
}