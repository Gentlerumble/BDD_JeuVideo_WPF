using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IJeuxService
    {
        List<C_jeuxvideos> ListerJeux();

        C_jeuxvideos? RechercherJeu(int idJeux);

        int AjouterJeu(string titre, int idConsole, int idGenre, DateTime dateSortie, decimal prix, int note, string pays);

        int ModifierJeu(int idJeux, string titre, int idConsole, int idGenre, DateTime dateSortie, decimal prix, int note, string pays);

        int SupprimerJeu(int idJeux);

        bool JeuEstDansAchats(int idJeux);
    }
}