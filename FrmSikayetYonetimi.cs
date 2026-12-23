
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmSikayetYonetimi : Form
    {
        private ComboBox cmbSikayetEden;
        private ComboBox cmbSikayetEdilen;
        private ComboBox cmbDurum;
        private TextBox txtSebep;
        private TextBox txtArama;
        private DateTimePicker dtpTarih;
        private DataGridView dgvSikayetler;

        public FrmSikayetYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            OyunculariGetir();
            SikayetleriListele();
        }

        private void TasarimOlustur()
        {
            Text = "Şikayet Yönetimi";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);

            Label Baslik = new Label();
            Baslik.Text = "ŞİKAYET YÖNETİMİ";
            Baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            Baslik.ForeColor = Color.White;
            Baslik.Location = new Point(30, 20);
            Baslik.AutoSize = true;
            Controls.Add(Baslik);

            EtiketOlustur("Şikayet Eden:", 35, 85);
            cmbSikayetEden = ComboOlustur(180, 80);

            EtiketOlustur("Şikayet Edilen:", 35, 135);
            cmbSikayetEdilen = ComboOlustur(180, 130);

            EtiketOlustur("Şikayet Sebebi:", 35, 185);
            txtSebep = new TextBox();
            txtSebep.Location = new Point(180, 180);
            txtSebep.Size = new Size(300, 30);
            Controls.Add(txtSebep);

            EtiketOlustur("Tarih:", 35, 235);
            dtpTarih = new DateTimePicker();
            dtpTarih.Location = new Point(180, 230);
            dtpTarih.Size = new Size(300, 30);
            Controls.Add(dtpTarih);

            EtiketOlustur("Durum:", 35, 285);
            cmbDurum = ComboOlustur(180, 280);
            cmbDurum.Items.AddRange(new object[]
            {
                "Beklemede", "İnceleniyor", "Sonuçlandı"
            });
            cmbDurum.SelectedIndex = 0;

            Button btnEkle = ButonOlustur("Şikayet Ekle", 550, 85);
            btnEkle.Click += BtnEkle_Click;
            Controls.Add(btnEkle);

            Button btnGuncelle = ButonOlustur("Durum Güncelle", 550, 135);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnSil = ButonOlustur("Şikayet Sil", 550, 185);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            Button btnTemizle = ButonOlustur("Alanları Temizle", 550, 235);
            btnTemizle.Click += (s, e) => AlanlariTemizle();
            Controls.Add(btnTemizle);

            txtArama = new TextBox();
            txtArama.Location = new Point(35, 345);
            txtArama.Size = new Size(300, 30);
            txtArama.Text = "Oyuncu adı ara...";
            txtArama.ForeColor = Color.Gray;
            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Oyuncu adı ara...")
                {
                    txtArama.Text = "";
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
            Controls.Add(txtArama);

            Button btnAra = ButonOlustur("Ara", 350, 340);
            btnAra.Click += (s, e) => SikayetleriListele();
            Controls.Add(btnAra);

            Button btnYenile = ButonOlustur("Yenile", 450, 340);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Oyuncu adı ara...";
                txtArama.ForeColor = Color.Gray;
                SikayetleriListele();
            };
            Controls.Add(btnYenile);

            dgvSikayetler = new DataGridView();
            dgvSikayetler.Location = new Point(35, 395);
            dgvSikayetler.Size = new Size(950, 230);
            dgvSikayetler.BackgroundColor = Color.White;
            dgvSikayetler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSikayetler.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSikayetler.MultiSelect = false;
            dgvSikayetler.ReadOnly = true;
            dgvSikayetler.AllowUserToAddRows = false;
            dgvSikayetler.CellClick += DgvSikayetler_CellClick;
            Controls.Add(dgvSikayetler);
        }

        private void EtiketOlustur(string yazi, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(140, 30);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Controls.Add(lbl);
        }

        private ComboBox ComboOlustur(int x, int y)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(300, 30);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmb);
            return cmb;
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(170, 38);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 30, 30, 180, 90);
            path.AddArc(btn.Width - 30, 0, 30, 30, 270, 90);
            path.AddArc(btn.Width - 30, btn.Height - 30, 30, 30, 0, 90);
            path.AddArc(0, btn.Height - 30, 30, 30, 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);

            return btn;
        }

        private void OyunculariGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu =
                    "SELECT Oyuncu_id, Kullanici_adi FROM Oyuncu";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSikayetEden.DataSource = dt.Copy();
                cmbSikayetEden.DisplayMember = "Kullanici_adi";
                cmbSikayetEden.ValueMember = "Oyuncu_id";

                cmbSikayetEdilen.DataSource = dt;
                cmbSikayetEdilen.DisplayMember = "Kullanici_adi";
                cmbSikayetEdilen.ValueMember = "Oyuncu_id";
            }
        }

        private void SikayetleriListele()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    SELECT
                        S.Sikayet_id AS [Şikayet No],
                        O1.Kullanici_adi AS [Şikayet Eden],
                        O2.Kullanici_adi AS [Şikayet Edilen],
                        S.Sebep AS [Sebep],
                        S.Tarih AS [Tarih],
                        S.Durum AS [Durum]
                    FROM Sikayet S
                    INNER JOIN Oyuncu O1
                        ON S.Sikayet_eden_id = O1.Oyuncu_id
                    INNER JOIN Oyuncu O2
                        ON S.Sikayet_edilen_id = O2.Oyuncu_id
                    WHERE O1.Kullanici_adi LIKE @arama
                       OR O2.Kullanici_adi LIKE @arama
                    ORDER BY S.Sikayet_id DESC";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                string arama = txtArama.Text == "Oyuncu adı ara..."
                    ? "" : txtArama.Text.Trim();

                komut.Parameters.AddWithValue("@arama", "%" + arama + "%");

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSikayetler.DataSource = dt;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (cmbSikayetEden.SelectedValue == null ||
                cmbSikayetEdilen.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSebep.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (cmbSikayetEden.SelectedValue.ToString() ==
                cmbSikayetEdilen.SelectedValue.ToString())
            {
                MessageBox.Show("Oyuncu kendisini şikayet edemez.");
                return;
            }

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    INSERT INTO Sikayet
                    (Sikayet_eden_id, Sikayet_edilen_id, Sebep, Tarih, Durum)
                    VALUES
                    (@eden, @edilen, @sebep, @tarih, @durum)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@eden", cmbSikayetEden.SelectedValue);
                komut.Parameters.AddWithValue("@edilen", cmbSikayetEdilen.SelectedValue);
                komut.Parameters.AddWithValue("@sebep", txtSebep.Text.Trim());
                komut.Parameters.AddWithValue("@tarih", dtpTarih.Value.Date);
                komut.Parameters.AddWithValue("@durum", cmbDurum.Text);

                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Şikayet başarıyla eklendi.");
            SikayetleriListele();
            AlanlariTemizle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSikayetler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek şikayeti seçin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvSikayetler.SelectedRows[0].Cells["Şikayet No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu =
                    "UPDATE Sikayet SET Durum=@durum WHERE Sikayet_id=@id";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Şikayet durumu güncellendi.");
            SikayetleriListele();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvSikayetler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek şikayeti seçin.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili şikayeti silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(
                dgvSikayetler.SelectedRows[0].Cells["Şikayet No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu =
                    "DELETE FROM Sikayet WHERE Sikayet_id=@id";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Şikayet silindi.");
            SikayetleriListele();
            AlanlariTemizle();
        }

        private void DgvSikayetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvSikayetler.Rows[e.RowIndex];

            cmbSikayetEden.Text = satir.Cells["Şikayet Eden"].Value.ToString();
            cmbSikayetEdilen.Text = satir.Cells["Şikayet Edilen"].Value.ToString();
            txtSebep.Text = satir.Cells["Sebep"].Value.ToString();
            dtpTarih.Value = Convert.ToDateTime(
                satir.Cells["Tarih"].Value);
            cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
        }

        private void AlanlariTemizle()
        {
            if (cmbSikayetEden.Items.Count > 0)
                cmbSikayetEden.SelectedIndex = 0;

            if (cmbSikayetEdilen.Items.Count > 0)
                cmbSikayetEdilen.SelectedIndex = 0;

            txtSebep.Clear();
            dtpTarih.Value = DateTime.Today;
            cmbDurum.SelectedIndex = 0;
            dgvSikayetler.ClearSelection();
        }
    }
}

