using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Console : Window
    {
        public Console()
        {
            InitializeComponent();
        }

        public Console(string connectionString)
        {
            InitializeComponent();

            DataContext = new ConsoleViewModel(
                new ConsoleService(connectionString),
                new DialogService()
            );
        }
    }
}