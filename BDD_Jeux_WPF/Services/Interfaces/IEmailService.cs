using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> EnvoyerEmailAsync(string destinataire, string sujet, string corps, bool estHtml = true);


        Task<bool> EnvoyerTicketVenteAsync(string destinataire, TicketEmailInfo ticketInfo);

        bool EstConfigure();
    }

    public class TicketEmailInfo
    {
        public int IdVente { get; set; }
        public DateTime DateVente { get; set; }
        public string TitreJeu { get; set; } = string.Empty;
        public string NomAcheteur { get; set; } = string.Empty;
        public string PrenomAcheteur { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public string NomVendeur { get; set; } = string.Empty;
    }
}
