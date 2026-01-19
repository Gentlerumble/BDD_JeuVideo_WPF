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
    public class JeuxViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IJeuxService _jeuxService;
        private readonly IDialogService _dialogService;
        private readonly string _connectionString;

        #endregion

        #region ===== COLLECTIONS OBSERVABLES =====

        private ObservableCollection<C_jeuxvideos> _jeux = new();
        public ObservableCollection<C_jeuxvideos> Jeux
        {
            get => _jeux;
            set => SetProperty(ref _jeux, value);
        }

        private ObservableCollection<ConsoleComboItem> _consolesDisponibles = new();
        public ObservableCollection<ConsoleComboItem> ConsolesDisponibles
        {
            get => _consolesDisponibles;
            set => SetProperty(ref _consolesDisponibles, value);
        }

        private ObservableCollection<GenreComboItem> _genresDisponibles = new();
        public ObservableCollection<GenreComboItem> GenresDisponibles
        {
            get => _genresDisponibles;
            set => SetProperty(ref _genresDisponibles, value);
        }

        #endregion

        #region ===== ÉLÉMENT SÉLECTIONNÉ =====

        private C_jeuxvideos? _jeuSelectionne;
        public C_jeuxvideos? JeuSelectionne
        {
            get => _jeuSelectionne;
            set
            {
                if (SetProperty(ref _jeuSelectionne, value))
                {
                    ChargerJeuDansFormulaire();
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region ===== PROPRIÉTÉS DU FORMULAIRE =====

        private string _titre = string.Empty;
        public string Titre
        {
            get => _titre;
            set => SetProperty(ref _titre, value);
        }

        private ConsoleComboItem? _consoleSelectionnee;
        public ConsoleComboItem? ConsoleSelectionnee
        {
            get => _consoleSelectionnee;
            set => SetProperty(ref _consoleSelectionnee, value);
        }

        private GenreComboItem? _genreSelectionne;
        public GenreComboItem? GenreSelectionne
        {
            get => _genreSelectionne;
            set => SetProperty(ref _genreSelectionne, value);
        }

        private DateTime _dateSortie = DateTime.Today;
        public DateTime DateSortie
        {
            get => _dateSortie;
            set => SetProperty(ref _dateSortie, value);
        }

        private string _prix = string.Empty;
        public string Prix
        {
            get => _prix;
            set => SetProperty(ref _prix, value);
        }

        private string _note = string.Empty;
        public string Note
        {
            get => _note;
            set => SetProperty(ref _note, value);
        }

        private string _pays = string.Empty;
        public string Pays
        {
            get => _pays;
            set => SetProperty(ref _pays, value);
        }

        private string _titreRecherche = string.Empty;
        public string TitreRecherche
        {
            get => _titreRecherche;
            set => SetProperty(ref _titreRecherche, value);
        }

        #endregion

        #region ===== ÉTATS DU FORMULAIRE =====

        private bool _isFormEnabled;
        public bool IsFormEnabled
        {
            get => _isFormEnabled;
            set => SetProperty(ref _isFormEnabled, value);
        }

        private bool _isTitreRechercheEnabled;
        public bool IsTitreRechercheEnabled
        {
            get => _isTitreRechercheEnabled;
            set => SetProperty(ref _isTitreRechercheEnabled, value);
        }

        private ModeActionJeux _modeActuel = ModeActionJeux.Aucun;
        public ModeActionJeux ModeActuel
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
            ModeActionJeux.Ajout => "Ajouter un jeu",
            ModeActionJeux.Modification => "Modifier le jeu",
            ModeActionJeux.Recherche => "Rechercher un jeu",
            ModeActionJeux.Suppression => "Supprimer un jeu",
            _ => "Gestion des jeux vidéo"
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

        public JeuxViewModel() : this(new JeuxService(), new DialogService())
        {
        }

        public JeuxViewModel(IJeuxService jeuxService, IDialogService dialogService)
        {
            _jeuxService = jeuxService ?? throw new ArgumentNullException(nameof(jeuxService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;

            // Initialisation des commandes
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionJeux.Aucun);

            // Chargement initial des données
            ChargerDonnees();
        }

        public JeuxViewModel(string connectionString)
            : this(new JeuxService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        private void ChargerDonnees()
        {
            try
            {
                ChargerJeux();
                ChargerConsoles();
                ChargerGenres();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données :  {ex.Message}");
            }
        }

        private void ChargerJeux()
        {
            var listeJeux = _jeuxService.ListerJeux();
            Jeux = new ObservableCollection<C_jeuxvideos>(listeJeux);
        }

        private void ChargerConsoles()
        {
            var consoles = new G_Console(_connectionString).ListerConsole();
            ConsolesDisponibles = new ObservableCollection<ConsoleComboItem>(
                consoles.Select(c => new ConsoleComboItem
                {
                    Id = c.IDCONSOLE,
                    Nom = c.NOM ?? string.Empty,
                    Affichage = $"{c.IDCONSOLE} - {c.NOM}"
                })
            );
        }

        private void ChargerGenres()
        {
            var genres = new G_Genre(_connectionString).ListerGenre();
            GenresDisponibles = new ObservableCollection<GenreComboItem>(
                genres.Select(g => new GenreComboItem
                {
                    Id = g.IDGENRE,
                    Nom = g.NOM ?? string.Empty,
                    Affichage = $"{g.IDGENRE} - {g.NOM}"
                })
            );
        }

        private void ChargerJeuDansFormulaire()
        {
            if (JeuSelectionne == null)
            {
                ViderFormulaire();
                return;
            }

            Titre = JeuSelectionne.TITRE ?? string.Empty;
            ConsoleSelectionnee = ConsolesDisponibles.FirstOrDefault(c => c.Id == JeuSelectionne.CONSOLEID);
            GenreSelectionne = GenresDisponibles.FirstOrDefault(g => g.Id == JeuSelectionne.GENREID);
            DateSortie = JeuSelectionne.DATESORTIE;
            Prix = JeuSelectionne.PRIX.ToString("F2");
            Note = JeuSelectionne.NOTE.ToString();
            Pays = JeuSelectionne.PAYS ?? string.Empty;
        }

        private void ViderFormulaire()
        {
            Titre = string.Empty;
            ConsoleSelectionnee = null;
            GenreSelectionne = null;
            DateSortie = DateTime.Today;
            Prix = string.Empty;
            Note = string.Empty;
            Pays = string.Empty;
            TitreRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION DES COMMANDES =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeActionJeux.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeActionJeux.Aucun && JeuSelectionne != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeActionJeux.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        private void ExecuterAjouter()
        {
            ViderFormulaire();
            JeuSelectionne = null;
            IsFormEnabled = true;
            IsTitreRechercheEnabled = false;
            ModeActuel = ModeActionJeux.Ajout;
        }

        private void ExecuterLister()
        {
            try
            {
                ChargerJeux();
                _dialogService.ShowMessage($"{Jeux.Count} jeu(x) chargé(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        private void ExecuterModifier()
        {
            if (JeuSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un jeu à modifier.");
                return;
            }

            ChargerJeuDansFormulaire();
            IsFormEnabled = true;
            IsTitreRechercheEnabled = false;
            ModeActuel = ModeActionJeux.Modification;
        }

        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsTitreRechercheEnabled = true;
            ModeActuel = ModeActionJeux.Recherche;
        }

        private void ExecuterSupprimer()
        {
            if (JeuSelectionne == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner un jeu à supprimer.");
                return;
            }

            // Vérifier si le jeu est utilisé dans des achats
            if (_jeuxService.JeuEstDansAchats(JeuSelectionne.IDJEUX))
            {
                _dialogService.ShowError("Ce jeu est présent dans un achat et ne peut pas être supprimé.");
                return;
            }

            IsFormEnabled = false;
            IsTitreRechercheEnabled = false;
            ModeActuel = ModeActionJeux.Suppression;

            string titreJeu = JeuSelectionne.TITRE ?? "ce jeu";
            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer le jeu \"{titreJeu}\" ?"))
            {
                try
                {
                    _jeuxService.SupprimerJeu(JeuSelectionne.IDJEUX);
                    Jeux.Remove(JeuSelectionne);
                    JeuSelectionne = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Jeu supprimé avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeActionJeux.Aucun;
        }

        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionJeux.Ajout:
                    ValiderAjout();
                    break;
                case ModeActionJeux.Modification:
                    ValiderModification();
                    break;
                case ModeActionJeux.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionJeux.Aucun;
            IsFormEnabled = false;
            IsTitreRechercheEnabled = false;

            if (JeuSelectionne != null)
                ChargerJeuDansFormulaire();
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
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));
                int noteValue = int.Parse(Note);

                int nouvelId = _jeuxService.AjouterJeu(
                    Titre,
                    ConsoleSelectionnee!.Id,
                    GenreSelectionne!.Id,
                    DateSortie,
                    prixValue,
                    noteValue,
                    Pays
                );

                var nouveauJeu = new C_jeuxvideos(
                    nouvelId,
                    Titre,
                    ConsoleSelectionnee.Id,
                    GenreSelectionne.Id,
                    DateSortie,
                    prixValue,
                    noteValue,
                    Pays
                );

                Jeux.Add(nouveauJeu);
                JeuSelectionne = nouveauJeu;

                _dialogService.ShowMessage("Jeu ajouté avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void ValiderModification()
        {
            if (JeuSelectionne == null)
            {
                _dialogService.ShowError("Aucun jeu sélectionné.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                decimal prixValue = decimal.Parse(Prix.Replace('.', ','));
                int noteValue = int.Parse(Note);

                _jeuxService.ModifierJeu(
                    JeuSelectionne.IDJEUX,
                    Titre,
                    ConsoleSelectionnee!.Id,
                    GenreSelectionne!.Id,
                    DateSortie,
                    prixValue,
                    noteValue,
                    Pays
                );

                // Mettre à jour l'objet local
                JeuSelectionne.TITRE = Titre;
                JeuSelectionne.CONSOLEID = ConsoleSelectionnee.Id;
                JeuSelectionne.GENREID = GenreSelectionne.Id;
                JeuSelectionne.DATESORTIE = DateSortie;
                JeuSelectionne.PRIX = prixValue;
                JeuSelectionne.NOTE = noteValue;
                JeuSelectionne.PAYS = Pays;

                _dialogService.ShowMessage("Jeu modifié avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la modification : {ex.Message}");
            }
        }

        private void ValiderRecherche()
        {
            if (string.IsNullOrWhiteSpace(TitreRecherche))
            {
                _dialogService.ShowError("Veuillez entrer un titre à rechercher.");
                return;
            }

            try
            {
                var jeuTrouve = Jeux.FirstOrDefault(j =>
                    j.TITRE != null && j.TITRE.Contains(TitreRecherche, StringComparison.OrdinalIgnoreCase));

                if (jeuTrouve != null)
                {
                    JeuSelectionne = jeuTrouve;
                    _dialogService.ShowMessage($"Jeu \"{jeuTrouve.TITRE}\" trouvé.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucun jeu trouvé avec le titre \"{TitreRecherche}\".");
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
            if (string.IsNullOrWhiteSpace(Titre))
            {
                _dialogService.ShowError("Le titre du jeu est obligatoire.");
                return false;
            }

            if (ConsoleSelectionnee == null)
            {
                _dialogService.ShowError("Veuillez sélectionner une console.");
                return false;
            }

            if (GenreSelectionne == null)
            {
                _dialogService.ShowError("Veuillez sélectionner un genre.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Prix))
            {
                _dialogService.ShowError("Le prix est obligatoire.");
                return false;
            }

            if (!decimal.TryParse(Prix.Replace('.', ','), out decimal prixValue) || prixValue < 0)
            {
                _dialogService.ShowError("Le prix doit être un nombre positif.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Note))
            {
                _dialogService.ShowError("La note est obligatoire.");
                return false;
            }

            if (!int.TryParse(Note, out int noteValue) || noteValue < 0 || noteValue > 10)
            {
                _dialogService.ShowError("La note doit être un entier entre 0 et 10.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Pays))
            {
                _dialogService.ShowError("Le pays est obligatoire.");
                return false;
            }

            return true;
        }

        private void TerminerAction()
        {
            ModeActuel = ModeActionJeux.Aucun;
            IsFormEnabled = false;
            IsTitreRechercheEnabled = false;
        }

        #endregion
    }

    #region ===== CLASSES UTILITAIRES =====

    public enum ModeActionJeux
    {
        Aucun,
        Ajout,
        Modification,
        Recherche,
        Suppression
    }

    public class ConsoleComboItem
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Affichage { get; set; } = string.Empty;

        public override string ToString() => Affichage;
    }

    public class GenreComboItem
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Affichage { get; set; } = string.Empty;

        public override string ToString() => Affichage;
    }

    #endregion
}