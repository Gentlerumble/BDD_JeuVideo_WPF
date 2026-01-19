using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.Data.SqlClient;
using BDD_Jeux_WPF.Models;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Acheteur : A_BaseDeDonnee
    {
        public A_Acheteur()
        {
        }

        public A_Acheteur(string chConn) : base(chConn)
        {
        }

        // Récupère une chaîne de connexion fiable (fallback vers Settings si nécessaire)
        private string GetConnectionString()
        {
            try
            {
                if (_Connexion != null && !string.IsNullOrWhiteSpace(_Connexion.ConnectionString))
                    return _Connexion.ConnectionString;
            }
            catch
            {
                // ignore et fallback
            }

            return ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public int AjouterAcheteur(string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("AjouterAcheteur", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IDACHETEUR", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@NOM", Nom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PRENOM", Prenom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EMAIL", Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TELEPHONE", Telephone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ADRESSE", Adresse ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@VILLE", Ville ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PAYS", Pays ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GENRE", Genre ?? (object)DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDACHETEUR"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDACHETEUR"].Value);
            }

            return res;
        }

        public int ModifierAcheteur(int IDACHETEUR, string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("ModifierAcheteur", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHETEUR", IDACHETEUR);
                cmd.Parameters.AddWithValue("@NOM", Nom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PRENOM", Prenom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ADRESSE", Adresse ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EMAIL", Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TELEPHONE", Telephone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@VILLE", Ville ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PAYS", Pays ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GENRE", Genre ?? (object)DBNull.Value);

                conn.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public int SupprimerAcheteur(int IDACHETEUR)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("SupprimerAcheteur", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHETEUR", IDACHETEUR);

                conn.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public List<C_Acheteur> ListerAcheteur()
        {
            var listeAcheteur = new List<C_Acheteur>();
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("ListerAcheteur", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var acheteur = new C_Acheteur();
                        acheteur.IDACHETEUR = reader.GetInt32(reader.GetOrdinal("IDACHETEUR"));
                        acheteur.NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty;
                        acheteur.PRENOM = reader["PRENOM"] != DBNull.Value ? reader["PRENOM"].ToString() : string.Empty;
                        acheteur.EMAIL = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : string.Empty;
                        acheteur.TELEPHONE = reader["TELEPHONE"] != DBNull.Value ? reader["TELEPHONE"].ToString() : string.Empty;
                        acheteur.ADRESSE = reader["ADRESSE"] != DBNull.Value ? reader["ADRESSE"].ToString() : string.Empty;
                        acheteur.VILLE = reader["VILLE"] != DBNull.Value ? reader["VILLE"].ToString() : string.Empty;
                        acheteur.PAYS = reader["PAYS"] != DBNull.Value ? reader["PAYS"].ToString() : string.Empty;
                        acheteur.GENRE = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : string.Empty;
                        listeAcheteur.Add(acheteur);
                    }
                }
            }

            return listeAcheteur;
        }

        public C_Acheteur RechercherAcheteur(int IDAcheteur)
        {
            var acheteur = new C_Acheteur();
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("RechercherAcheteur", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHETEUR", IDAcheteur);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        acheteur.IDACHETEUR = reader.GetInt32(reader.GetOrdinal("IDACHETEUR"));
                        acheteur.NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty;
                        acheteur.PRENOM = reader["PRENOM"] != DBNull.Value ? reader["PRENOM"].ToString() : string.Empty;
                        acheteur.EMAIL = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : string.Empty;
                        acheteur.TELEPHONE = reader["TELEPHONE"] != DBNull.Value ? reader["TELEPHONE"].ToString() : string.Empty;
                        acheteur.ADRESSE = reader["ADRESSE"] != DBNull.Value ? reader["ADRESSE"].ToString() : string.Empty;
                        acheteur.VILLE = reader["VILLE"] != DBNull.Value ? reader["VILLE"].ToString() : string.Empty;
                        acheteur.PAYS = reader["PAYS"] != DBNull.Value ? reader["PAYS"].ToString() : string.Empty;
                        acheteur.GENRE = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : string.Empty;
                    }
                }
            }

            return acheteur;
        }
    }
}
