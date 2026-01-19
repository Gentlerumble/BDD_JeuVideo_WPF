using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Achat : Window
    {
        public Achat()
        {
            InitializeComponent();
        }

        public Achat(string connectionString)
        {
            InitializeComponent();

            // Injecter le ViewModel avec la chaîne de connexion
            DataContext = new AchatViewModel(
                new AchatsService(connectionString),
                new DialogService()
            );
        }
    }
}