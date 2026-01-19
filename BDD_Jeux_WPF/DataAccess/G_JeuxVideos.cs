using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_JeuxVideos : G_BaseDeDonnee
    {
        public G_JeuxVideos()
        {
        }

        public G_JeuxVideos(string chConn) : base(chConn)
        {
        }

        private void EnsureConnection()
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException("Chaîne de connexion non initialisée.");
        }

        public int AjouterJeux(string Titre_, int IDConsole_, int IDGenre, DateTime DateSortie_, decimal Prix_, int Note_, string Pays_)
        {
            EnsureConnection();
            return new A_JeuxVideos(ChaineDeConnexion).AjouterJeux(Titre_, IDConsole_, IDGenre, DateSortie_, Prix_, Note_, Pays_);
        }

        public int ModifierJeux(int IDJEUX_, string Titre_, int IDConsole_, int IDGenre_, DateTime DateSortie_, decimal Prix_, int Note_, string Pays_)
        {
            EnsureConnection();
            return new A_JeuxVideos(ChaineDeConnexion).ModifierJeux(IDJEUX_, Titre_, IDConsole_, IDGenre_, DateSortie_, Prix_, Note_, Pays_);
        }

        public int SupprimerJeux(int IDJEUX_)
        {
            EnsureConnection();
            return new A_JeuxVideos(ChaineDeConnexion).SupprimerJeux(IDJEUX_);
        }

        public List<C_jeuxvideos> ListerJeux()
        {
            EnsureConnection();
            return new A_JeuxVideos(ChaineDeConnexion).ListerJeux();
        }

        public C_jeuxvideos SelectionnerUnJeu(int IDJEUX_)
        {
            EnsureConnection();
            return new A_JeuxVideos(ChaineDeConnexion).SelectionnerUnJeu(IDJEUX_);
        }
    }
}
