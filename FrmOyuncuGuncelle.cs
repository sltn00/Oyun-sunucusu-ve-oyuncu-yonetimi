using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;

namespace OyunSunucusuYonetimi
{
    public partial class FrmOyuncuGuncelle : Form
    {
        private int oyuncuId;

        private TextBox txtKullaniciAdi;
        private TextBox txtEmail;
        private TextBox txtELO;
        private TextBox txtSeviye;

        private Button btnGuncelle;
        private Button btnIptal;

        public FrmOyuncuGuncelle(int id, string kullaniciAdi,
            string email, int elo, int seviye)
        {
            oyuncuId = id;

            TasarimOlustur();

            txtKullaniciAdi.Text = kullaniciAdi;
            txtEmail.Text = email;
            txtELO.Text = elo.ToString();
            txtSeviye.Text = seviye.ToString();
        }
        private void TasarimOlustur()
        {
            Text = "Oyuncu Güncelle";
            Size = new Size(550, 570);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 22, 32);
            Font = new Font("Segoe UI", 10F);

            Label lblBaslik = new Label();
            lblBaslik.Text = "OYUNCU BİLGİLERİNİ GÜNCELLE";
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = false;
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblBaslik.Location = new Point(25, 25);
            lblBaslik.Size = new Size(480, 45);
            Controls.Add(lblBaslik);

            txtKullaniciAdi = AlanOlustur("Kullanıcı Adı", 100);
            txtEmail = AlanOlustur("E-posta", 190);
            txtELO = AlanOlustur("ELO Puanı", 280);
            txtSeviye = AlanOlustur("Seviye", 370);

            btnGuncelle = new Button();
            btnGuncelle.Text = "GÜNCELLE";
            btnGuncelle.Size = new Size(180, 45);
            btnGuncelle.Location = new Point(75, 455);
            btnGuncelle.BackColor = Color.FromArgb(40, 105, 210);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuncelle.Click += btnGuncelle_Click;
            Controls.Add(btnGuncelle);

            btnIptal = new Button();
            btnIptal.Text = "İPTAL";
            btnIptal.Size = new Size(180, 45);
            btnIptal.Location = new Point(280, 455);
            btnIptal.BackColor = Color.FromArgb(70, 85, 110); ;
            btnIptal.ForeColor = Color.White;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIptal.Click += (s, e) => Close();
            Controls.Add(btnIptal);

            YuvarlakKose(btnGuncelle, 20);
            YuvarlakKose(btnIptal, 20);
        }

        private TextBox AlanOlustur(string baslik, int y)
        {
            Label lbl = new Label();
            lbl.Text = baslik;
            lbl.Location = new Point(65, y);
            lbl.Size = new Size(150, 25);
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.Location = new Point(65, y + 30);
            txt.Size = new Size(400, 32);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 11F);
            Controls.Add(txt);

            return txt;
        }

        private void YuvarlakKose(Control kontrol, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(kontrol.Width - radius, 0,
                radius, radius, 270, 90);
            path.AddArc(kontrol.Width - radius,
                kontrol.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, kontrol.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();
            kontrol.Region = new Region(path);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (kullaniciAdi == "" || email == "" ||
                txtELO.Text.Trim() == "" || txtSeviye.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen bütün alanları doldurun.");
                return;
            }

            if (!int.TryParse(txtELO.Text, out int elo) ||
                !int.TryParse(txtSeviye.Text, out int seviye))
            {
                MessageBox.Show("ELO ve seviye sayısal olmalıdır.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        UPDATE Oyuncu
                        SET Kullanici_adi = @ad,
                            Email = @email,
                            ELO_puani = @elo,
                            Seviye = @seviye
                        WHERE Oyuncu_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                        komut.Parameters.AddWithValue("@email", email);
                        komut.Parameters.AddWithValue("@elo", elo);
                        komut.Parameters.AddWithValue("@seviye", seviye);
                        komut.Parameters.AddWithValue("@id", oyuncuId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oyuncu bilgileri güncellendi.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void FrmOyuncuGuncelle_Load(object sender, EventArgs e)
        {

        }
    }
}
