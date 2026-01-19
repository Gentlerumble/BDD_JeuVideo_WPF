using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Genre : A_BaseDeDonnee
    {
        public A_Genre() { }

        public A_Genre(string chConn) : base(chConn) { }

        public int AjouterGenre(string Nom)
        {
            int res = -1;
            using (var cmd = CreateCommand("AjouterGenre"))
            {
                cmd.Parameters.Add("@IDGENRE", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDGENRE"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDGENRE"].Value);
            }
            return res;
        }

        public int ModifierGenre(int IDGenre, string Nom)
        {
            int res = -1;
            using (var cmd = CreateCommand("ModifierGenre"))
            {
                cmd.Parameters.AddWithValue("@IDGENRE", IDGenre);
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public int SupprimerGenre(int IDGenre)
        {
            int res = -1;
            using (var cmd = CreateCommand("SupprimerGenre"))
            {
                cmd.Parameters.AddWithValue("@IDGENRE", IDGenre);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }
            return res;
        }

        public List<C_genre> ListerGenre()
        {
            var liste = new List<C_genre>();
            using (var cmd = CreateCommand("ListerGenre"))
            {
                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var genre = new C_genre
                        {
                            IDGENRE = reader.GetInt32(reader.GetOrdinal("IDGENRE")),
                            NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty
                        };
                        liste.Add(genre);
                    }
                }
            }
            return liste;
        }

        public C_genre RechercherGenre(int IDGenre)
        {
            var genre = new C_genre();
            using (var cmd = CreateCommand("RechercherGenre"))
            {
                cmd.Parameters.AddWithValue("@IDGENRE", IDGenre);

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        genre.IDGENRE = reader.GetInt32(reader.GetOrdinal("IDGENRE"));
                        genre.NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty;
                    }
                }
            }
            return genre;
        }
    }
}
