using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Genre : Window
    {
        public Genre()
        {
            InitializeComponent();
        }

        public Genre(string connectionString)
        {
            InitializeComponent();

            DataContext = new GenreViewModel(
                new GenreService(connectionString),
                new DialogService()
            );
        }
    }
}