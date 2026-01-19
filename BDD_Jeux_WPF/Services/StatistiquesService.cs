using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Services
{
    public class StatistiquesService : IStatistiqueService
    {
        private readonly string _connectionString;

        public event EventHandler<StatistiquesCollection>? StatistiquesChanged;

        public StatistiquesService()
        {
            var cs = ConfigurationManager.ConnectionStrings["maConnexion"];
            _connectionString = cs?.ConnectionString ?? string.Empty;
        }

        public StatistiquesService(string connectionString)
        {
            _connectionString = connectionString ?? string.Empty;
        }

        public StatistiquesCollection CalculerStatistiques()
        {
            var stats = new StatistiquesCollection();

            if (string.IsNullOrEmpty(_connectionString))
            {
                return stats;
            }

            try
            {
                // Charger les données
                var jeux = new G_JeuxVideos(_connectionString).ListerJeux();
                var achats = new G_Achats(_connectionString).ListerAchats();
                var ventes = new G_Ventes(_connectionString).ListerVentes();
                var acheteurs = new G_Acheteur(_connectionString).ListerAcheteur();
                var vendeurs = new G_Vendeur(_connectionString).ListerVendeur();
                var consoles = new G_Console(_connectionString).ListerConsole();
                var genres = new G_Genre(_connectionString).ListerGenre();

                // === STATISTIQUES DES JEUX ===
                stats.NombreJeux = jeux.Count;

                if (jeux.Count > 0)
                {
                    stats.ValeurTotaleCollection = jeux.Sum(j => j.PRIX);
                    stats.PrixMoyenJeu = jeux.Average(j => j.PRIX);
                    stats.NoteMoyenne = jeux.Average(j => j.NOTE);

                    var jeuPlusCher = jeux.OrderByDescending(j => j.PRIX).FirstOrDefault();
                    stats.JeuLePlusCher = jeuPlusCher?.TITRE ?? "N/A";

                    var jeuMieuxNote = jeux.OrderByDescending(j => j.NOTE).FirstOrDefault();
                    stats.JeuMieuxNote = jeuMieuxNote != null ? $"{jeuMieuxNote.TITRE} ({jeuMieuxNote.NOTE}/10)" : "N/A";
                }

                // === STATISTIQUES DES TRANSACTIONS ===
                stats.NombreAchats = achats.Count;
                stats.TotalAchats = achats.Sum(a => a.PRIX);

                stats.NombreVentes = ventes.Count;
                stats.TotalVentes = ventes.Sum(v => v.PRIX);

                // === BÉNÉFICES ===
                stats.Benefice = stats.TotalVentes - stats.TotalAchats;

                // Bénéfice du mois en cours
                var debutMois = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var ventesMois = ventes.Where(v => v.DATEVENTE >= debutMois).Sum(v => v.PRIX);
                var achatsMois = achats.Where(a => a.DATEACHAT >= debutMois).Sum(a => a.PRIX);
                stats.BeneficeMoisEnCours = ventesMois - achatsMois;

                // === STATISTIQUES DES PERSONNES ===
                stats.NombreAcheteurs = acheteurs.Count;
                stats.NombreVendeurs = vendeurs.Count;

                // Meilleur acheteur (celui qui a dépensé le plus)
                if (ventes.Count > 0 && acheteurs.Count > 0)
                {
                    var ventesParAcheteur = ventes
                        .GroupBy(v => v.IDACHETEUR)
                        .Select(g => new { IdAcheteur = g.Key, Total = g.Sum(v => v.PRIX) })
                        .OrderByDescending(x => x.Total)
                        .FirstOrDefault();

                    if (ventesParAcheteur != null)
                    {
                        var meilleurAcheteur = acheteurs.FirstOrDefault(a => a.IDACHETEUR == ventesParAcheteur.IdAcheteur);
                        if (meilleurAcheteur != null)
                        {
                            stats.MeilleurAcheteur = $"{meilleurAcheteur.PRENOM} {meilleurAcheteur.NOM}";
                            stats.MontantMeilleurAcheteur = ventesParAcheteur.Total;
                        }
                    }
                }

                // === STATISTIQUES DES CONSOLES ET GENRES ===

                stats.NombreConsoles = consoles.Count;
                stats.NombreGenres = genres.Count;

                // Console la plus populaire
                if (jeux.Count > 0 && consoles.Count > 0)
                {
                    var consolePopulaireId = jeux
                        .GroupBy(j => j.CONSOLEID)
                        .OrderByDescending(g => g.Count())
                        .FirstOrDefault()?.Key ?? 0;

                    var consolePopulaire = consoles.FirstOrDefault(c => c.IDCONSOLE == consolePopulaireId);
                    stats.ConsolePopulaire = consolePopulaire?.NOM ?? "N/A";
                }

                // Genre le plus populaire
                if (jeux.Count > 0 && genres.Count > 0)
                {
                    var genrePopulaireId = jeux
                        .GroupBy(j => j.GENREID)
                        .OrderByDescending(g => g.Count())
                        .FirstOrDefault()?.Key ?? 0;

                    var genrePopulaire = genres.FirstOrDefault(g => g.IDGENRE == genrePopulaireId);
                    stats.GenrePopulaire = genrePopulaire?.NOM ?? "N/A";
                }

                stats.DerniereMAJ = DateTime.Now;
            }
            catch (Exception)
            {
                // En cas d'erreur, retourner des statistiques vides
            }

            return stats;
        }

        public void RafraichirStatistiques()
        {
            var stats = CalculerStatistiques();
            StatistiquesChanged?.Invoke(this, stats);
        }
    }
}
