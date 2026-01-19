using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Vente : Window
    {
        public Vente()
        {
            InitializeComponent();

            // Initialiser le ViewModel avec tous les services
            DataContext = new VenteViewModel(
                new VenteService(),
                new DialogService(),
                new EmailService()
            );
        }

        public Vente(string connectionString)
        {
            InitializeComponent();

            // Initialiser le ViewModel avec tous les services
            DataContext = new VenteViewModel(
                new VenteService(connectionString),
                new DialogService(),
                new EmailService()
            );
        }
    }
}