using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Helpers;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BDD_Jeux_WPF.ViewModels
{
    // ViewModel principal pour la fenêtre MainWindow.
    public class MainViewModel : ViewModelBase
    {
        #region ===== SERVICES =====

        private readonly IDialogService _dialogService;
        private readonly IStatistiqueService _statistiquesService;
        private readonly string _connectionString;
        private readonly DispatcherTimer _timerRefresh;

        #endregion

        #region ===== PROPRIÉTÉS GÉNÉRALES =====

        private string _titreApplication = "Collection de Léo";
        public string TitreApplication
        {
            get => _titreApplication;
            set => SetProperty(ref _titreApplication, value);
        }

        #endregion

        #region ===== PROPRIÉTÉS DE COULEUR (BANNIÈRE) =====

        private Color _couleurBanniere = Color.FromRgb(76, 175, 80);
        public Color CouleurBanniere
        {
            get => _couleurBanniere;
            set => SetProperty(ref _couleurBanniere, value);
        }

        private Color _couleurBanniereFin = Color.FromRgb(46, 125, 50);
        public Color CouleurBanniereFin
        {
            get => _couleurBanniereFin;
            set => SetProperty(ref _couleurBanniereFin, value);
        }

        private Color _couleurTitre = Colors.White;
        public Color CouleurTitre
        {
            get => _couleurTitre;
            set => SetProperty(ref _couleurTitre, value);
        }

        #endregion

        #region ===== STATISTIQUES TEMPS RÉEL =====

        private int _nombreJeux;
        public int NombreJeux
        {
            get => _nombreJeux;
            set => SetProperty(ref _nombreJeux, value);
        }

        private decimal _valeurCollection;
        public decimal ValeurCollection
        {
            get => _valeurCollection;
            set => SetProperty(ref _valeurCollection, value);
        }

        private decimal _totalVentes;
        public decimal TotalVentes
        {
            get => _totalVentes;
            set => SetProperty(ref _totalVentes, value);
        }

        private decimal _totalAchats;
        public decimal TotalAchats
        {
            get => _totalAchats;
            set => SetProperty(ref _totalAchats, value);
        }

        private decimal _benefice;
        public decimal Benefice
        {
            get => _benefice;
            set
            {
                if (SetProperty(ref _benefice, value))
                {
                    // Mettre à jour les propriétés dérivées
                    BeneficeFormate = value >= 0 ? $"+{value:N2} €" : $"{value:N2} €";
                    BeneficeBrush = value >= 0 ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
                }
            }
        }

        private string _beneficeFormate = "+0,00 €";
        public string BeneficeFormate
        {
            get => _beneficeFormate;
            set => SetProperty(ref _beneficeFormate, value);
        }

        private Brush _beneficeBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80));
        public Brush BeneficeBrush
        {
            get => _beneficeBrush;
            set => SetProperty(ref _beneficeBrush, value);
        }

        private decimal _beneficeMois;
        public decimal BeneficeMois
        {
            get => _beneficeMois;
            set
            {
                if (SetProperty(ref _beneficeMois, value))
                {
                    BeneficeMoisFormate = value >= 0 ? $"+{value:N2} €" : $"{value:N2} €";
                    BeneficeMoisBrush = value >= 0 ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
                }
            }
        }

        private string _beneficeMoisFormate = "+0,00 €";
        public string BeneficeMoisFormate
        {
            get => _beneficeMoisFormate;
            set => SetProperty(ref _beneficeMoisFormate, value);
        }

        private Brush _beneficeMoisBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80));
        public Brush BeneficeMoisBrush
        {
            get => _beneficeMoisBrush;
            set => SetProperty(ref _beneficeMoisBrush, value);
        }

        private double _noteMoyenne;
        public double NoteMoyenne
        {
            get => _noteMoyenne;
            set => SetProperty(ref _noteMoyenne, value);
        }

        private string _jeuPlusCher = "N/A";
        public string JeuPlusCher
        {
            get => _jeuPlusCher;
            set => SetProperty(ref _jeuPlusCher, value);
        }

        private string _consolePopulaire = "N/A";
        public string ConsolePopulaire
        {
            get => _consolePopulaire;
            set => SetProperty(ref _consolePopulaire, value);
        }

        private string _genrePopulaire = "N/A";
        public string GenrePopulaire
        {
            get => _genrePopulaire;
            set => SetProperty(ref _genrePopulaire, value);
        }

        private string _meilleurAcheteur = "N/A";
        public string MeilleurAcheteur
        {
            get => _meilleurAcheteur;
            set => SetProperty(ref _meilleurAcheteur, value);
        }

        private string _derniereMAJ = "Jamais";
        public string DerniereMAJ
        {
            get => _derniereMAJ;
            set => SetProperty(ref _derniereMAJ, value);
        }

        #endregion

        #region ===== COMMANDES =====

        public ICommand OuvrirJeuxCommand { get; }
        public ICommand OuvrirConsolesCommand { get; }
        public ICommand OuvrirGenresCommand { get; }
        public ICommand OuvrirAcheteursCommand { get; }
        public ICommand OuvrirVendeursCommand { get; }
        public ICommand OuvrirAchatsCommand { get; }
        public ICommand OuvrirVentesCommand { get; }
        public ICommand AfficherChiffreAffairesCommand { get; }
        public ICommand ExporterHtmlCommand { get; }
        public ICommand AfficherCorrespondancesCommand { get; }
        public ICommand AfficherAideCommand { get; }
        public ICommand RafraichirStatistiquesCommand { get; }

        #endregion

        #region ===== CONSTRUCTEURS =====

        public MainViewModel() : this(new DialogService(), new StatistiquesService())
        {
        }

        public MainViewModel(IDialogService dialogService) : this(dialogService, new StatistiquesService())
        {
        }

        public MainViewModel(IDialogService dialogService, IStatistiqueService statistiquesService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _statistiquesService = statistiquesService ?? throw new ArgumentNullException(nameof(statistiquesService));

            var cs = ConfigurationManager.ConnectionStrings["maConnexion"];
            _connectionString = cs?.ConnectionString ?? string.Empty;

            // Commandes de navigation
            OuvrirJeuxCommand = new RelayCommand(_ => OuvrirJeux());
            OuvrirConsolesCommand = new RelayCommand(_ => OuvrirConsoles());
            OuvrirGenresCommand = new RelayCommand(_ => OuvrirGenres());
            OuvrirAcheteursCommand = new RelayCommand(_ => OuvrirAcheteurs());
            OuvrirVendeursCommand = new RelayCommand(_ => OuvrirVendeurs());
            OuvrirAchatsCommand = new RelayCommand(_ => OuvrirAchats());
            OuvrirVentesCommand = new RelayCommand(_ => OuvrirVentes());

            // Commandes fonctionnalités
            AfficherChiffreAffairesCommand = new RelayCommand(_ => AfficherChiffreAffaires());
            ExporterHtmlCommand = new RelayCommand(_ => ExporterHtml());
            AfficherCorrespondancesCommand = new RelayCommand(_ => AfficherCorrespondances());
            AfficherAideCommand = new RelayCommand(_ => AfficherAide());
            RafraichirStatistiquesCommand = new RelayCommand(_ => RafraichirStatistiques());

            // Timer pour rafraîchir les statistiques toutes les 30 secondes
            _timerRefresh = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            _timerRefresh.Tick += (s, e) => RafraichirStatistiques();
            _timerRefresh.Start();

            // Charger les statistiques initiales
            RafraichirStatistiques();
        }

        #endregion

        #region ===== MÉTHODES DE COULEUR =====

        public void MettreAJourCouleur(double posX, double posY)
        {
            posX = Math.Max(0, Math.Min(1, posX));
            posY = Math.Max(0, Math.Min(1, posY));

            byte r = (byte)(255 * posX);
            byte g = (byte)(255 * posY);
            byte b = (byte)(255 * (1 - posX) * (1 - posY));

            CouleurBanniere = Color.FromRgb(r, g, b);
            CouleurBanniereFin = Color.FromRgb((byte)(r * 0.6), (byte)(g * 0.6), (byte)(b * 0.6));
            CouleurTitre = Color.FromRgb((byte)(255 - r), (byte)(255 - g), (byte)(255 - b));
        }

        public void ReinitialiserCouleur()
        {
            CouleurBanniere = Color.FromRgb(76, 175, 80);
            CouleurBanniereFin = Color.FromRgb(46, 125, 50);
            CouleurTitre = Colors.White;
        }

        #endregion

        #region ===== MÉTHODES DE STATISTIQUES =====

        private void RafraichirStatistiques()
        {
            try
            {
                var stats = _statistiquesService.CalculerStatistiques();

                NombreJeux = stats.NombreJeux;
                ValeurCollection = stats.ValeurTotaleCollection;
                TotalVentes = stats.TotalVentes;
                TotalAchats = stats.TotalAchats;
                Benefice = stats.Benefice;
                BeneficeMois = stats.BeneficeMoisEnCours;
                NoteMoyenne = stats.NoteMoyenne;
                JeuPlusCher = stats.JeuLePlusCher;
                ConsolePopulaire = stats.ConsolePopulaire;
                GenrePopulaire = stats.GenrePopulaire;
                MeilleurAcheteur = string.IsNullOrEmpty(stats.MeilleurAcheteur)
                    ? "N/A"
                    : $"{stats.MeilleurAcheteur} ({stats.MontantMeilleurAcheteur: N2} €)";
                DerniereMAJ = DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur stats: {ex.Message}");
            }
        }

        #endregion

        #region ===== MÉTHODES DE NAVIGATION =====

        private void OuvrirJeux()
        {
            try
            {
                var fenetre = new Views.Jeux(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur :  {ex.Message}");
            }
        }

        private void OuvrirConsoles()
        {
            try
            {
                var fenetre = new Views.Console(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void OuvrirGenres()
        {
            try
            {
                var fenetre = new Views.Genre(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void OuvrirAcheteurs()
        {
            try
            {
                var fenetre = new Views.Acheteur(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void OuvrirVendeurs()
        {
            try
            {
                var fenetre = new Views.Vendeur(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void OuvrirAchats()
        {
            try
            {
                var fenetre = new Views.Achat(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void OuvrirVentes()
        {
            try
            {
                var fenetre = new Views.Vente(_connectionString);
                fenetre.ShowDialog();
                RafraichirStatistiques();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        #endregion

        #region ===== MÉTHODES FONCTIONNALITÉS =====

        private void AfficherChiffreAffaires()
        {
            try
            {
                DataTable dt = new DataTable();
                using (var connexion = new SqlConnection(_connectionString))
                using (var commande = new SqlCommand("ChiffreAffairesMensuel", connexion))
                {
                    commande.CommandType = CommandType.StoredProcedure;
                    connexion.Open();
                    using (var reader = commande.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }

                var win = new Window
                {
                    Title = "Chiffre d'affaires mensuel",
                    Width = 600,
                    Height = 450,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };

                var dgv = new System.Windows.Controls.DataGrid
                {
                    IsReadOnly = true,
                    AutoGenerateColumns = true,
                    ItemsSource = dt.DefaultView
                };

                win.Content = dgv;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void ExporterHtml()
        {
            try
            {
                var sfd = new SaveFileDialog
                {
                    Filter = "Fichier HTML (*.html)|*.html",
                    FileName = "CollectionJeux.html",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                };

                if (sfd.ShowDialog() == true)
                {
                    var jeux = new G_JeuxVideos(_connectionString).ListerJeux();
                    var consoles = new G_Console(_connectionString).ListerConsole();
                    var genres = new G_Genre(_connectionString).ListerGenre();

                    var dictConsoles = consoles.ToDictionary(c => c.IDCONSOLE, c => c.NOM);
                    var dictGenres = genres.ToDictionary(g => g.IDGENRE, g => g.NOM);

                    var sb = new StringBuilder();
                    sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>Ma Collection</title>");
                    sb.AppendLine("<style>body{font-family: Arial;margin:20px}table{border-collapse:collapse;width:100%}");
                    sb.AppendLine("td,th{border:1px solid #888;padding:8px}th{background:#4CAF50;color: white}</style></head><body>");
                    sb.AppendLine($"<h2>Ma Collection de Jeux Vidéo</h2><p>Exporté le {DateTime.Now:dd/MM/yyyy à HH:mm}</p>");
                    sb.AppendLine("<table><tr><th>ID</th><th>Titre</th><th>Console</th><th>Genre</th><th>Prix</th><th>Note</th></tr>");

                    foreach (var jeu in jeux)
                    {
                        string console = dictConsoles.ContainsKey(jeu.CONSOLEID) ? dictConsoles[jeu.CONSOLEID] ?? "" : "";
                        string genre = dictGenres.ContainsKey(jeu.GENREID) ? dictGenres[jeu.GENREID] ?? "" : "";
                        sb.AppendLine($"<tr><td>{jeu.IDJEUX}</td><td>{jeu.TITRE}</td><td>{console}</td><td>{genre}</td><td>{jeu.PRIX:N2} €</td><td>{jeu.NOTE}/10</td></tr>");
                    }

                    sb.AppendLine($"</table><p><b>Total :  {jeux.Count} jeu(x)</b></p></body></html>");
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true }); } catch { }
                    _dialogService.ShowMessage("Export terminé !");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur :  {ex.Message}");
            }
        }

        private void AfficherCorrespondances()
        {
            try
            {
                var jeux = new G_JeuxVideos(_connectionString).ListerJeux();
                var acheteurs = new G_Acheteur(_connectionString).ListerAcheteur();
                var vendeurs = new G_Vendeur(_connectionString).ListerVendeur();

                var sb = new StringBuilder();
                sb.AppendLine("<! DOCTYPE html><html><head><meta charset='utf-8'><title>Correspondances</title>");
                sb.AppendLine("<style>body{font-family:Arial;margin:20px}table{border-collapse:collapse}td,th{border:1px solid #888;padding:6px}th{background:#4CAF50;color:white}. match{background:#90EE90;text-align:center}</style></head><body>");
                sb.AppendLine("<h2>Correspondances par Pays</h2><table><tr><th>Jeu (Pays)</th>");

                foreach (var a in acheteurs) sb.Append($"<th>Ach. {a.NOM}</th>");
                foreach (var v in vendeurs) sb.Append($"<th>Vend. {v.NOM}</th>");
                sb.AppendLine("</tr>");

                foreach (var jeu in jeux)
                {
                    sb.Append($"<tr><td>{jeu.TITRE} ({jeu.PAYS})</td>");
                    foreach (var a in acheteurs)
                        sb.Append(a.PAYS?.Equals(jeu.PAYS, StringComparison.OrdinalIgnoreCase) == true ? "<td class='match'>✔</td>" : "<td></td>");
                    foreach (var v in vendeurs)
                        sb.Append(v.PAYS?.Equals(jeu.PAYS, StringComparison.OrdinalIgnoreCase) == true ? "<td class='match'>✔</td>" : "<td></td>");
                    sb.AppendLine("</tr>");
                }

                sb.AppendLine("</table></body></html>");

                var sfd = new SaveFileDialog { Filter = "HTML (*.html)|*.html", FileName = "Correspondances.html" };
                if (sfd.ShowDialog() == true)
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true }); } catch { }
                    _dialogService.ShowMessage("Export terminé !");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Erreur : {ex.Message}");
            }
        }

        private void AfficherAide()
        {
            string message =
                "AIDE - Collection de Jeux Vidéo\n" +
                "================================\n\n" +
                "FONCTIONNALITÉS :\n" +
                "- Gérer les jeux, consoles, genres\n" +
                "- Gérer les acheteurs et vendeurs\n" +
                "- Enregistrer les achats et ventes\n" +
                "- Exporter en HTML\n" +
                "- Envoyer des tickets par email\n\n" +
                "STATISTIQUES TEMPS RÉEL :\n" +
                "Les statistiques se mettent à jour\n" +
                "automatiquement toutes les 30 secondes.\n\n" +
                "La bannière change de couleur\n" +
                "avec la souris ! ";

            _dialogService.ShowMessage(message);
        }

        #endregion
    }
}