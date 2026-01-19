using BDD_Jeux_WPF.Models;
using System.Collections.Generic;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IVendeurService
    {
        List<C_Vendeur> ListerVendeurs();

        C_Vendeur? RechercherVendeur(int idVendeur);

        int AjouterVendeur(string nom, string prenom, string email, string telephone,
                          string adresse, string ville, string pays, string genre);

        int ModifierVendeur(int idVendeur, string nom, string prenom, string email,
                           string telephone, string adresse, string ville, string pays, string genre);

        int SupprimerVendeur(int idVendeur);
    }
}