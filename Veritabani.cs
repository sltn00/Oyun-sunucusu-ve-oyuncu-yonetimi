using Microsoft.Data.SqlClient;

namespace OyunSunucuYonetimi
{
    public class Veritabani
    {
        private static string baglantiAdresi =
            "Server=localhost;" +
            "Database=Oyun_sunucu_ve_oyuncu_yonetimi;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection BaglantiAc()
        {
            SqlConnection baglanti = new SqlConnection(baglantiAdresi);
            baglanti.Open();
            return baglanti;
        }
    }
}