using BDD_Jeux_WPF.Models;
using System.Collections.Generic;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IGenreService
    {
        List<C_genre> ListerGenres();

        C_genre? RechercherGenre(int idGenre);

        int AjouterGenre(string nom);

        int ModifierGenre(int idGenre, string nom);

        int SupprimerGenre(int idGenre);
    }
}