
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace OyunSunucuYonetimi
{
    public partial class FrmOyuncuEkle : Form
    {
        TextBox txtKullaniciAdi;
        TextBox txtEmail;
        TextBox txtSifre;
        TextBox txtSeviye;
        TextBox txtELO;

        public FrmOyuncuEkle()
        {
            
            TasarimOlustur();
        }
        private void FrmOyuncuEkle_Load(object sender, EventArgs e)
        {
        }

        private void TasarimOlustur()
        {
            Text = "Oyuncu Ekle";
            ClientSize = new Size(600, 690);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 22, 32);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label baslik = new Label();
            baslik.Text = "YENİ OYUNCU EKLE";
            baslik.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.TextAlign = ContentAlignment.MiddleCenter;
            baslik.Location = new Point(50, 30);
            baslik.Size = new Size(500, 55);
            Controls.Add(baslik);

            txtKullaniciAdi = KutuOlustur("Kullanıcı Adı", 120);
            txtEmail = KutuOlustur("E-posta", 210);
            txtSifre = KutuOlustur("Şifre", 300);
            txtSifre.UseSystemPasswordChar = true;

            txtSeviye = KutuOlustur("Seviye", 390);
            txtELO = KutuOlustur("ELO Puanı", 480);

            Button btnKaydet = new Button();
            btnKaydet.Text = "OYUNCUYU EKLE";
            btnKaydet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.BackColor = Color.FromArgb(40, 105, 210);
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Location = new Point(90, 570);
            btnKaydet.Size = new Size(420, 48);
            btnKaydet.Cursor = Cursors.Hand;
            YuvarlakKose(btnKaydet, 15);
            btnKaydet.Click += BtnKaydet_Click;
            Controls.Add(btnKaydet);

            Button btnIptal = new Button();
            btnIptal.Text = "İPTAL";
            btnIptal.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnIptal.ForeColor = Color.White;
            btnIptal.BackColor = Color.FromArgb(55, 62, 76);
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Location = new Point(90, 630);
            btnIptal.Size = new Size(420, 40);
            btnIptal.Click += (s, e) => Close();
            YuvarlakKose(btnIptal, 12);
            Controls.Add(btnIptal);
        }

        private TextBox KutuOlustur(string etiket, int y)
        {
            Label lbl = new Label();
            lbl.Text = etiket;
            lbl.ForeColor = Color.FromArgb(220, 225, 235);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.Location = new Point(90, y);
            lbl.Size = new Size(420, 22);
            Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.Font = new Font("Segoe UI", 12);
            txt.Location = new Point(90, y + 27);
            txt.Size = new Size(420, 35);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            Controls.Add(txt);

            return txt;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text;
            string seviyeMetin = txtSeviye.Text.Trim();
            string eloMetin = txtELO.Text.Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(seviyeMetin) ||
                string.IsNullOrWhiteSpace(eloMetin))
            {
                MessageBox.Show("Lütfen bütün alanları doldurun.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }

            int seviye;
            int elo;

            if (!int.TryParse(seviyeMetin, out seviye) || seviye < 1)
            {
                MessageBox.Show("Seviye 1 veya daha büyük bir sayı olmalıdır.");
                return;
            }

            if (!int.TryParse(eloMetin, out elo) || elo < 0)
            {
                MessageBox.Show("ELO puanı sıfır veya daha büyük bir sayı olmalıdır.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string kullaniciKontrol =
                        "SELECT COUNT(*) FROM Oyuncu WHERE Kullanici_adi = @kullanici";

                    using (SqlCommand komut = new SqlCommand(kullaniciKontrol, baglanti))
                    {
                        komut.Parameters.Add("@kullanici", SqlDbType.VarChar, 50).Value = kullaniciAdi;

                        if ((int)komut.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.");
                            return;
                        }
                    }

                    string emailKontrol =
                        "SELECT COUNT(*) FROM Oyuncu WHERE Email = @email";

                    using (SqlCommand komut = new SqlCommand(emailKontrol, baglanti))
                    {
                        komut.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;

                        if ((int)komut.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                            return;
                        }
                    }

                    string hash = SifreIslemleri.HashOlustur(sifre);

                    string sorgu = @"
                        INSERT INTO Oyuncu
                        (Kullanici_adi, Email, Sifre, Seviye, ELO_puani)
                        VALUES
                        (@kullanici, @email, @sifre, @seviye, @elo)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.Add("@kullanici", SqlDbType.VarChar, 50).Value = kullaniciAdi;
                        komut.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                        komut.Parameters.Add("@sifre", SqlDbType.VarChar, 255).Value = hash;
                        komut.Parameters.Add("@seviye", SqlDbType.Int).Value = seviye;
                        komut.Parameters.Add("@elo", SqlDbType.Int).Value = elo;

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oyuncu başarıyla eklendi!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncu eklenirken hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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
    }
}
