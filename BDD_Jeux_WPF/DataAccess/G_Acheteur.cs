using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Acheteur : G_BaseDeDonnee
    {
        public G_Acheteur() { }

        public G_Acheteur(string chConn) : base(chConn) { }

        private void EnsureConnection()
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException("Chaîne de connexion non initialisée.");
        }

        public int AjouterAcheteur(string Nom_, string Prenom_, string Email_, string Telephone_, string Adresse_, string Ville_, string Pays_, string Genre_)
        {
            EnsureConnection();
            return new A_Acheteur(ChaineDeConnexion).AjouterAcheteur(Nom_, Prenom_, Email_, Telephone_, Adresse_, Ville_, Pays_, Genre_);
        }

        public int ModifierAcheteur(int IDACHETEUR_, string Nom_, string Prenom_, string Email_, string Telephone_, string Adresse_, string Ville_, string Pays_, string Genre_)
        {
            EnsureConnection();
            return new A_Acheteur(ChaineDeConnexion).ModifierAcheteur(IDACHETEUR_, Nom_, Prenom_, Email_, Telephone_, Adresse_, Ville_, Pays_, Genre_);
        }

        public int SupprimerAcheteur(int IDACHETEUR_)
        {
            EnsureConnection();
            return new A_Acheteur(ChaineDeConnexion).SupprimerAcheteur(IDACHETEUR_);
        }

        public List<C_Acheteur> ListerAcheteur()
        {
            EnsureConnection();
            return new A_Acheteur(ChaineDeConnexion).ListerAcheteur();
        }

        public C_Acheteur RechercherAcheteur(int IDACHETEUR_)
        {
            EnsureConnection();
            return new A_Acheteur(ChaineDeConnexion).RechercherAcheteur(IDACHETEUR_);
        }
    }
}
