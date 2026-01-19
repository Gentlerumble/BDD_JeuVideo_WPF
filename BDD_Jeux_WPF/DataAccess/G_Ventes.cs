using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Ventes : G_BaseDeDonnee
    {
        public G_Ventes() { }

        public G_Ventes(string chConn) : base(chConn) { }

        public int AjouterVente(string Jeux_, int IDAcheteur_, decimal Prix_, DateTime DateVENTE_)
        {
            EnsureConnection();
            return new A_Ventes(ChaineDeConnexion).AjouterVente(Jeux_, IDAcheteur_, Prix_, DateVENTE_);
        }

        public int ModifierVente(int IDVente_, string Jeux_, int IDAcheteur_, decimal Prix_, DateTime DateVente_)
        {
            EnsureConnection();
            return new A_Ventes(ChaineDeConnexion).ModifierVente(IDVente_, Jeux_, IDAcheteur_, Prix_, DateVente_);
        }

        public int SupprimerVente(int IDVente_)
        {
            EnsureConnection();
            return new A_Ventes(ChaineDeConnexion).SupprimerVente(IDVente_);
        }

        public List<C_Ventes> ListerVentes()
        {
            EnsureConnection();
            return new A_Ventes(ChaineDeConnexion).ListerVentes();
        }

        public C_Ventes RechercherVente(int IDVente_)
        {
            EnsureConnection();
            return new A_Ventes(ChaineDeConnexion).RechercherVente(IDVente_);
        }
    }
}
