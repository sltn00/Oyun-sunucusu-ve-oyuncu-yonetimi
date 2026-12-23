
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmMicrotransactionYonetimi : Form
    {
        private ComboBox cmbOyuncu;
        private TextBox txtUrunAdi;
        private TextBox txtFiyat;
        private TextBox txtArama;
        private DateTimePicker dtpTarih;
        private DataGridView dgvOdemeler;
        private Label lblToplam;

        public FrmMicrotransactionYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            OyunculariGetir();
            OdemeleriGetir();
        }

        private void TasarimOlustur()
        {
            Text = "Mikro Ödeme Yönetimi";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);

            Label lblBaslik = new Label();
            lblBaslik.Text = "MİKRO ÖDEME YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.AutoSize = true;
            Controls.Add(lblBaslik);

            EtiketOlustur("Oyuncu", 35, 85);
            cmbOyuncu = ComboOlustur(35, 115, 280);

            EtiketOlustur("Ürün Adı", 35, 155);
            txtUrunAdi = AlanOlustur(35, 185, 280);

            EtiketOlustur("Fiyat (TL)", 35, 225);
            txtFiyat = AlanOlustur(35, 255, 280);

            EtiketOlustur("İşlem Tarihi", 350, 85);
            dtpTarih = new DateTimePicker();
            dtpTarih.Location = new Point(350, 115);
            dtpTarih.Size = new Size(250, 30);
            dtpTarih.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpTarih);

            Button btnEkle = ButonOlustur("Ödeme Ekle", 350, 175);
            btnEkle.Click += BtnEkle_Click;
            Controls.Add(btnEkle);

            Button btnGuncelle = ButonOlustur("Güncelle", 485, 175);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnSil = ButonOlustur("Sil", 620, 175);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            txtArama = new TextBox();
            txtArama.Location = new Point(35, 325);
            txtArama.Size = new Size(280, 30);
            txtArama.Font = new Font("Segoe UI", 10);
            txtArama.Text = "Ürün veya oyuncu ara...";
            txtArama.ForeColor = Color.Gray;

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Ürün veya oyuncu ara...")
                {
                    txtArama.Text = "";
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Ürün veya oyuncu ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };

            Controls.Add(txtArama);

            Button btnAra = ButonOlustur("Ara", 330, 322);
            btnAra.Click += (s, e) => OdemeleriGetir();
            Controls.Add(btnAra);

            Button btnYenile = ButonOlustur("Yenile", 445, 322);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Ürün veya oyuncu ara...";
                txtArama.ForeColor = Color.Gray;
                OdemeleriGetir();
            };
            Controls.Add(btnYenile);

            lblToplam = new Label();
            lblToplam.Location = new Point(650, 325);
            lblToplam.Size = new Size(330, 30);
            lblToplam.ForeColor = Color.White;
            lblToplam.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(lblToplam);

            dgvOdemeler = new DataGridView();
            dgvOdemeler.Location = new Point(35, 375);
            dgvOdemeler.Size = new Size(950, 250);
            dgvOdemeler.BackgroundColor = Color.White;
            dgvOdemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOdemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOdemeler.MultiSelect = false;
            dgvOdemeler.ReadOnly = true;
            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.CellClick += DgvOdemeler_CellClick;
            Controls.Add(dgvOdemeler);
        }

        private void EtiketOlustur(string yazi, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Controls.Add(lbl);
        }

        private TextBox AlanOlustur(int x, int y, int genislik)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(genislik, 30);
            txt.Font = new Font("Segoe UI", 10);
            Controls.Add(txt);
            return txt;
        }

        private ComboBox ComboOlustur(int x, int y, int genislik)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(genislik, 30);
            cmb.Font = new Font("Segoe UI", 10);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmb);
            return cmb;
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(125, 38);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, 25, 25, 180, 90);
            yol.AddArc(btn.Width - 25, 0, 25, 25, 270, 90);
            yol.AddArc(btn.Width - 25, btn.Height - 25, 25, 25, 0, 90);
            yol.AddArc(0, btn.Height - 25, 25, 25, 90, 90);
            yol.CloseFigure();
            btn.Region = new Region(yol);

            return btn;
        }

        private void OyunculariGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                "SELECT Oyuncu_id, Kullanici_adi FROM Oyuncu ORDER BY Kullanici_adi", baglanti))
            {
                DataTable tablo = new DataTable();
                tablo.Load(komut.ExecuteReader());

                cmbOyuncu.DataSource = tablo;
                cmbOyuncu.DisplayMember = "Kullanici_adi";
                cmbOyuncu.ValueMember = "Oyuncu_id";
                cmbOyuncu.SelectedIndex = -1;
            }
        }

        private void OdemeleriGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string arama = txtArama.Text == "Ürün veya oyuncu ara..."
                    ? "" : txtArama.Text.Trim();

                string sorgu = @"
                    SELECT M.Islem_id AS [İşlem No],
                           O.Kullanici_adi AS [Oyuncu],
                           M.Urun_adi AS [Ürün Adı],
                           M.Fiyat AS [Fiyat],
                           M.Tarih AS [Tarih]
                    FROM Microtransaction M
                    INNER JOIN Oyuncu O ON M.Oyuncu_id = O.Oyuncu_id
                    WHERE M.Urun_adi LIKE @arama
                       OR O.Kullanici_adi LIKE @arama
                    ORDER BY M.Islem_id DESC";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@arama", "%" + arama + "%");

                    DataTable tablo = new DataTable();
                    tablo.Load(komut.ExecuteReader());
                    dgvOdemeler.DataSource = tablo;
                }

                using (SqlCommand komut = new SqlCommand(
                    "SELECT ISNULL(SUM(Fiyat), 0) FROM Microtransaction", baglanti))
                {
                    decimal toplam = Convert.ToDecimal(komut.ExecuteScalar());
                    lblToplam.Text = "Toplam Harcama: " + toplam.ToString("N2") + " TL";
                }
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (cmbOyuncu.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Oyuncu ve ürün adı girin.");
                return;
            }

            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Geçerli ve sıfırdan küçük olmayan bir fiyat girin.");
                return;
            }

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                @"INSERT INTO Microtransaction (Oyuncu_id, Urun_adi, Fiyat, Tarih)
                  VALUES (@oyuncu, @urun, @fiyat, @tarih)", baglanti))
            {
                komut.Parameters.AddWithValue("@oyuncu", Convert.ToInt32(cmbOyuncu.SelectedValue));
                komut.Parameters.AddWithValue("@urun", txtUrunAdi.Text.Trim());
                komut.Parameters.Add("@fiyat", SqlDbType.Decimal).Value = fiyat;
                komut.Parameters["@fiyat"].Precision = 18;
                komut.Parameters["@fiyat"].Scale = 2;
                komut.Parameters.AddWithValue("@tarih", dtpTarih.Value.Date);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ödeme kaydı eklendi.");
            AlanlariTemizle();
            OdemeleriGetir();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek kaydı seçin.");
                return;
            }

            if (cmbOyuncu.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtUrunAdi.Text) ||
                !decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Oyuncu, ürün adı ve geçerli fiyat girin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvOdemeler.SelectedRows[0].Cells["İşlem No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                @"UPDATE Microtransaction
                  SET Oyuncu_id=@oyuncu, Urun_adi=@urun, Fiyat=@fiyat, Tarih=@tarih
                  WHERE Islem_id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("@oyuncu", Convert.ToInt32(cmbOyuncu.SelectedValue));
                komut.Parameters.AddWithValue("@urun", txtUrunAdi.Text.Trim());
                komut.Parameters.Add("@fiyat", SqlDbType.Decimal).Value = fiyat;
                komut.Parameters["@fiyat"].Precision = 18;
                komut.Parameters["@fiyat"].Scale = 2;
                komut.Parameters.AddWithValue("@tarih", dtpTarih.Value.Date);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ödeme kaydı güncellendi.");
            AlanlariTemizle();
            OdemeleriGetir();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek kaydı seçin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvOdemeler.SelectedRows[0].Cells["İşlem No"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçilen ödeme kaydını silmek istiyor musunuz?",
                "Ödeme Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes) return;

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                "DELETE FROM Microtransaction WHERE Islem_id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ödeme kaydı silindi.");
            AlanlariTemizle();
            OdemeleriGetir();
        }

        private void DgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvOdemeler.Rows[e.RowIndex];

            txtUrunAdi.Text = satir.Cells["Ürün Adı"].Value.ToString();
            txtFiyat.Text = Convert.ToDecimal(
                satir.Cells["Fiyat"].Value).ToString("0.00");

            dtpTarih.Value = Convert.ToDateTime(satir.Cells["Tarih"].Value);

            string oyuncu = satir.Cells["Oyuncu"].Value.ToString();
            cmbOyuncu.SelectedIndex = cmbOyuncu.FindStringExact(oyuncu);
        }

        private void AlanlariTemizle()
        {
            cmbOyuncu.SelectedIndex = -1;
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            dtpTarih.Value = DateTime.Today;
        }
    }
}

