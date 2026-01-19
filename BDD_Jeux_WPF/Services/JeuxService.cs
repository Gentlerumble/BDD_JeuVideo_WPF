using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace BDD_Jeux_WPF.Services
{
    public class JeuxService : IJeuxService
    {
        private readonly string _connectionString;

        public JeuxService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public JeuxService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_jeuxvideos> ListerJeux()
        {
            return new G_JeuxVideos(_connectionString).ListerJeux();
        }

        public C_jeuxvideos? RechercherJeu(int idJeux)
        {
            var jeu = new G_JeuxVideos(_connectionString).SelectionnerUnJeu(idJeux);
            return jeu;
        }

        public int AjouterJeu(string titre, int idConsole, int idGenre, DateTime dateSortie, decimal prix, int note, string pays)
        {
            return new G_JeuxVideos(_connectionString).AjouterJeux(titre, idConsole, idGenre, dateSortie, prix, note, pays);
        }

        public int ModifierJeu(int idJeux, string titre, int idConsole, int idGenre, DateTime dateSortie, decimal prix, int note, string pays)
        {
            return new G_JeuxVideos(_connectionString).ModifierJeux(idJeux, titre, idConsole, idGenre, dateSortie, prix, note, pays);
        }

        public int SupprimerJeu(int idJeux)
        {
            return new G_JeuxVideos(_connectionString).SupprimerJeux(idJeux);
        }

        public bool JeuEstDansAchats(int idJeux)
        {
            var achats = new G_Achats(_connectionString).ListerAchats();
            return achats.Any(a => a.IDJEUX == idJeux);
        }
    }
}