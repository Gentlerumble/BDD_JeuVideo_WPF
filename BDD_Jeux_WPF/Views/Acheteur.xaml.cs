using System;
using BDD_Jeux_WPF.Services;
using BDD_Jeux_WPF.ViewModels;
using System.Windows;

namespace BDD_Jeux_WPF.Views
{
    public partial class Acheteur : Window
    {
        public Acheteur()
        {
            InitializeComponent();
        }

        public Acheteur(string connectionString)
        {
            InitializeComponent();

            DataContext = new AcheteurViewModel(
                new AcheteurService(connectionString),
                new DialogService()
            );
        }
    }
        
}
