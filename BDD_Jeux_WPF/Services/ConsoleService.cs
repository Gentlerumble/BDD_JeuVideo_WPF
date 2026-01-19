using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace BDD_Jeux_WPF.Services
{
    public class ConsoleService : IConsoleService
    {

        private readonly string _connectionString;

        public ConsoleService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public ConsoleService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_console> ListerConsoles()
        {
            return new G_Console(_connectionString).ListerConsole();
        }

        public C_console? RechercherConsole(int idConsole)
        {
            var console = new G_Console(_connectionString).RechercherConsole(idConsole);
            // Retourne null si la console n'existe pas (IDCONSOLE == 0)
            return console?.IDCONSOLE > 0 ? console : null;
        }

        public int AjouterConsole(string nom, string constructeur, DateTime dateSortie)
        {
            return new G_Console(_connectionString).AjouterConsole(nom, constructeur, dateSortie);
        }

        public int ModifierConsole(int idConsole, string nom, string constructeur, DateTime dateSortie)
        {
            return new G_Console(_connectionString).ModifierConsole(idConsole, nom, constructeur, dateSortie);
        }

        public int SupprimerConsole(int idConsole)
        {
            return new G_Console(_connectionString).SupprimerConsole(idConsole);
        }
    }
}
