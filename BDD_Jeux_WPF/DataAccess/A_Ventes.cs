using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Ventes : A_BaseDeDonnee
    {
        public A_Ventes() { }

        public A_Ventes(string chConn) : base(chConn) { }

        public int AjouterVente(string Jeux, int IDAcheteur, decimal Prix, DateTime DateVente)
        {
            int res = -1;
            using (var cmd = CreateCommand("AjouterVente"))
            {
                cmd.Parameters.Add("@IDVENTE", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@JEUX", (object)Jeux ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDACHETEUR", IDAcheteur);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@DATEVENTE", DateVente);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDVENTE"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDVENTE"].Value);
            }
            return res;
        }

        public int ModifierVente(int IDVente, string Jeux, int IDAcheteur, decimal Prix, DateTime DateVente)
        {
            int res = -1;
            using (var cmd = CreateCommand("ModifierVente"))
            {
                cmd.Parameters.AddWithValue("@IDVENTE", IDVente);
                cmd.Parameters.AddWithValue("@JEUX", (object)Jeux ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDACHETEUR", IDAcheteur);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@DATEVENTE", DateVente);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public int SupprimerVente(int IDVente)
        {
            int res = -1;
            using (var cmd = CreateCommand("SupprimerVente"))
            {
                cmd.Parameters.AddWithValue("@IDVENTE", IDVente);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public List<C_Ventes> ListerVentes()
        {
            var ltmp = new List<C_Ventes>();
            using (var cmd = CreateCommand("ListerVente")) // nom d'origine conservé
            {
                cmd.Connection.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var vente = new C_Ventes
                        {
                            IDVENTE = dr.GetInt32(dr.GetOrdinal("IDVENTE")),
                            JEUX = dr["JEUX"] != DBNull.Value ? dr["JEUX"].ToString() : string.Empty,
                            IDACHETEUR = dr["IDACHETEUR"] != DBNull.Value ? dr.GetInt32(dr.GetOrdinal("IDACHETEUR")) : 0,
                            PRIX = dr["PRIX"] != DBNull.Value ? dr.GetDecimal(dr.GetOrdinal("PRIX")) : 0m,
                            DATEVENTE = dr["DATEVENTE"] != DBNull.Value ? dr.GetDateTime(dr.GetOrdinal("DATEVENTE")) : DateTime.MinValue
                        };
                        ltmp.Add(vente);
                    }
                }
            }
            return ltmp;
        }

        public C_Ventes RechercherVente(int IDVente)
        {
            C_Ventes vente = null;
            using (var cmd = CreateCommand("RechercherVente"))
            {
                cmd.Parameters.AddWithValue("@IDVENTE", IDVente);

                cmd.Connection.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        vente = new C_Ventes
                        {
                            IDVENTE = dr["IDVENTE"] != DBNull.Value ? dr.GetInt32(dr.GetOrdinal("IDVENTE")) : 0,
                            JEUX = dr["JEUX"] != DBNull.Value ? dr["JEUX"].ToString() : string.Empty,
                            IDACHETEUR = dr["IDACHETEUR"] != DBNull.Value ? dr.GetInt32(dr.GetOrdinal("IDACHETEUR")) : 0,
                            PRIX = dr["PRIX"] != DBNull.Value ? dr.GetDecimal(dr.GetOrdinal("PRIX")) : 0m,
                            DATEVENTE = dr["DATEVENTE"] != DBNull.Value ? dr.GetDateTime(dr.GetOrdinal("DATEVENTE")) : DateTime.MinValue
                        };
                    }
                }
            }
            return vente;
        }
    }
}
