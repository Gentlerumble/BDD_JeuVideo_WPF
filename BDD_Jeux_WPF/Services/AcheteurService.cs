using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using BDD_Jeux_WPF.DataAccess;

namespace BDD_Jeux_WPF.Services
{
    public class AcheteurService : IAcheteurService
    {
        private readonly string _connectionString;

        public AcheteurService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public AcheteurService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_Acheteur> ListerAcheteurs()
        {
            return new G_Acheteur(_connectionString).ListerAcheteur();
        }

        public C_Acheteur? RechercherAcheteur(int IDAcheteur)
        {
            var acheteur = new G_Acheteur(_connectionString).RechercherAcheteur(IDAcheteur);
            // Retourne null si l'acheteur n'existe pas (IDACHETEUR == 0)
            return acheteur?.IDACHETEUR > 0 ? acheteur : null;
        }

        public int AjouterAcheteur(string Nom, string Prenom, string Email, string Telephone,
                                   string Adresse, string Ville, string Pays, string Genre)
        {
            return new G_Acheteur(_connectionString).AjouterAcheteur(
                Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, Genre);
        }

        public int ModifierAcheteur(int IDAcheteur, string Nom, string Prenom, string Email,
                                    string Telephone, string Adresse, string Ville, string Pays, string Genre)
        {
            return new G_Acheteur(_connectionString).ModifierAcheteur(
                IDAcheteur, Nom, Prenom, Email, Telephone, Adresse, Ville, Pays, Genre);
        }

        public int SupprimerAcheteur(int IDAcheteur)
        {
            return new G_Acheteur(_connectionString).SupprimerAcheteur(IDAcheteur);
        }
    }
}
