using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_BaseDeDonnee
    {
        protected string ChaineDeConnexion;

        public G_BaseDeDonnee()
        {
            // fallback vers les settings si aucun chConn fourni
            ChaineDeConnexion = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public G_BaseDeDonnee(string chConn)
        {
            ChaineDeConnexion = chConn;
        }

        // Retourne une chaîne de connexion utilisable (fallback vers Settings si nécessaire)
        protected string GetConnectionString()
        {
            return !string.IsNullOrWhiteSpace(ChaineDeConnexion)
                ? ChaineDeConnexion
                : ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        // Vérifie que la chaîne de connexion est initialisée, lève une exception si non
        protected void EnsureConnection()
        {
            if (string.IsNullOrWhiteSpace(GetConnectionString()))
                throw new InvalidOperationException("Chaîne de connexion non initialisée.");
        }
    }
}
