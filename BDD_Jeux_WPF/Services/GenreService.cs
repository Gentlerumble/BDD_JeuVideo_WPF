using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace BDD_Jeux_WPF.Services
{
    public class GenreService : IGenreService
    {
        private readonly string _connectionString;
        public GenreService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public GenreService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_genre> ListerGenres()
        {
            return new G_Genre(_connectionString).ListerGenre();
        }

        public C_genre? RechercherGenre(int idGenre)
        {
            var genre = new G_Genre(_connectionString).RechercherGenre(idGenre);
            return genre?.IDGENRE > 0 ? genre : null;
        }

        public int AjouterGenre(string nom)
        {
            return new G_Genre(_connectionString).AjouterGenre(nom);
        }

        public int ModifierGenre(int idGenre, string nom)
        {
            return new G_Genre(_connectionString).ModifierGenre(idGenre, nom);
        }

        public int SupprimerGenre(int idGenre)
        {
            return new G_Genre(_connectionString).SupprimerGenre(idGenre);
        }
    }
}