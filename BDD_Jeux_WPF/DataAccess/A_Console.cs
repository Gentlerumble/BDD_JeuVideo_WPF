using BDD_Jeux_WPF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.DataAccess
{
    internal class A_Console : A_BaseDeDonnee
    {
        public A_Console()
        {
        }

        public A_Console(string chConn) : base(chConn)
        {
        }

        public int AjouterConsole(string Nom, string Constructeur, DateTime DateSortie)
        {
            int res = -1;

            using (var cmd = CreateCommand("AjouterConsole"))
            {
                cmd.Parameters.Add("@IDCONSOLE", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CONSTRUCTEUR", (object)Constructeur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DATESORTIE", DateSortie);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@IDCONSOLE"].Value != DBNull.Value)
                    res = Convert.ToInt32(cmd.Parameters["@IDCONSOLE"].Value);
            }

            return res;
        }

        public int ModifierConsole(int IDCONSOLE, string Nom, string Constructeur, DateTime DateSortie)
        {
            int res = -1;

            using (var cmd = CreateCommand("ModifierConsole"))
            {
                cmd.Parameters.AddWithValue("@IDCONSOLE", IDCONSOLE);
                cmd.Parameters.AddWithValue("@NOM", (object)Nom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CONSTRUCTEUR", (object)Constructeur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DATESORTIE", DateSortie);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public int SupprimerConsole(int IDCONSOLE)
        {
            int res = -1;

            using (var cmd = CreateCommand("SupprimerConsole"))
            {
                cmd.Parameters.AddWithValue("@IDCONSOLE", IDCONSOLE);

                cmd.Connection.Open();
                res = cmd.ExecuteNonQuery();
            }

            return res;
        }

        public List<C_console> ListerConsole()
        {
            var consoles = new List<C_console>();

            using (var cmd = CreateCommand("ListerConsole"))
            {
                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var console = new C_console
                        {
                            IDCONSOLE = reader.GetInt32(reader.GetOrdinal("IDCONSOLE")),
                            NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty,
                            CONSTRUCTEUR = reader["CONSTRUCTEUR"] != DBNull.Value ? reader["CONSTRUCTEUR"].ToString() : string.Empty,
                            DATESORTIE = reader["DATESORTIE"] != DBNull.Value ? reader.GetDateTime(reader.GetOrdinal("DATESORTIE")) : DateTime.MinValue
                        };
                        consoles.Add(console);
                    }
                }
            }

            return consoles;
        }

        public C_console RechercherConsole(int IDConsole)
        {
            var console = new C_console();

            using (var cmd = CreateCommand("RechercherConsole"))
            {
                cmd.Parameters.AddWithValue("@IDCONSOLE", IDConsole);

                cmd.Connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        console.IDCONSOLE = reader.GetInt32(reader.GetOrdinal("IDCONSOLE"));
                        console.NOM = reader["NOM"] != DBNull.Value ? reader["NOM"].ToString() : string.Empty;
                        console.CONSTRUCTEUR = reader["CONSTRUCTEUR"] != DBNull.Value ? reader["CONSTRUCTEUR"].ToString() : string.Empty;
                        console.DATESORTIE = reader["DATESORTIE"] != DBNull.Value ? reader.GetDateTime(reader.GetOrdinal("DATESORTIE")) : DateTime.MinValue;
                    }
                }
            }

            return console;
        }
    }
}
