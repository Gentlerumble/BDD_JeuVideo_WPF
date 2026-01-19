using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_BaseDeDonnee
    {
        // Maintenu pour compatibilité éventuelle, mais usage recommandé : CreateConnection/CreateCommand
        protected SqlConnection _Connexion;
        protected SqlCommand _Commande;
        private readonly string _ConnectionString;

        public A_BaseDeDonnee()
        {
            // fallback vers les settings si aucun chConn fourni
            _ConnectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public A_BaseDeDonnee(string chConn)
        {
            if (string.IsNullOrWhiteSpace(chConn))
                throw new ArgumentException("La chaîne de connexion est vide !", nameof(chConn));

            _ConnectionString = chConn;

            // Initialise des objets persistants pour compatibilité (usage limité recommandé)
            _Connexion = new SqlConnection(_ConnectionString);
            _Commande = new SqlCommand
            {
                Connection = _Connexion,
                CommandType = CommandType.StoredProcedure
            };
        }

        public A_BaseDeDonnee(string chConn, string sComm)
        {
            if (string.IsNullOrWhiteSpace(chConn))
                throw new ArgumentException("La chaîne de connexion est vide !", nameof(chConn));

            _ConnectionString = chConn;

            _Connexion = new SqlConnection(_ConnectionString);
            _Commande = new SqlCommand(sComm, _Connexion)
            {
                CommandType = CommandType.StoredProcedure
            };
        }

        // Retourne la chaîne de connexion utilisable (fallback vers Settings si nécessaire)
        protected string GetConnectionString()
        {
            if (!string.IsNullOrWhiteSpace(_ConnectionString))
                return _ConnectionString;

            // dernier recours : settings de l'application
            return ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        // Crée une connexion locale (utiliser with using(...) pour assurer Dispose)
        protected SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        // Crée une commande locale liée à une nouvelle connexion (CommandType = StoredProcedure)
        protected SqlCommand CreateCommand(string storedProcedure = null)
        {
            var conn = CreateConnection();
            var cmd = new SqlCommand(storedProcedure ?? string.Empty, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            return cmd;
        }
    }
}
