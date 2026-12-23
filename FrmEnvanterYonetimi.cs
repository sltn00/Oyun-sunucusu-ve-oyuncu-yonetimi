
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmEnvanterYonetimi : Form
    {
        private ComboBox cmbKarakter;
        private ComboBox cmbNadirlik;
        private TextBox txtEsyaAdi;
        private TextBox txtAdet;
        private TextBox txtArama;
        private DataGridView dgvEnvanter;

        public FrmEnvanterYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            KarakterleriGetir();
            EnvanterListele();
        }

        private void TasarimOlustur()
        {
            Text = "Envanter Yönetimi";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);

            Label baslik = new Label();
            baslik.Text = "ENVANTER YÖNETİMİ";
            baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(30, 20);
            baslik.AutoSize = true;
            Controls.Add(baslik);

            EtiketOlustur("Karakter:", 35, 85);
            cmbKarakter = ComboOlustur(180, 80);

            EtiketOlustur("Eşya Adı:", 35, 135);
            txtEsyaAdi = AlanOlustur(180, 130);

            EtiketOlustur("Nadirlik:", 35, 185);
            cmbNadirlik = ComboOlustur(180, 180);
            cmbNadirlik.Items.AddRange(new object[]
            {
                "Yaygın", "Nadir", "Destansı", "Efsanevi"
            });
            cmbNadirlik.SelectedIndex = 0;

            EtiketOlustur("Adet:", 35, 235);
            txtAdet = AlanOlustur(180, 230);

            Button btnEkle = ButonOlustur("Eşya Ekle", 550, 85);
            btnEkle.Click += BtnEkle_Click;
            Controls.Add(btnEkle);

            Button btnGuncelle = ButonOlustur("Güncelle", 550, 135);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnSil = ButonOlustur("Sil", 550, 185);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            Button btnTemizle = ButonOlustur("Alanları Temizle", 550, 235);
            btnTemizle.Click += (s, e) => AlanlariTemizle();
            Controls.Add(btnTemizle);

            txtArama = AlanOlustur(35, 315);
            txtArama.Size = new Size(300, 30);
            txtArama.Text = "Eşya veya karakter ara...";
            txtArama.ForeColor = Color.Gray;

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Eşya veya karakter ara...")
                {
                    txtArama.Clear();
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Eşya veya karakter ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };

            Button btnAra = ButonOlustur("Ara", 350, 310);
            btnAra.Click += (s, e) => EnvanterListele();
            Controls.Add(btnAra);

            Button btnYenile = ButonOlustur("Yenile", 450, 310);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Eşya veya karakter ara...";
                txtArama.ForeColor = Color.Gray;
                EnvanterListele();
            };
            Controls.Add(btnYenile);

            dgvEnvanter = new DataGridView();
            dgvEnvanter.Location = new Point(35, 365);
            dgvEnvanter.Size = new Size(950, 260);
            dgvEnvanter.BackgroundColor = Color.White;
            dgvEnvanter.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnvanter.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEnvanter.MultiSelect = false;
            dgvEnvanter.ReadOnly = true;
            dgvEnvanter.AllowUserToAddRows = false;
            dgvEnvanter.CellClick += DgvEnvanter_CellClick;
            Controls.Add(dgvEnvanter);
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

        private TextBox AlanOlustur(int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(300, 30);
            txt.Font = new Font("Segoe UI", 10);
            Controls.Add(txt);
            return txt;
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

        private void KarakterleriGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    SELECT K.Karakter_id,
                           K.Karakter_adi,
                           O.Kullanici_adi
                    FROM Karakter K
                    INNER JOIN Oyuncu O
                        ON K.Oyuncu_id = O.Oyuncu_id
                    ORDER BY K.Karakter_adi";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns.Add("GorunenAd", typeof(string));

                foreach (DataRow satir in dt.Rows)
                {
                    satir["GorunenAd"] =
                        satir["Karakter_adi"].ToString() + " - " +
                        satir["Kullanici_adi"].ToString();
                }

                cmbKarakter.DataSource = dt;
                cmbKarakter.DisplayMember = "GorunenAd";
                cmbKarakter.ValueMember = "Karakter_id";
            }
        }

        private void EnvanterListele()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    SELECT
                        E.Envanter_id AS [Envanter No],
                        K.Karakter_adi AS [Karakter],
                        O.Kullanici_adi AS [Oyuncu],
                        E.Esya_adi AS [Eşya Adı],
                        E.Nadirlik AS [Nadirlik],
                        E.Adet AS [Adet]
                    FROM Envanter E
                    INNER JOIN Karakter K
                        ON E.Karakter_id = K.Karakter_id
                    INNER JOIN Oyuncu O
                        ON K.Oyuncu_id = O.Oyuncu_id
                    WHERE K.Karakter_adi LIKE @arama
                       OR O.Kullanici_adi LIKE @arama
                       OR E.Esya_adi LIKE @arama
                    ORDER BY E.Envanter_id DESC";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                string arama =
                    txtArama.Text == "Eşya veya karakter ara..."
                    ? "" : txtArama.Text.Trim();

                komut.Parameters.AddWithValue(
                    "@arama", "%" + arama + "%");

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEnvanter.DataSource = dt;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            int adet;

            if (cmbKarakter.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtEsyaAdi.Text) ||
                !int.TryParse(txtAdet.Text, out adet) ||
                adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bilgiler girin.");
                return;
            }

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    INSERT INTO Envanter
                    (Karakter_id, Esya_adi, Nadirlik, Adet)
                    VALUES
                    (@karakter, @esya, @nadirlik, @adet)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue(
                    "@karakter", cmbKarakter.SelectedValue);
                komut.Parameters.AddWithValue(
                    "@esya", txtEsyaAdi.Text.Trim());
                komut.Parameters.AddWithValue(
                    "@nadirlik", cmbNadirlik.Text);
                komut.Parameters.AddWithValue("@adet", adet);

                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Eşya başarıyla eklendi.");
            EnvanterListele();
            AlanlariTemizle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvEnvanter.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek eşyayı seçin.");
                return;
            }

            int adet;

            if (cmbKarakter.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtEsyaAdi.Text) ||
                !int.TryParse(txtAdet.Text, out adet) ||
                adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bilgiler girin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvEnvanter.SelectedRows[0].Cells["Envanter No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu = @"
                    UPDATE Envanter
                    SET Karakter_id=@karakter,
                        Esya_adi=@esya,
                        Nadirlik=@nadirlik,
                        Adet=@adet
                    WHERE Envanter_id=@id";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue(
                    "@karakter", cmbKarakter.SelectedValue);
                komut.Parameters.AddWithValue(
                    "@esya", txtEsyaAdi.Text.Trim());
                komut.Parameters.AddWithValue(
                    "@nadirlik", cmbNadirlik.Text);
                komut.Parameters.AddWithValue("@adet", adet);
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Envanter bilgileri güncellendi.");
            EnvanterListele();
            AlanlariTemizle();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvEnvanter.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek eşyayı seçin.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili eşyayı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(
                dgvEnvanter.SelectedRows[0].Cells["Envanter No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string sorgu =
                    "DELETE FROM Envanter WHERE Envanter_id=@id";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Eşya silindi.");
            EnvanterListele();
            AlanlariTemizle();
        }

        private void DgvEnvanter_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvEnvanter.Rows[e.RowIndex];

            string karakter = satir.Cells["Karakter"].Value.ToString();
            string oyuncu = satir.Cells["Oyuncu"].Value.ToString();
            string gorunenAd = karakter + " - " + oyuncu;

            cmbKarakter.Text = gorunenAd;
            txtEsyaAdi.Text = satir.Cells["Eşya Adı"].Value.ToString();
            cmbNadirlik.Text = satir.Cells["Nadirlik"].Value.ToString();
            txtAdet.Text = satir.Cells["Adet"].Value.ToString();
        }

        private void AlanlariTemizle()
        {
            if (cmbKarakter.Items.Count > 0)
                cmbKarakter.SelectedIndex = 0;

            if (cmbNadirlik.Items.Count > 0)
                cmbNadirlik.SelectedIndex = 0;

            txtEsyaAdi.Clear();
            txtAdet.Clear();
            dgvEnvanter.ClearSelection();
        }
    }
}

