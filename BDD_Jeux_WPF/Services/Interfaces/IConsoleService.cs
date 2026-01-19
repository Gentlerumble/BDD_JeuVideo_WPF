using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDD_Jeux_WPF.Models;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IConsoleService
    {

        List<C_console> ListerConsoles();

        C_console? RechercherConsole(int idConsole);

        int AjouterConsole(string nom, string constructeur, DateTime dateSortie);

        int ModifierConsole(int idConsole, string nom, string constructeur, DateTime dateSortie);

        int SupprimerConsole(int idConsole);
    }
}
