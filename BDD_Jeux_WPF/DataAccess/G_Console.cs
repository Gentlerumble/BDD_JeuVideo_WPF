using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Console : G_BaseDeDonnee
    {
        public G_Console() { }

        public G_Console(string chConn) : base(chConn) { }

        private void EnsureConnection()
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException("Chaîne de connexion non initialisée.");
        }

        public int AjouterConsole(string Nom_, string Constructeur_, DateTime DateSortie_)
        {
            EnsureConnection();
            return new A_Console(ChaineDeConnexion).AjouterConsole(Nom_, Constructeur_, DateSortie_);
        }

        public int ModifierConsole(int IDCONSOLE_, string Nom_, string Constructeur_, DateTime DateSortie_)
        {
            EnsureConnection();
            return new A_Console(ChaineDeConnexion).ModifierConsole(IDCONSOLE_, Nom_, Constructeur_, DateSortie_);
        }

        public int SupprimerConsole(int IDCONSOLE_)
        {
            EnsureConnection();
            return new A_Console(ChaineDeConnexion).SupprimerConsole(IDCONSOLE_);
        }

        public List<C_console> ListerConsole()
        {
            EnsureConnection();
            return new A_Console(ChaineDeConnexion).ListerConsole();
        }

        public C_console RechercherConsole(int IDCONSOLE_)
        {
            EnsureConnection();
            return new A_Console(ChaineDeConnexion).RechercherConsole(IDCONSOLE_);
        }
    }
}
