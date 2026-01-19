using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDD_Jeux_WPF.Models;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IAchatsService
    {
        List<C_Achats> ListerAchats();

        C_Achats? RechercherAchat(int IDAchat);

        int AjouterAchat(int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat);

        int ModifierAchat(int IDAchat, int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat);

        int SupprimerAchat(int IDAchat);
    }
}
