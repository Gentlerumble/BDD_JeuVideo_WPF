using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDD_Jeux_WPF.Models;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IAcheteurService
    {
        List<C_Acheteur> ListerAcheteurs();

        C_Acheteur? RechercherAcheteur(int IDAcheteur);

        int AjouterAcheteur(string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre);


        int ModifierAcheteur(int IDAcheteur, string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre);

        int SupprimerAcheteur(int IDAcheteur);
    }
}
