using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IStatistiqueService
    {
        StatistiquesCollection CalculerStatistiques();

        event EventHandler<StatistiquesCollection>? StatistiquesChanged;

        void RafraichirStatistiques();
    }

    public class StatistiquesCollection
    {
        // Statistiques des jeux
        public int NombreJeux { get; set; }
        public decimal ValeurTotaleCollection { get; set; }
        public decimal PrixMoyenJeu { get; set; }
        public double NoteMoyenne { get; set; }
        public string JeuLePlusCher { get; set; } = string.Empty;
        public string JeuMieuxNote { get; set; } = string.Empty;

        // Statistiques des transactions
        public int NombreAchats { get; set; }
        public decimal TotalAchats { get; set; }
        public int NombreVentes { get; set; }
        public decimal TotalVentes { get; set; }

        // Bénéfices
        public decimal Benefice { get; set; }
        public decimal BeneficeMoisEnCours { get; set; }
        public bool EstRentable => Benefice >= 0;

        // Statistiques des personnes
        public int NombreAcheteurs { get; set; }
        public int NombreVendeurs { get; set; }
        public string MeilleurAcheteur { get; set; } = string.Empty;
        public decimal MontantMeilleurAcheteur { get; set; }

        // Statistiques des consoles et genres
        public int NombreConsoles { get; set; }
        public int NombreGenres { get; set; }
        public string ConsolePopulaire { get; set; } = string.Empty;
        public string GenrePopulaire { get; set; } = string.Empty;

        // Horodatage
        public DateTime DerniereMAJ { get; set; } = DateTime.Now;
    }
}
