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
    public class ConsoleViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IConsoleService _consoleService;
        private readonly IDialogService _dialogService;

        #endregion

        #region ===== COLLECTIONS OBSERVABLES =====

        private ObservableCollection<C_console> _consoles = new();

        // Liste des consoles affichées dans le DataGrid.
        public ObservableCollection<C_console> Consoles
        {
            get => _consoles;
            set => SetProperty(ref _consoles, value);
        }

        #endregion

        #region ===== ÉLÉMENT SÉLECTIONNÉ =====

        private C_console? _consoleSelectionnee;

        // La console actuellement sélectionnée dans le DataGrid.
        public C_console? ConsoleSelectionnee
        {
            get => _consoleSelectionnee;
            set
            {
                if (SetProperty(ref _consoleSelectionnee, value))
                {
                    ChargerConsoleDansFormulaire();
                    RelayCommand.RaiseCanExecuteChanged();
                }
            }
        }

        #endregion


        #region ===== PROPRIÉTÉS DU FORMULAIRE =====

        private string _nom = string.Empty;

        // Le nom de la console. 
        public string Nom
        {
            get => _nom;
            set => SetProperty(ref _nom, value);
        }

        private string _constructeur = string.Empty;

        // Le constructeur de la console.
        public string Constructeur
        {
            get => _constructeur;
            set => SetProperty(ref _constructeur, value);
        }

        private DateTime _dateSortie = DateTime.Today;

        // La date de sortie de la console.
        public DateTime DateSortie
        {
            get => _dateSortie;
            set => SetProperty(ref _dateSortie, value);
        }

        private string _idConsoleRecherche = string.Empty;

        // L'ID saisi pour la recherche/suppression.
        public string IdConsoleRecherche
        {
            get => _idConsoleRecherche;
            set => SetProperty(ref _idConsoleRecherche, value);
        }

        private string _nomRecherche = string.Empty;

        // Le nom saisi pour la recherche. 
        public string NomRecherche
        {
            get => _nomRecherche;
            set => SetProperty(ref _nomRecherche, value);
        }

        #endregion

        #region ===== ÉTATS DU FORMULAIRE =====

        private bool _isFormEnabled;

        // Indique si le formulaire de saisie est activé.
        public bool IsFormEnabled
        {
            get => _isFormEnabled;
            set => SetProperty(ref _isFormEnabled, value);
        }

        private bool _isIdRechercheEnabled;

        // Indique si le champ ID de recherche est activé.
        public bool IsIdRechercheEnabled
        {
            get => _isIdRechercheEnabled;
            set => SetProperty(ref _isIdRechercheEnabled, value);
        }

        private bool _isNomRechercheEnabled;

        // Indique si le champ nom de recherche est activé. 
        public bool IsNomRechercheEnabled
        {
            get => _isNomRechercheEnabled;
            set => SetProperty(ref _isNomRechercheEnabled, value);
        }

        private ModeActionConsole _modeActuel = ModeActionConsole.Aucun;

        // Le mode d'action actuel.
        public ModeActionConsole ModeActuel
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

        // Titre affiché selon le mode actuel.
        public string TitreAction => ModeActuel switch
        {
            ModeActionConsole.Ajout => "Ajouter une console",
            ModeActionConsole.Modification => "Modifier la console",
            ModeActionConsole.Recherche => "Rechercher une console",
            ModeActionConsole.Suppression => "Supprimer une console",
            _ => "Gestion des consoles"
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

        // Constructeur par défaut.  Utilise les services par défaut.
        public ConsoleViewModel() : this(new ConsoleService(), new DialogService())
        {
        }

        // Constructeur avec injection de dépendances.
        public ConsoleViewModel(IConsoleService consoleService, IDialogService dialogService)
        {
            _consoleService = consoleService ?? throw new ArgumentNullException(nameof(consoleService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            // Initialisation des commandes
            AjouterCommand = new RelayCommand(_ => ExecuterAjouter(), _ => PeutExecuterAction());
            ListerCommand = new RelayCommand(_ => ExecuterLister());
            ModifierCommand = new RelayCommand(_ => ExecuterModifier(), _ => PeutModifierOuSupprimer());
            RechercherCommand = new RelayCommand(_ => ExecuterRechercher(), _ => PeutExecuterAction());
            SupprimerCommand = new RelayCommand(_ => ExecuterSupprimer(), _ => PeutModifierOuSupprimer());
            ValiderCommand = new RelayCommand(_ => ExecuterValider(), _ => PeutValider());
            AnnulerCommand = new RelayCommand(_ => ExecuterAnnuler(), _ => ModeActuel != ModeActionConsole.Aucun);

            // Chargement initial des données
            ChargerDonnees();
        }

        // Constructeur avec chaîne de connexion personnalisée.
        public ConsoleViewModel(string connectionString)
            : this(new ConsoleService(connectionString), new DialogService())
        {
        }

        #endregion

        #region ===== MÉTHODES DE CHARGEMENT =====

        // Charge toutes les données nécessaires à la vue.
        private void ChargerDonnees()
        {
            try
            {
                ChargerConsoles();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement des données : {ex.Message}");
            }
        }

        // Charge la liste des consoles. 
        private void ChargerConsoles()
        {
            var listeConsoles = _consoleService.ListerConsoles();
            Consoles = new ObservableCollection<C_console>(listeConsoles);
        }

        // Charge les données de la console sélectionnée dans le formulaire.
        private void ChargerConsoleDansFormulaire()
        {
            if (ConsoleSelectionnee == null)
            {
                ViderFormulaire();
                return;
            }

            Nom = ConsoleSelectionnee.NOM ?? string.Empty;
            Constructeur = ConsoleSelectionnee.CONSTRUCTEUR ?? string.Empty;
            DateSortie = ConsoleSelectionnee.DATESORTIE;
        }

        // Vide tous les champs du formulaire. 
        private void ViderFormulaire()
        {
            Nom = string.Empty;
            Constructeur = string.Empty;
            DateSortie = DateTime.Today;
            IdConsoleRecherche = string.Empty;
            NomRecherche = string.Empty;
        }

        #endregion

        #region ===== CONDITIONS D'EXÉCUTION DES COMMANDES =====

        private bool PeutExecuterAction()
        {
            return ModeActuel == ModeActionConsole.Aucun;
        }

        private bool PeutModifierOuSupprimer()
        {
            return ModeActuel == ModeActionConsole.Aucun && ConsoleSelectionnee != null;
        }

        private bool PeutValider()
        {
            return ModeActuel != ModeActionConsole.Aucun;
        }

        #endregion

        #region ===== EXÉCUTION DES COMMANDES =====

        // Prépare le formulaire pour l'ajout d'une nouvelle console.
        private void ExecuterAjouter()
        {
            ViderFormulaire();
            ConsoleSelectionnee = null;
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionConsole.Ajout;
        }

        // Rafraîchit la liste des consoles.
        private void ExecuterLister()
        {
            try
            {
                ChargerConsoles();
                _dialogService.ShowMessage($"{Consoles.Count} console(s) chargée(s).");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors du chargement :  {ex.Message}");
            }
        }

        // Prépare le formulaire pour la modification de la console sélectionnée.
        private void ExecuterModifier()
        {
            if (ConsoleSelectionnee == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner une console à modifier.");
                return;
            }

            ChargerConsoleDansFormulaire();
            IsFormEnabled = true;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionConsole.Modification;
        }

        // Prépare le formulaire pour la recherche d'une console.
        private void ExecuterRechercher()
        {
            ViderFormulaire();
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = true;
            ModeActuel = ModeActionConsole.Recherche;
        }

        // Prépare le formulaire pour la suppression d'une console.
        private void ExecuterSupprimer()
        {
            if (ConsoleSelectionnee == null)
            {
                _dialogService.ShowWarning("Veuillez sélectionner une console à supprimer.");
                return;
            }

            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
            ModeActuel = ModeActionConsole.Suppression;

            string nomConsole = ConsoleSelectionnee.NOM ?? "cette console";
            if (_dialogService.ShowConfirmation($"Voulez-vous vraiment supprimer la console \"{nomConsole}\" ?"))
            {
                try
                {
                    _consoleService.SupprimerConsole(ConsoleSelectionnee.IDCONSOLE);
                    Consoles.Remove(ConsoleSelectionnee);
                    ConsoleSelectionnee = null;
                    ViderFormulaire();
                    _dialogService.ShowMessage("Console supprimée avec succès.");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Erreur lors de la suppression : {ex.Message}");
                }
            }

            ModeActuel = ModeActionConsole.Aucun;
        }

        // Valide l'action en cours (ajout, modification ou recherche).
        private void ExecuterValider()
        {
            switch (ModeActuel)
            {
                case ModeActionConsole.Ajout:
                    ValiderAjout();
                    break;
                case ModeActionConsole.Modification:
                    ValiderModification();
                    break;
                case ModeActionConsole.Recherche:
                    ValiderRecherche();
                    break;
            }
        }

        // Annule l'action en cours et réinitialise le formulaire. 
        private void ExecuterAnnuler()
        {
            ModeActuel = ModeActionConsole.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;

            if (ConsoleSelectionnee != null)
                ChargerConsoleDansFormulaire();
            else
                ViderFormulaire();
        }

        #endregion

        #region ===== VALIDATION DES ACTIONS =====

        // Valide et exécute l'ajout d'une nouvelle console.
        private void ValiderAjout()
        {
            if (!ValiderFormulaire()) return;

            try
            {
                int nouvelId = _consoleService.AjouterConsole(Nom, Constructeur, DateSortie);

                var nouvelleConsole = new C_console(nouvelId, Nom, Constructeur, DateSortie);
                Consoles.Add(nouvelleConsole);
                ConsoleSelectionnee = nouvelleConsole;

                _dialogService.ShowMessage("Console ajoutée avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        // Valide et exécute la modification de la console sélectionnée. 
        private void ValiderModification()
        {
            if (ConsoleSelectionnee == null)
            {
                _dialogService.ShowError("Aucune console sélectionnée.");
                return;
            }

            if (!ValiderFormulaire()) return;

            try
            {
                _consoleService.ModifierConsole(
                    ConsoleSelectionnee.IDCONSOLE,
                    Nom,
                    Constructeur,
                    DateSortie);

                // Mettre à jour l'objet local
                ConsoleSelectionnee.NOM = Nom;
                ConsoleSelectionnee.CONSTRUCTEUR = Constructeur;
                ConsoleSelectionnee.DATESORTIE = DateSortie;

                _dialogService.ShowMessage("Console modifiée avec succès.");
                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la modification :  {ex.Message}");
            }
        }

        // Valide et exécute la recherche d'une console par nom.
        private void ValiderRecherche()
        {
            if (string.IsNullOrWhiteSpace(NomRecherche))
            {
                _dialogService.ShowError("Veuillez entrer un nom à rechercher.");
                return;
            }

            try
            {
                var consoleTrouvee = Consoles.FirstOrDefault(c =>
                    c.NOM != null && c.NOM.Contains(NomRecherche, StringComparison.OrdinalIgnoreCase));

                if (consoleTrouvee != null)
                {
                    ConsoleSelectionnee = consoleTrouvee;
                    _dialogService.ShowMessage($"Console \"{consoleTrouvee.NOM}\" trouvée.");
                }
                else
                {
                    _dialogService.ShowWarning($"Aucune console trouvée avec le nom \"{NomRecherche}\".");
                }

                TerminerAction();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur lors de la recherche : {ex.Message}");
            }
        }

        // Valide les données du formulaire avant l'ajout ou la modification.
        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(Nom))
            {
                _dialogService.ShowError("Le nom de la console est obligatoire.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Constructeur))
            {
                _dialogService.ShowError("Le constructeur est obligatoire.");
                return false;
            }

            return true;
        }

        // Termine l'action en cours et réinitialise l'état. 
        private void TerminerAction()
        {
            ModeActuel = ModeActionConsole.Aucun;
            IsFormEnabled = false;
            IsIdRechercheEnabled = false;
            IsNomRechercheEnabled = false;
        }

        #endregion
    }

    #region ===== ÉNUMÉRATION =====

    // Énumération des modes d'action pour Console.
    public enum ModeActionConsole
    {
        Aucun,
        Ajout,
        Modification,
        Recherche,
        Suppression
    }

    #endregion

}
