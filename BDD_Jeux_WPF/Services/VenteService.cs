using BDD_Jeux_WPF.DataAccess;
using BDD_Jeux_WPF.Models;
using BDD_Jeux_WPF.Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace BDD_Jeux_WPF.Services
{
    public class VenteService : IVenteService
    {
        private readonly string _connectionString;

        public VenteService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public VenteService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La chaîne de connexion ne peut pas être vide.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<C_Ventes> ListerVentes()
        {
            return new G_Ventes(_connectionString).ListerVentes();
        }

        public C_Ventes? RechercherVente(int idVente)
        {
            var vente = new G_Ventes(_connectionString).RechercherVente(idVente);
            // Retourne null si la vente n'existe pas (IDVENTE == 0)
            return vente?.IDVENTE > 0 ? vente : null;
        }

        public int AjouterVente(string jeux, int idAcheteur, decimal prix, DateTime dateVente)
        {
            return new G_Ventes(_connectionString).AjouterVente(jeux, idAcheteur, prix, dateVente);
        }

        public int ModifierVente(int idVente, string jeux, int idAcheteur, decimal prix, DateTime dateVente)
        {
            return new G_Ventes(_connectionString).ModifierVente(idVente, jeux, idAcheteur, prix, dateVente);
        }

        public int SupprimerVente(int idVente)
        {
            return new G_Ventes(_connectionString).SupprimerVente(idVente);
        }

        public TicketVenteInfo? ObtenirTicketVente(int idVente)
        {
            try
            {
                using (var connexion = new SqlConnection(_connectionString))
                using (var commande = new SqlCommand("ObtenirTicketVente", connexion))
                {
                    commande.CommandType = CommandType.StoredProcedure;
                    commande.Parameters.AddWithValue("@IDVENTE", idVente);

                    connexion.Open();
                    using (var reader = commande.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TicketVenteInfo
                            {
                                IdVente = reader["IDVENTE"] != DBNull.Value ? Convert.ToInt32(reader["IDVENTE"]) : 0,
                                DateVente = reader["DATEVENTE"] != DBNull.Value ? Convert.ToDateTime(reader["DATEVENTE"]) : DateTime.MinValue,
                                Jeux = reader["JEUX"]?.ToString() ?? string.Empty,
                                NomAcheteur = reader["NOM_ACHETEUR"]?.ToString() ?? string.Empty,
                                PrenomAcheteur = reader["PRENOM_ACHETEUR"]?.ToString() ?? string.Empty,
                                Prix = reader["PRIX"] != DBNull.Value ? Convert.ToDecimal(reader["PRIX"]) : 0m
                            };
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Si la procédure stockée n'existe pas ou erreur, retourner null
                return null;
            }

            return null;
        }
    }
}