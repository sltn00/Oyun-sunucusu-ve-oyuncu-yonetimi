using System.Data;
using Microsoft.Data.SqlClient;


namespace OyunSunucuYonetimi
{
    public class SifreIslemleri
    {
        public static string HashOlustur(string sifre)
        {
            return BCrypt.Net.BCrypt.HashPassword(sifre);
        }

        public static bool SifreKontrol(string sifre, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(sifre, hash);
        }

        public static void MevcutSifreleriHashle()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = "SELECT Oyuncu_id, Sifre FROM Oyuncu";

                DataTable tablo = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti))
                {
                    adapter.Fill(tablo);
                }

                foreach (DataRow satir in tablo.Rows)
                {
                    string sifre = satir["Sifre"].ToString();

                    if (!sifre.StartsWith("$2"))
                    {
                        string hash = HashOlustur(sifre);

                        string guncelle =
                            "UPDATE Oyuncu SET Sifre = @sifre WHERE Oyuncu_id = @id";

                        using (SqlCommand komut = new SqlCommand(guncelle, baglanti))
                        {
                            komut.Parameters.AddWithValue("@sifre", hash);
                            komut.Parameters.AddWithValue("@id", satir["Oyuncu_id"]);
                            komut.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
