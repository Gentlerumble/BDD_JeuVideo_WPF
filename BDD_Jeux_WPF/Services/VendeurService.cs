using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace BDD_Jeux_WPF.Services
{
    public class VendeurService : IVendeurService
    {
        private readonly string _connectionString;
        public VendeurService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public VendeurService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_Vendeur> ListerVendeurs()
        {
            return new G_Vendeur(_connectionString).ListerVendeur();
        }

        public C_Vendeur? RechercherVendeur(int idVendeur)
        {
            var vendeur = new G_Vendeur(_connectionString).RechercherVendeur(idVendeur);
            // Retourne null si le vendeur n'existe pas (IDVENDEUR == 0)
            return vendeur?.IDVENDEUR > 0 ? vendeur : null;
        }

        public int AjouterVendeur(string nom, string prenom, string email, string telephone,
                                  string adresse, string ville, string pays, string genre)
        {
            return new G_Vendeur(_connectionString).AjouterVendeur(
                nom, prenom, email, telephone, adresse, ville, pays, genre);
        }

        public int ModifierVendeur(int idVendeur, string nom, string prenom, string email,
                                   string telephone, string adresse, string ville, string pays, string genre)
        {
            return new G_Vendeur(_connectionString).ModifierVendeur(
                idVendeur, nom, prenom, email, telephone, adresse, ville, pays, genre);
        }

        public int SupprimerVendeur(int idVendeur)
        {
            return new G_Vendeur(_connectionString).SupprimerVendeur(idVendeur);
        }
    }
}