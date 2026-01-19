using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace BDD_Jeux_WPF.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel? _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            // Initialiser le ViewModel
            _viewModel = new MainViewModel(new DialogService());
            DataContext = _viewModel;
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (_viewModel == null) return;

            // Obtenir la position de la souris relative à la fenêtre
            var position = e.GetPosition(this);

            // Normaliser les coordonnées (0 à 1)
            double width = this.ActualWidth > 0 ? this.ActualWidth : 1;
            double height = this.ActualHeight > 0 ? this.ActualHeight : 1;

            double posX = position.X / width;
            double posY = position.Y / height;

            // Mettre à jour la couleur via le ViewModel
            _viewModel.MettreAJourCouleur(posX, posY);
        }

        private void Window_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_viewModel == null) return;

            // Réinitialiser la couleur par défaut
            _viewModel.ReinitialiserCouleur();
        }
    }
}