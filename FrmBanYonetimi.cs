
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmBanYonetimi : Form
    {
        private ComboBox cmbOyuncu;
        private TextBox txtSebep;
        private TextBox txtArama;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private DataGridView dgvBanlar;

        public FrmBanYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            OyunculariGetir();
            BanlariListele();
        }

        private void TasarimOlustur()
        {
            Text = "Ban Yönetimi";
            Size = new Size(1000, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);
            Font = new Font("Segoe UI", 10F);

            Label lblBaslik = new Label();
            lblBaslik.Text = "BAN YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Size = new Size(920, 45);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(lblBaslik);

            Label lblOyuncu = EtiketOlustur("Oyuncu", 90, 35);
            cmbOyuncu = new ComboBox();
            cmbOyuncu.Location = new Point(35, 120);
            cmbOyuncu.Size = new Size(300, 30);
            cmbOyuncu.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbOyuncu);

            Label lblSebep = EtiketOlustur("Ban Sebebi", 165, 35);
            txtSebep = new TextBox();
            txtSebep.Location = new Point(35, 195);
            txtSebep.Size = new Size(300, 30);
            Controls.Add(txtSebep);

            EtiketOlustur("Başlangıç Tarihi", 240, 35);
            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(35, 270);
            dtpBaslangic.Size = new Size(300, 30);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpBaslangic);

            EtiketOlustur("Bitiş Tarihi", 315, 35);
            dtpBitis = new DateTimePicker();
            dtpBitis.Location = new Point(35, 345);
            dtpBitis.Size = new Size(300, 30);
            dtpBitis.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpBitis);

            Button btnEkle = ButonOlustur("BAN EKLE", 420, 100);
            btnEkle.Click += btnEkle_Click;

            Button btnSil = ButonOlustur("BAN SİL", 420, 160);
            btnSil.Click += btnSil_Click;

            Button btnTemizle = ButonOlustur("TEMİZLE", 420, 220);
            btnTemizle.Click += (s, e) => AlanlariTemizle();

            txtArama = new TextBox();
            txtArama.Location = new Point(35, 420);
            txtArama.Size = new Size(300, 30);
            txtArama.Text = "Oyuncu adı ara...";
            txtArama.ForeColor = Color.Gray;
            Controls.Add(txtArama);

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Oyuncu adı ara...")
                {
                    txtArama.Clear();
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Oyuncu adı ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };

            Button btnAra = ButonOlustur("ARA", 355, 415);
            btnAra.Click += (s, e) => BanlariListele();

            Button btnYenile = ButonOlustur("YENİLE", 545, 415);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Oyuncu adı ara...";
                txtArama.ForeColor = Color.Gray;
                BanlariListele();
            };

            dgvBanlar = new DataGridView();
            dgvBanlar.Location = new Point(30, 475);
            dgvBanlar.Size = new Size(920, 210);
            dgvBanlar.BackgroundColor = Color.White;
            dgvBanlar.ForeColor = Color.Black;
            dgvBanlar.BorderStyle = BorderStyle.None;
            dgvBanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanlar.MultiSelect = false;
            dgvBanlar.ReadOnly = true;
            dgvBanlar.AllowUserToAddRows = false;
            dgvBanlar.RowHeadersVisible = false;
            dgvBanlar.CellClick += dgvBanlar_CellClick;

            dgvBanlar.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 110, 180);
            dgvBanlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBanlar.EnableHeadersVisualStyles = false;

            Controls.Add(dgvBanlar);
        }

        private Label EtiketOlustur(string yazi, int y, int x)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(250, 25);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Controls.Add(lbl);
            return lbl;
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(150, 42);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(btn.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(btn.Width - 20, btn.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, btn.Height - 20, 20, 20, 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);

            Controls.Add(btn);
            return btn;
        }

        private void OyunculariGetir()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = "SELECT Oyuncu_id, Kullanici_adi FROM Oyuncu";

                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    cmbOyuncu.DataSource = tablo;
                    cmbOyuncu.DisplayMember = "Kullanici_adi";
                    cmbOyuncu.ValueMember = "Oyuncu_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncular yüklenemedi: " + ex.Message);
            }
        }

        private void BanlariListele()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT B.Ban_id,
                               O.Kullanici_adi AS [Oyuncu],
                               B.Sebep,
                               B.Baslangic_tarihi,
                               B.Bitis_tarihi
                        FROM Ban B
                        INNER JOIN Oyuncu O ON B.Oyuncu_id = O.Oyuncu_id
                        WHERE O.Kullanici_adi LIKE @arama";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        string arama = txtArama.Text == "Oyuncu adı ara..."
                            ? "" : txtArama.Text.Trim();

                        komut.Parameters.AddWithValue("@arama", "%" + arama + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvBanlar.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ban kayıtları yüklenemedi: " + ex.Message);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbOyuncu.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSebep.Text))
            {
                MessageBox.Show("Lütfen oyuncu ve ban sebebini girin.");
                return;
            }

            if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        INSERT INTO Ban
                        (Oyuncu_id, Sebep, Baslangic_tarihi, Bitis_tarihi)
                        VALUES (@oyuncu, @sebep, @baslangic, @bitis)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@oyuncu", cmbOyuncu.SelectedValue);
                        komut.Parameters.AddWithValue("@sebep", txtSebep.Text.Trim());
                        komut.Parameters.AddWithValue("@baslangic", dtpBaslangic.Value.Date);
                        komut.Parameters.AddWithValue("@bitis", dtpBitis.Value.Date);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ban kaydı eklendi.");
                AlanlariTemizle();
                BanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ban ekleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvBanlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ban kaydını seçin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvBanlar.SelectedRows[0].Cells["Ban_id"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçilen ban kaydını silmek istiyor musunuz?",
                "Ban Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = "DELETE FROM Ban WHERE Ban_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", id);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ban kaydı silindi.");
                AlanlariTemizle();
                BanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ban silme hatası: " + ex.Message);
            }
        }

        private void AlanlariTemizle()
        {
            txtSebep.Clear();
            if (cmbOyuncu.Items.Count > 0)
                cmbOyuncu.SelectedIndex = 0;

            dgvBanlar.ClearSelection();
        }

        private void dgvBanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(
                dgvBanlar.Rows[e.RowIndex].Cells["Ban_id"].Value);

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT Oyuncu_id, Sebep, Baslangic_tarihi, Bitis_tarihi
                        FROM Ban WHERE Ban_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbOyuncu.SelectedValue = reader["Oyuncu_id"];
                                txtSebep.Text = reader["Sebep"].ToString();
                                dtpBaslangic.Value = Convert.ToDateTime(reader["Baslangic_tarihi"]);
                                dtpBitis.Value = Convert.ToDateTime(reader["Bitis_tarihi"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt seçme hatası: " + ex.Message);
            }

       

    }
        private void FrmBanYonetimi_Load(object sender, EventArgs e)
        {

        }
    }
}

