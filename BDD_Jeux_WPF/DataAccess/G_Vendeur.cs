using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Vendeur : G_BaseDeDonnee
    {
        public G_Vendeur()
        {
        }

        public G_Vendeur(string chConn) : base(chConn)
        {
        }

        private void EnsureConnectionLocal()
        {
            // Utilise le helper protégé de G_BaseDeDonnee si disponible,
            // sinon vérifie directement la chaîne (compatibilité)
            try
            {
                EnsureConnection();
            }
            catch (MissingMethodException)
            {
                if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                    throw new InvalidOperationException("Chaîne de connexion non initialisée.");
            }
        }

        public int AjouterVendeur(string Nom_, string Prenom_, string Email_, string Telephone_, string Adresse_, string Ville_, string Pays_, string Genre_)
        {
            EnsureConnectionLocal();
            return new A_Vendeur(ChaineDeConnexion).AjouterVendeur(Nom_, Prenom_, Email_, Telephone_, Adresse_, Ville_, Pays_, Genre_);
        }

        public int ModifierVendeur(int IDVENDEUR_, string Nom_, string Prenom_, string Email_, string Telephone_, string Adresse_, string Ville_, string Pays_, string Genre_)
        {
            EnsureConnectionLocal();
            return new A_Vendeur(ChaineDeConnexion).ModifierVendeur(IDVENDEUR_, Nom_, Prenom_, Email_, Telephone_, Adresse_, Ville_, Pays_, Genre_);
        }

        public int SupprimerVendeur(int IDVENDEUR_)
        {
            EnsureConnectionLocal();
            return new A_Vendeur(ChaineDeConnexion).SupprimerVendeur(IDVENDEUR_);
        }

        public List<C_Vendeur> ListerVendeur()
        {
            EnsureConnectionLocal();
            return new A_Vendeur(ChaineDeConnexion).ListerVendeur();
        }

        public C_Vendeur RechercherVendeur(int IDVENDEUR_)
        {
            EnsureConnectionLocal();
            return new A_Vendeur(ChaineDeConnexion).RechercherVendeur(IDVENDEUR_);
        }
    }
}
