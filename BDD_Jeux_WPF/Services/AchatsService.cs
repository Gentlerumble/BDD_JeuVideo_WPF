using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Services.Interfaces;
using System.Configuration;

namespace BDD_Jeux_WPF.Services
{
    public class AchatsService : IAchatsService
    {
        private readonly string _connectionString;
        
        public AchatsService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public AchatsService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion est vide !", nameof(connectionString));
            _connectionString = connectionString;
        }

        public List<C_Achats> ListerAchats()
        {
            return new G_Achats(_connectionString).ListerAchats();
        }

        public C_Achats? RechercherAchat(int IDAchat)
        {
            return new G_Achats(_connectionString).RechercherAchat(IDAchat);
        }

        public int AjouterAchat(int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat)
        {
            return new G_Achats(_connectionString).AjouterAchat(IDJeux, IDVendeur, Prix, DateAchat);
        }

        public int ModifierAchat(int IDAchat, int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat)
        {
            return new G_Achats(_connectionString).ModifierAchat(IDAchat, IDJeux, IDVendeur, Prix, DateAchat);
        }

        public int SupprimerAchat(int IDAchat)
        {
            return new G_Achats(_connectionString).SupprimerAchat(IDAchat);
        }
    }
}
