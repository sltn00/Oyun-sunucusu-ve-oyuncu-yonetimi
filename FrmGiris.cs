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
    public partial class FrnGiris : Form
    {
        public FrnGiris()
        {
            InitializeComponent();
            lblbaslik.Parent = picsunucu;
            lblbaslik.BackColor = Color.Transparent;
            lblbaslik.BringToFront();
            lblbaslik.Text = "OYUN SUNUCUSU\nYÖNETİMİ";
            lblbaslik.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblbaslik.ForeColor = Color.FromArgb(240, 248, 255); // Yumuşak buz beyazı
            lblbaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblbaslik.Size = new Size(picsunucu.Width - 40, 100);
            lblbaslik.Location = new Point(20, (picsunucu.Height - lblbaslik.Height) / 2);
            txtSifre.UseSystemPasswordChar = true; txtSifre.UseSystemPasswordChar = false;
            txtSifre.PasswordChar = '*';
            YuvarlakKose(btnGiris, 25);
           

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

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = "SELECT Sifre FROM Oyuncu WHERE Kullanici_adi = @kullaniciAdi";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);

                        object sonuc = komut.ExecuteScalar();

                        if (sonuc != null)
                        {
                            string hash = sonuc.ToString();

                            if (SifreIslemleri.SifreKontrol(sifre, hash))
                            {
                                this.Hide();

                                using (FrmAnaMenu anaMenu = new FrmAnaMenu())
                                {
                                    anaMenu.ShowDialog();
                                }

                                this.Show();
                            }
                            else
                            {
                                MessageBox.Show("Şifre hatalı!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı bulunamadı!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void lblKullaniciAdi_Click(object sender, EventArgs e)
        {

        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
          
        }

        private void txtKullaniciAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblkayitol_Click(object sender, EventArgs e)
        {
            using (FrmKayit kayitFormu = new FrmKayit())
            {
                kayitFormu.ShowDialog();
            }
        }

        private void picsunucu_Click(object sender, EventArgs e)
        {

        }

        private void FrnGiris_Load(object sender, EventArgs e)
        {

        }
    }
}
