
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmSunucuYonetimi : Form
    {
        private TextBox txtSunucuAdi;
        private TextBox txtBolge;
        private TextBox txtMaksOyuncu;
        private TextBox txtAktifOyuncu;
        private TextBox txtArama;

        private DataGridView dgvSunucular;

        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnAra;
        private Button btnYenile;
        private Button btnTemizle;

        public FrmSunucuYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            SunuculariListele();
        }

        private void TasarimOlustur()
        {
           Text = "Sunucu Yönetimi";
            Size = new Size(1000, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);
            Font = new Font("Segoe UI", 10F);
            
            Label lblBaslik = new Label();
            lblBaslik.Text = "SUNUCU YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Size = new Size(920, 45);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(lblBaslik);
            
            txtSunucuAdi = AlanOlustur("Sunucu Adı", 90, 35);
            txtBolge = AlanOlustur("Bölge", 155, 35);
            txtMaksOyuncu = AlanOlustur("Maksimum Oyuncu", 220, 35);
            txtAktifOyuncu = AlanOlustur("Aktif Oyuncu", 285, 35);
            
            btnEkle = ButonOlustur("SUNUCU EKLE", 420, 90, 170);
            btnEkle.Click += btnEkle_Click;
            
            btnGuncelle = ButonOlustur("GÜNCELLE", 420, 145, 170);
            btnGuncelle.Click += btnGuncelle_Click;
            
            btnSil = ButonOlustur("SUNUCU SİL", 420, 200, 170);
            btnSil.Click += btnSil_Click;
            
            btnTemizle = ButonOlustur("TEMİZLE", 420, 255, 170);
            btnTemizle.Click += btnTemizle_Click;
            
            txtArama = new TextBox();
            txtArama.Location = new Point(35, 365);
            txtArama.Size = new Size(300, 30);
            txtArama.BackColor = Color.White;
            txtArama.ForeColor = Color.Gray;
            txtArama.BorderStyle = BorderStyle.FixedSingle;
            txtArama.Font = new Font("Segoe UI", 10F);
            txtArama.Text = "Sunucu ara...";
            
            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Sunucu ara...")
                {
                    txtArama.Clear();
                    txtArama.ForeColor = Color.Black;
                }
            };
            
            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Sunucu ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };
            
            Controls.Add(txtArama);
            
            btnAra = ButonOlustur("ARA", 355, 358, 90);
            btnAra.Click += btnAra_Click;
            
            btnYenile = ButonOlustur("YENİLE", 465, 358, 110);
            btnYenile.Click += btnYenile_Click;
            
            dgvSunucular = new DataGridView();
            dgvSunucular.Location = new Point(30, 420);
            dgvSunucular.Size = new Size(920, 270);
            dgvSunucular.BackgroundColor = Color.White;
            dgvSunucular.ForeColor = Color.Black;
            dgvSunucular.BorderStyle = BorderStyle.None;
            dgvSunucular.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSunucular.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSunucular.MultiSelect = false;
            dgvSunucular.ReadOnly = true;
            dgvSunucular.AllowUserToAddRows = false;
            dgvSunucular.RowHeadersVisible = false;
            
            dgvSunucular.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 110, 180);
            dgvSunucular.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvSunucular.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            
            dgvSunucular.EnableHeadersVisualStyles = false;
            
            dgvSunucular.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(190, 215, 240);
            dgvSunucular.DefaultCellStyle.SelectionForeColor =
                Color.Black;
            
            dgvSunucular.CellClick += dgvSunucular_CellClick;
            Controls.Add(dgvSunucular);
        }

       private TextBox AlanOlustur(string baslik, int y, int x)
        {
            Label lbl = new Label();
            lbl.Text = baslik;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(220, 25);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Controls.Add(lbl);
        
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y + 28);
            txt.Size = new Size(300, 30);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);
            Controls.Add(txt);
        
            return txt;
        }

        private Button ButonOlustur(string yazi, int x, int y, int genislik)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(genislik, 42);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            YuvarlakKose(btn, 20);
            Controls.Add(btn);

            return btn;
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

        private void SunuculariListele()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT Sunucu_id, Sunucu_adi, Bolge,
                               Maks_oyuncu, Aktif_oyuncu
                        FROM Sunucu";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvSunucular.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private bool AlanlariKontrolEt()
        {
            if (string.IsNullOrWhiteSpace(txtSunucuAdi.Text) ||
                string.IsNullOrWhiteSpace(txtBolge.Text) ||
                string.IsNullOrWhiteSpace(txtMaksOyuncu.Text) ||
                string.IsNullOrWhiteSpace(txtAktifOyuncu.Text))
            {
                MessageBox.Show("Lütfen bütün alanları doldurun.");
                return false;
            }

            if (!int.TryParse(txtMaksOyuncu.Text, out int maksimum) ||
                !int.TryParse(txtAktifOyuncu.Text, out int aktif))
            {
                MessageBox.Show("Oyuncu sayıları sayısal olmalıdır.");
                return false;
            }

            if (maksimum <= 0 || aktif < 0 || aktif > maksimum)
            {
                MessageBox.Show(
                    "Oyuncu sayıları geçersiz. Aktif oyuncu sayısı maksimum kapasiteyi aşamaz."
                );
                return false;
            }

            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        INSERT INTO Sunucu
                        (Sunucu_adi, Bolge, Maks_oyuncu, Aktif_oyuncu)
                        VALUES (@ad, @bolge, @maks, @aktif)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtSunucuAdi.Text.Trim());
                        komut.Parameters.AddWithValue("@bolge", txtBolge.Text.Trim());
                        komut.Parameters.AddWithValue("@maks", int.Parse(txtMaksOyuncu.Text));
                        komut.Parameters.AddWithValue("@aktif", int.Parse(txtAktifOyuncu.Text));

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sunucu başarıyla eklendi.");
                AlanlariTemizle();
                SunuculariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSunucular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek sunucuyu seçin.");
                return;
            }

            if (!AlanlariKontrolEt())
                return;

            int id = Convert.ToInt32(
                dgvSunucular.SelectedRows[0].Cells["Sunucu_id"].Value
            );

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        UPDATE Sunucu
                        SET Sunucu_adi = @ad,
                            Bolge = @bolge,
                            Maks_oyuncu = @maks,
                            Aktif_oyuncu = @aktif
                        WHERE Sunucu_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtSunucuAdi.Text.Trim());
                        komut.Parameters.AddWithValue("@bolge", txtBolge.Text.Trim());
                        komut.Parameters.AddWithValue("@maks", int.Parse(txtMaksOyuncu.Text));
                        komut.Parameters.AddWithValue("@aktif", int.Parse(txtAktifOyuncu.Text));
                        komut.Parameters.AddWithValue("@id", id);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sunucu başarıyla güncellendi.");
                AlanlariTemizle();
                SunuculariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSunucular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek sunucuyu seçin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvSunucular.SelectedRows[0].Cells["Sunucu_id"].Value
            );

            DialogResult cevap = MessageBox.Show(
                "Seçilen sunucuyu silmek istediğinize emin misiniz?",
                "Sunucu Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        "DELETE FROM Sunucu WHERE Sunucu_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", id);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sunucu silindi.");
                AlanlariTemizle();
                SunuculariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sunucu silinemedi. Bu sunucuya bağlı maç kayıtları olabilir.\n" +
                    ex.Message
                );
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT Sunucu_id, Sunucu_adi, Bolge,
                               Maks_oyuncu, Aktif_oyuncu
                        FROM Sunucu
                        WHERE Sunucu_adi LIKE @arama
                           OR Bolge LIKE @arama";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                           "@arama",
                            "%" + (txtArama.Text == "Sunucu ara..." ? "" : txtArama.Text.Trim()) + "%"
                        );

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(komut))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);
                            dgvSunucular.DataSource = tablo;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            AlanlariTemizle();
            SunuculariListele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void AlanlariTemizle()
        {
            txtSunucuAdi.Clear();
            txtBolge.Clear();
            txtMaksOyuncu.Clear();
            txtAktifOyuncu.Clear();
            dgvSunucular.ClearSelection();
        }

        private void dgvSunucular_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvSunucular.Rows[e.RowIndex];

            txtSunucuAdi.Text =
                satir.Cells["Sunucu_adi"].Value?.ToString() ?? "";

            txtBolge.Text =
                satir.Cells["Bolge"].Value?.ToString() ?? "";

            txtMaksOyuncu.Text =
                satir.Cells["Maks_oyuncu"].Value?.ToString() ?? "";

            txtAktifOyuncu.Text =
                satir.Cells["Aktif_oyuncu"].Value?.ToString() ?? "";
        }

        private void FrmSunucuYönetimi_Load(object sender, EventArgs e)
        {
        }
    }
}

