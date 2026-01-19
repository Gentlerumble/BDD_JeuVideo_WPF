using BDD_Jeux_WPF.Helpers;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BDD_Jeux_WPF.ViewModels
{
    public class GenreViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IGenreService _genreService;
        private readonly IDialogService _dialogService;

        #endregion

        #region ===== COLLECTIONS OBSERVABLES =====

        private ObservableCollection<C_genre> _genres = new();
        public ObservableCollection<C_genre> Genres
        {
            get => _genres;
            set => SetProperty(ref _genres, value);
        }

        #endregion

        #region ===== ÉLÉMENT SÉLECTIONNÉ =====

        private C_genre? _genreSelectionne;
        public C_genre? GenreSelectionne
        {
            get => _genreSelectionne;
            set
            {
                if (SetProperty(ref _genreSelectionne, value))
                {
                    ChargerGenreDansFormulaire();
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

        private string _idGenreRecherche = string.Empty;
        public string IdGenreRecherche
        {
            get => _idGenreRecherche;
            set => SetProperty(ref _idGenreRecherche, value);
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

        private ModeActionGenre _modeActuel = ModeActionGenre.Aucun;
        public ModeActionGenre ModeActuel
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
            ModeActionGenre.Ajout => "Ajouter un genre",
            ModeActionGenre.Modification => "Modifier le genre",
            ModeActionGenre.Recherche => "Rechercher un genre",
            ModeActionGenre.Suppression => "Supprimer un genre",
            _ => "Gestion des genres"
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

        public GenreViewModel() : this(new GenreService(), new DialogService())
        {
        }

        public GenreViewModel(IGenreService genreService, IDialogService dialogService)
        {
            _genreService = genreService ?? throw new ArgumentNullException(nameof(genreService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            // Initialisation des commandes
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionGenre.Aucun);

            // Chargement initial des données
            ChargerDonnees();
        }

        public GenreViewModel(string connectionString)
            : this(new GenreService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        private void ChargerDonnees()
        {
            try
            {
                ChargerGenres();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données : {ex.Message}");
            }
        }

        private void ChargerGenres()
        {
            var listeGenres = _genreService.ListerGenres();
            Genres = new ObservableCollection<C_genre>(listeGenres);
        }

        private void ChargerGenreDansFormulaire()
        {
            if (GenreSelectionne == null)
            {
                ViderFormulaire();
                return;
            }

            Nom = GenreSelectionne.NOM ?? string.Empty;
        }

        private void ViderFormulaire()
        {
            Nom = string.Empty;
            IdGenreRecherche = string.Empty;
            NomRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION DES COMMANDES =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeActionGenre.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeActionGenre.Aucun && GenreSelectionne != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeActionGenre.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        private void ExecuterAjouter()
        {
            ViderFormulaire();
            GenreSelectionne = null;
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionGenre.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerGenres();
                _dialogService.ShowMessage($"{Genres.Count} genre(s) chargé(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (GenreSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un genre à modifier.");
                return;
            }

            ChargerGenreDansFormulaire();
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionGenre.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = true;
            ModeActuel = ModeActionGenre.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (GenreSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un genre à supprimer.");
                return;
            }

            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionGenre.Suppression;

            string nomGenre = GenreSelectionne.NOM ?? "ce genre";
            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer le genre \"{nomGenre}\" ?"))
            {
                try
                {
                    _genreService.SupprimerGenre(GenreSelectionne.IDGENRE);
                    Genres.Remove(GenreSelectionne);
                    GenreSelectionne = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Genre supprimé avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeActionGenre.Aucun;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionGenre.Ajout:
                    ValiderAjout();
                    break;
                case ModeActionGenre.Modification:
                    ValiderModification();
                    break;
                case ModeActionGenre.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionGenre.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;

            if (GenreSelectionne != null)
                ChargerGenreDansFormulaire();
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
                int nouvelId = _genreService.AjouterGenre(Nom);

                var nouveauGenre = new C_genre(nouvelId, Nom);
                Genres.Add(nouveauGenre);
                GenreSelectionne = nouveauGenre;

                _dialogService.ShowMessage("Genre ajouté avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (GenreSelectionne == null)
            {
                _dialogService.ShowError("Aucun genre sélectionné.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                _genreService.ModifierGenre(GenreSelectionne.IDGENRE, Nom);

                // Mettre à jour l'objet local
                GenreSelectionne.NOM = Nom;

                _dialogService.ShowMessage("Genre modifié avec succès.");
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
                var genreTrouve = Genres.FirstOrDefault(g =>
                    g.NOM != null && g.NOM.Contains(NomRecherche, StringComparison.OrdinalIgnoreCase));

                if (genreTrouve != null)
                {
                    GenreSelectionne = genreTrouve;
                    _dialogService.ShowMessage($"Genre \"{genreTrouve.NOM}\" trouvé.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucun genre trouvé avec le nom \"{NomRecherche}\".");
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
                _dialogService.ShowError("Le nom du genre est obligatoire.");
                return false;
            }

            return true;
        }

        private void TerminerAction()
        {
            ModeActuel = ModeActionGenre.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
        }

        #endregion
    }

    #region ===== ÉNUMÉRATION =====

    public enum ModeActionGenre
    {
        Aucun,
        Ajout,
        Modification,
        Recherche,
        Suppression
    }

    #endregion
}