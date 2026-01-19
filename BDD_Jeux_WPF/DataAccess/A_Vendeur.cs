using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Vendeur : A_BaseDeDonnee
    {
        public A_Vendeur() { }

        public A_Vendeur(string chConn) : base(chConn) { }

        public int AjouterVendeur(string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre)
        {
            int res = -1;
            using (var cmd = CreateCommand("AjouterVendeur"))
            {
                cmd.Parameters.Add("@IDVENDEUR", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PRENOM", (object)Prenom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EMAIL", (object)Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TELEPHONE", (object)Telephone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ADRESSE", (object)Adresse ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VILLE", (object)Ville ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PAYS", (object)Pays ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GENRE", (object)Genre ?? DBNull.Value);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDVENDEUR"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDVENDEUR"].Value);
            }
            return res;
        }

        public int ModifierVendeur(int IDVENDEUR, string Nom, string Prenom, string Email, string Telephone, string Adresse, string Ville, string Pays, string Genre)
        {
            int res = -1;
            using (var cmd = CreateCommand("ModifierVendeur"))
            {
                cmd.Parameters.AddWithValue("@IDVENDEUR", IDVENDEUR);
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PRENOM", (object)Prenom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ADRESSE", (object)Adresse ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EMAIL", (object)Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TELEPHONE", (object)Telephone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VILLE", (object)Ville ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PAYS", (object)Pays ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GENRE", (object)Genre ?? DBNull.Value);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public int SupprimerVendeur(int IDVENDEUR)
        {
            int res = -1;
            using (var cmd = CreateCommand("SupprimerVendeur"))
            {
                cmd.Parameters.AddWithValue("@IDVENDEUR", IDVENDEUR);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public List<C_Vendeur> ListerVendeur()
        {
            var res = new List<C_Vendeur>();
            using (var cmd = CreateCommand("ListerVendeur"))
            {
                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var vendeur = new C_Vendeur
                        {
                            IDVENDEUR = reader.GetInt32(reader.GetOrdinal("IDVENDEUR")),
                            NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty,
                            PRENOM = reader["PRENOM"] != DBNull.Value ? reader["PRENOM"].ToString() : string.Empty,
                            EMAIL = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : string.Empty,
                            TELEPHONE = reader["TELEPHONE"] != DBNull.Value ? reader["TELEPHONE"].ToString() : string.Empty,
                            ADRESSE = reader["ADRESSE"] != DBNull.Value ? reader["ADRESSE"].ToString() : string.Empty,
                            VILLE = reader["VILLE"] != DBNull.Value ? reader["VILLE"].ToString() : string.Empty,
                            PAYS = reader["PAYS"] != DBNull.Value ? reader["PAYS"].ToString() : string.Empty,
                            GENRE = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : string.Empty
                        };
                        res.Add(vendeur);
                    }
                }
            }
            return res;
        }

        public C_Vendeur RechercherVendeur(int IDVendeur)
        {
            var vendeur = new C_Vendeur();
            using (var cmd = CreateCommand("RechercherVendeur"))
            {
                cmd.Parameters.AddWithValue("@IDVENDEUR", IDVendeur);

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        vendeur.IDVENDEUR = reader.GetInt32(reader.GetOrdinal("IDVENDEUR"));
                        vendeur.NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty;
                        vendeur.PRENOM = reader["PRENOM"] != DBNull.Value ? reader["PRENOM"].ToString() : string.Empty;
                        vendeur.EMAIL = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : string.Empty;
                        vendeur.TELEPHONE = reader["TELEPHONE"] != DBNull.Value ? reader["TELEPHONE"].ToString() : string.Empty;
                        vendeur.ADRESSE = reader["ADRESSE"] != DBNull.Value ? reader["ADRESSE"].ToString() : string.Empty;
                        vendeur.VILLE = reader["VILLE"] != DBNull.Value ? reader["VILLE"].ToString() : string.Empty;
                        vendeur.PAYS = reader["PAYS"] != DBNull.Value ? reader["PAYS"].ToString() : string.Empty;
                        vendeur.GENRE = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : string.Empty;
                    }
                }
            }
            return vendeur;
        }
    }
}
