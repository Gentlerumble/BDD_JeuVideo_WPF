using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;
using BDD_Jeux_WPF.Models;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Achats : A_BaseDeDonnee
    {
        public A_Achats()
        {
        }

        public A_Achats(string chConn) : base(chConn)
        {
        }

        // Helper : obtient la chaîne de connexion fiable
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

            // fallback vers les settings de l'application
            return ConfigurationManager.ConnectionStrings["maConnexion"].ConnectionString;
        }

        public int AjouterAchat(int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("AjouterAchat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IDACHAT", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@IDJEUX", IDJeux);
                cmd.Parameters.AddWithValue("@IDVENDEUR", IDVendeur);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@DATEACHAT", DateAchat);

                conn.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDACHAT"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDACHAT"].Value);
            }

            return res;
        }

        public int ModifierAchat(int IDAchat, int IDJeux, int IDVendeur, decimal Prix, DateTime DateAchat)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("ModifierAchat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHAT", IDAchat);
                cmd.Parameters.AddWithValue("@IDJEUX", IDJeux);
                cmd.Parameters.AddWithValue("@IDVENDEUR", IDVendeur);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@DATEACHAT", DateAchat);

                conn.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public int SupprimerAchat(int IDAchat)
        {
            int res = -1;
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("SupprimerAchat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHAT", IDAchat);

                conn.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public List<C_Achats> ListerAchats()
        {
            var ltmp = new List<C_Achats>();
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("ListerAchats", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var achat = new C_Achats();
                        achat.IDACHAT = dr.GetInt32(dr.GetOrdinal("IDACHAT"));
                        achat.IDJEUX = dr.GetInt32(dr.GetOrdinal("IDJEUX"));
                        achat.IDVENDEUR = dr.GetInt32(dr.GetOrdinal("IDVENDEUR"));
                        achat.PRIX = dr.GetDecimal(dr.GetOrdinal("PRIX"));
                        achat.DATEACHAT = dr.GetDateTime(dr.GetOrdinal("DATEACHAT"));
                        ltmp.Add(achat);
                    }
                }
            }

            return ltmp;
        }

        public C_Achats RechercherAchat(int IDAchat)
        {
            var achat = new C_Achats();
            string cs = GetConnectionString();

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("RechercherAchat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDACHAT", IDAchat);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        achat.IDACHAT = dr.GetInt32(dr.GetOrdinal("IDACHAT"));
                        achat.IDJEUX = dr.GetInt32(dr.GetOrdinal("IDJEUX"));
                        achat.IDVENDEUR = dr.GetInt32(dr.GetOrdinal("IDVENDEUR"));
                        achat.PRIX = dr.GetDecimal(dr.GetOrdinal("PRIX"));
                        achat.DATEACHAT = dr.GetDateTime(dr.GetOrdinal("DATEACHAT"));
                    }
                }
            }

            return achat;
        }
    }
}
