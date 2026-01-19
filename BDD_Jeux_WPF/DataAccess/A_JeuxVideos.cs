using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_JeuxVideos : A_BaseDeDonnee
    {
        public A_JeuxVideos() { }

        public A_JeuxVideos(string chConn) : base(chConn)
        {
        }

        public int AjouterJeux(string Titre, int IDConsole, int IDGenre, DateTime DateSortie, decimal Prix, int Note, string Pays)
        {
            int res = -1;

            using (var cmd = CreateCommand("AjouterJeux"))
            {
                cmd.Parameters.Add("@IDJEUX", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@TITRE", (object)Titre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDCONSOLE", IDConsole);
                cmd.Parameters.AddWithValue("@IDGENRE", IDGenre);
                cmd.Parameters.AddWithValue("@DATESORTIE", DateSortie);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@NOTE", Note);
                cmd.Parameters.AddWithValue("@PAYS", (object)Pays ?? DBNull.Value);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDJEUX"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDJEUX"].Value);
            }

            return res;
        }

        public int ModifierJeux(int IDJeux, string Titre, int IDConsole, int IDGenre, DateTime DateSortie, decimal Prix, int Note, string Pays)
        {
            int res = -1;

            using (var cmd = CreateCommand("ModifierJeux"))
            {
                cmd.Parameters.AddWithValue("@IDJEUX", IDJeux);
                cmd.Parameters.AddWithValue("@TITRE", (object)Titre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDCONSOLE", IDConsole);
                cmd.Parameters.AddWithValue("@IDGENRE", IDGenre);
                cmd.Parameters.AddWithValue("@DATESORTIE", DateSortie);
                cmd.Parameters.AddWithValue("@PRIX", Prix);
                cmd.Parameters.AddWithValue("@NOTE", Note);
                cmd.Parameters.AddWithValue("@PAYS", (object)Pays ?? DBNull.Value);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public int SupprimerJeux(int IDJeux)
        {
            int res = -1;

            using (var cmd = CreateCommand("SupprimerJeux"))
            {
                cmd.Parameters.AddWithValue("@IDJEUX", IDJeux);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public List<C_jeuxvideos> ListerJeux()
        {
            var liste = new List<C_jeuxvideos>();

            using (var cmd = CreateCommand("ListerJeux"))
            {
                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var jeux = new C_jeuxvideos
                        {
                            IDJEUX = reader.GetInt32(reader.GetOrdinal("IDJEUX")),
                            TITRE = reader["TITRE"] != DBNull.Value ? reader["TITRE"].ToString() : string.Empty,
                            CONSOLEID = reader["IDCONSOLE"] != DBNull.Value ? reader.GetInt32(reader.GetOrdinal("IDCONSOLE")) : 0,
                            GENREID = reader["IDGENRE"] != DBNull.Value ? reader.GetInt32(reader.GetOrdinal("IDGENRE")) : 0,
                            DATESORTIE = reader["DATESORTIE"] != DBNull.Value ? reader.GetDateTime(reader.GetOrdinal("DATESORTIE")) : DateTime.MinValue,
                            PRIX = reader["PRIX"] != DBNull.Value ? reader.GetDecimal(reader.GetOrdinal("PRIX")) : 0m,
                            NOTE = reader["NOTE"] != DBNull.Value ? reader.GetInt32(reader.GetOrdinal("NOTE")) : 0,
                            PAYS = reader["PAYS"] != DBNull.Value ? reader["PAYS"].ToString() : string.Empty
                        };
                        liste.Add(jeux);
                    }
                }
            }

            return liste;
        }

        public C_jeuxvideos SelectionnerUnJeu(int IDJeux)
        {
            C_jeuxvideos res = null;

            using (var cmd = CreateCommand("SelectionnerUnJeu"))
            {
                cmd.Parameters.AddWithValue("@IDJEUX", IDJeux);

                cmd.Connection.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        int id = dr["IDJEUX"] != DBNull.Value ? Convert.ToInt32(dr["IDJEUX"]) : 0;
                        string titre = dr["TITRE"] != DBNull.Value ? dr["TITRE"].ToString() : string.Empty;
                        int consoleId = dr["IDCONSOLE"] != DBNull.Value ? Convert.ToInt32(dr["IDCONSOLE"]) : 0;
                        int genreId = dr["IDGENRE"] != DBNull.Value ? Convert.ToInt32(dr["IDGENRE"]) : 0;
                        DateTime dateSortie = dr["DATESORTIE"] != DBNull.Value ? Convert.ToDateTime(dr["DATESORTIE"]) : DateTime.MinValue;
                        decimal prix = dr["PRIX"] != DBNull.Value ? Convert.ToDecimal(dr["PRIX"]) : 0m;
                        int note = dr["NOTE"] != DBNull.Value ? Convert.ToInt32(dr["NOTE"]) : 0;
                        string pays = dr["PAYS"] != DBNull.Value ? dr["PAYS"].ToString() : string.Empty;

                        res = new C_jeuxvideos(id, titre, consoleId, genreId, dateSortie, prix, note, pays);
                    }
                }
            }

            return res;
        }
    }
}
