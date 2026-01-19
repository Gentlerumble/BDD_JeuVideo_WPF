using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Genre : G_BaseDeDonnee
    {
        public G_Genre()
        {
        }

        public G_Genre(string chConn) : base(chConn)
        {
        }

        public int AjouterGenre(string Nom_)
        {
            EnsureConnection();
            return new A_Genre(ChaineDeConnexion).AjouterGenre(Nom_);
        }

        public int ModifierGenre(int IDGENRE_, string Nom_)
        {
            EnsureConnection();
            return new A_Genre(ChaineDeConnexion).ModifierGenre(IDGENRE_, Nom_);
        }

        public int SupprimerGenre(int IDGENRE_)
        {
            EnsureConnection();
            return new A_Genre(ChaineDeConnexion).SupprimerGenre(IDGENRE_);
        }

        public List<C_genre> ListerGenre()
        {
            EnsureConnection();
            return new A_Genre(ChaineDeConnexion).ListerGenre();
        }

        public C_genre RechercherGenre(int IDGENRE_)
        {
            EnsureConnection();
            return new A_Genre(ChaineDeConnexion).RechercherGenre(IDGENRE_);
        }
    }
}
