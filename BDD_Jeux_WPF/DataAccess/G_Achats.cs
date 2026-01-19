using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class G_Achats : G_BaseDeDonnee
    {
        const string MsgErreur = "Chaîne de connexion non initialisée.";
        public G_Achats() { }

        public G_Achats(string chConn) : base(chConn) { }

        public int AjouterAchat(int IDJeux_, int IDVendeur_, decimal Prix_, DateTime DateAchat_)
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            return new A_Achats(ChaineDeConnexion).AjouterAchat(IDJeux_, IDVendeur_, Prix_, DateAchat_);
        }

        public int ModifierAchat(int IDAchat_, int IDJeux_, int IDVendeur_, decimal Prix_, DateTime DateAchat_)
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            return new A_Achats(ChaineDeConnexion).ModifierAchat(IDAchat_, IDJeux_, IDVendeur_, Prix_, DateAchat_);
        }

        public int SupprimerAchat(int IDAchat_)
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            return new A_Achats(ChaineDeConnexion).SupprimerAchat(IDAchat_);
        }

        public List<C_Achats> ListerAchats()
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            return new A_Achats(ChaineDeConnexion).ListerAchats();
        }

        public C_Achats RechercherAchat(int IDAchat_)
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            return new A_Achats(ChaineDeConnexion).RechercherAchat(IDAchat_);
        }
        // Ajout : wrapper attendu par Achat.xaml.cs
        public C_Achats SelectionnerUnAchat(int IDAchat_)
        {
            if (string.IsNullOrWhiteSpace(ChaineDeConnexion))
                throw new InvalidOperationException(MsgErreur);

            // Délègue à la méthode d'accès aux données existante
            return new A_Achats(ChaineDeConnexion).RechercherAchat(IDAchat_);
        }

    }
}
