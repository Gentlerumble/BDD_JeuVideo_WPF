using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IVenteService
    {
        List<C_Ventes> ListerVentes();

        C_Ventes? RechercherVente(int idVente);

        int AjouterVente(string jeux, int idAcheteur, decimal prix, DateTime dateVente);

        int ModifierVente(int idVente, string jeux, int idAcheteur, decimal prix, DateTime dateVente);

        int SupprimerVente(int idVente);

        TicketVenteInfo? ObtenirTicketVente(int idVente);
    }

    public class TicketVenteInfo
    {
        public int IdVente { get; set; }
        public DateTime DateVente { get; set; }
        public string Jeux { get; set; } = string.Empty;
        public string NomAcheteur { get; set; } = string.Empty;
        public string PrenomAcheteur { get; set; } = string.Empty;
        public decimal Prix { get; set; }
    }
}