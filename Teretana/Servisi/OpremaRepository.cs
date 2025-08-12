using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teretana.Servisi
{
    public class OpremaRepository : IOpremaRepository
    {
        private readonly string _connString;

        public OpremaRepository(string connString)
        {
            _connString = connString;
        }

        public bool Dodaj(string naziv, string opis, string maxTezina, DateTime datum, string kolicina, string lokacija)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            {
                string query = @"INSERT INTO [Oprema](NazivO, Opis, MaxTezina, DatumNabavke, Kolicina, IDLokacije) 
                             VALUES(@naziv, @opis, @max, @datum, @kolicina, @lokacija)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@naziv", naziv);
                cmd.Parameters.AddWithValue("@opis", opis);
                cmd.Parameters.AddWithValue("@max", maxTezina);
                cmd.Parameters.AddWithValue("@datum", datum);
                cmd.Parameters.AddWithValue("@kolicina", kolicina);
                cmd.Parameters.AddWithValue("@lokacija", lokacija);

                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Obrisi(string id)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM [Oprema] WHERE IdOpreme = @ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Izmeni(string id, string naziv, string opis, string maxTezina, DateTime datum, string kolicina, string lokacija)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE [Oprema] SET 
                NazivO = @naziv, Opis = @opis, MaxTezina = @max, DatumNabavke = @datum, 
                Kolicina = @kolicina, IDLokacije = @lokacija WHERE IdOpreme = @ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@naziv", naziv);
                cmd.Parameters.AddWithValue("@opis", opis);
                cmd.Parameters.AddWithValue("@max", maxTezina);
                cmd.Parameters.AddWithValue("@datum", datum);
                cmd.Parameters.AddWithValue("@kolicina", kolicina);
                cmd.Parameters.AddWithValue("@lokacija", lokacija);

                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public DataTable VratiSve()
        {
            using (SqlConnection con = new SqlConnection(_connString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM [Oprema]", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("Oprema");
                da.Fill(dt);
                return dt;
            }
        }

        public string DobaviPoslednjiId()
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = con.CreateCommand())
            {
                // Pretpostavka: IdOpreme je numeričko polje / inkrementalno
                cmd.CommandText = "SELECT TOP 1 IdOpreme FROM [Oprema] ORDER BY IdOpreme DESC";
                con.Open();
                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

    }

}
