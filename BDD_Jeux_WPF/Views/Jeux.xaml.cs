using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Jeux : Window
    {
        public Jeux()
        {
            InitializeComponent();
        }

        public Jeux(string connectionString)
        {
            InitializeComponent();

            DataContext = new JeuxViewModel(
                new JeuxService(connectionString),
                new DialogService()
            );
        }
    }
}