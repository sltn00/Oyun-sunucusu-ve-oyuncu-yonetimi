using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OyunSunucusuYonetimi
{
    public partial class FrmKayit : Form
    {
        public FrmKayit()
        {
            InitializeComponent();
            YuvarlakKose(btnKaydet, 20);
        }

        private void YuvarlakKose(Control kontrol, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(kontrol.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(kontrol.Width - radius,
                kontrol.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, kontrol.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();
            kontrol.Region = new Region(path);
        }

        private void lblBalik_Click(object sender, EventArgs e)
        {

        }

        private void lblSifre_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (kullaniciAdi == "" || email == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler eşleşmiyor!");
                return;
            }

            if (sifre.Length < 8)
            {
                MessageBox.Show("Şifre en az 8 karakter olmalıdır.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string kontrol = "SELECT COUNT(*) FROM Oyuncu WHERE Kullanici_adi = @kadi OR Email = @email";

                    using (SqlCommand komut = new SqlCommand(kontrol, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        komut.Parameters.AddWithValue("@email", email);

                        int sayi = (int)komut.ExecuteScalar();

                        if (sayi > 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı veya e-posta zaten kayıtlı.");
                            return;
                        }
                    }

                    string hash = SifreIslemleri.HashOlustur(sifre);

                    string ekle = @"INSERT INTO Oyuncu
                        (Kullanici_adi, Email, Sifre, ELO_puani, Seviye)
                        VALUES
                        (@kadi, @email, @sifre, 1000, 1)";

                    using (SqlCommand komut = new SqlCommand(ekle, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        komut.Parameters.AddWithValue("@email", email);
                        komut.Parameters.AddWithValue("@sifre", hash);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {

        }
    }
}
