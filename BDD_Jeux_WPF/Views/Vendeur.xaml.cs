using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Configuration;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Vendeur : Window
    {
        public Vendeur()
        {
            InitializeComponent();

            // Récupérer la chaîne de connexion
            var cs = ConfigurationManager.ConnectionStrings["maConnexion"];
            string connectionString = cs?.ConnectionString ?? string.Empty;

            // Initialiser le DataContext
            if (!string.IsNullOrEmpty(connectionString))
            {
                DataContext = new VendeurViewModel(
                    new VendeurService(connectionString),
                    new DialogService()
                );
            }
            else
            {
                MessageBox.Show("Erreur :  Chaîne de connexion introuvable.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public Vendeur(string connectionString)
        {
            InitializeComponent();

            // Injecter le ViewModel avec la chaîne de connexion
            DataContext = new VendeurViewModel(
                new VendeurService(connectionString),
                new DialogService()
            );
        }
    }
}