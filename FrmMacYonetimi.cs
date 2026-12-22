using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System.Drawing.Drawing2D;

namespace OyunSunucusuYonetimi
{
    public partial class FrmMacYonetimi : Form
    {
        private ComboBox cmbSunucu;
        private ComboBox cmbSezon;
        private DateTimePicker dtpBaslangic;
        private NumericUpDown nudSure;
        private TextBox txtKazanan;
        private TextBox txtArama;
        private DataGridView dgvMaclar;

        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnAra;
        private Button btnYenile;
        private Button btnTemizle;

        private int seciliMacId = 0;
        public FrmMacYonetimi()
        {
            InitializeComponent();
            InitializeComponent();
            TasarimOlustur();
            SunucuVeSezonlariGetir();
            MaclariListele();
        }

        private void TasarimOlustur()
        {
            this.Text = "Maç Yönetimi";
            this.Size = new Size(1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 35, 55);

            Label lblBaslik = new Label();
            lblBaslik.Text = "MAÇ YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.AutoSize = true;
            Controls.Add(lblBaslik);

            Label lblSunucu = EtiketOlustur("Sunucu Seç:", 35, 90);
            Label lblSezon = EtiketOlustur("Sezon Seç:", 35, 140);
            Label lblTarih = EtiketOlustur("Maç Tarihi:", 35, 190);
            Label lblSure = EtiketOlustur("Maç Süresi (dk):", 35, 240);
            Label lblKazanan = EtiketOlustur("Kazanan Takım:", 35, 290);
            Controls.AddRange(new Control[]
                {
                    lblSunucu,
                    lblSezon,
                    lblTarih,
                    lblSure,
                    lblKazanan
                });

            cmbSunucu = new ComboBox();
            cmbSunucu.Location = new Point(190, 90);
            cmbSunucu.Size = new Size(220, 30);
            cmbSunucu.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbSunucu);

            cmbSezon = new ComboBox();
            cmbSezon.Location = new Point(190, 140);
            cmbSezon.Size = new Size(220, 30);
            cmbSezon.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbSezon);

            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(190, 190);
            dtpBaslangic.Size = new Size(220, 30);
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            Controls.Add(dtpBaslangic);

            nudSure = new NumericUpDown();
            nudSure.Location = new Point(190, 240);
            nudSure.Size = new Size(220, 30);
            nudSure.Minimum = 1;
            nudSure.Maximum = 10000;
            nudSure.Value = 30;
            Controls.Add(nudSure);

            txtKazanan = MetinKutusuOlustur(190, 290, 220);
            Controls.Add(txtKazanan);

            btnEkle = ButonOlustur("Ekle", 450, 90);
            btnGuncelle = ButonOlustur("Güncelle", 450, 140);
            btnSil = ButonOlustur("Sil", 450, 190);
            btnTemizle = ButonOlustur("Temizle", 450, 240);

            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += (s, e) => AlanlariTemizle();

            Controls.AddRange(new Control[]
            {
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

            txtArama = MetinKutusuOlustur(35, 370, 250);
            txtArama.Text = "Kazanan takım ara...";
            txtArama.ForeColor = Color.Gray;

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Kazanan takım ara...")
                {
                    txtArama.Text = "";
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Kazanan takım ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };

            Controls.Add(txtArama);

            btnAra = ButonOlustur("Ara", 310, 370);
            btnYenile = ButonOlustur("Yenile", 430, 370);

            btnAra.Click += (s, e) => MaclariListele(true);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Kazanan takım ara...";
                txtArama.ForeColor = Color.Gray;
                MaclariListele();
                AlanlariTemizle();
            };

            Controls.AddRange(new Control[] { btnAra, btnYenile });

            dgvMaclar = new DataGridView();
            dgvMaclar.Location = new Point(35, 420);
            dgvMaclar.Size = new Size(1000, 230);
            dgvMaclar.BackgroundColor = Color.White;
            dgvMaclar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaclar.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvMaclar.MultiSelect = false;
            dgvMaclar.ReadOnly = true;
            dgvMaclar.AllowUserToAddRows = false;
            dgvMaclar.CellClick += dgvMaclar_CellClick;

            Controls.Add(dgvMaclar);
        }

        private Label EtiketOlustur(string yazi, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(140, 30);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            return lbl;
        }

        private TextBox MetinKutusuOlustur(int x, int y, int genislik)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(genislik, 30);
            txt.Font = new Font("Segoe UI", 10);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            return txt;
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(110, 35);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(btn.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(btn.Width - 20, btn.Height - 20,
                20, 20, 0, 90);
            path.AddArc(0, btn.Height - 20,
                20, 20, 90, 90);
            path.CloseFigure();

            btn.Region = new Region(path);
            return btn;
        }

        private void SunucuVeSezonlariGetir()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    SqlDataAdapter sunucuAdapter = new SqlDataAdapter(
                        "SELECT Sunucu_id, Sunucu_adi FROM Sunucu",
                        baglanti);

                    DataTable sunucuTablo = new DataTable();
                    sunucuAdapter.Fill(sunucuTablo);

                    cmbSunucu.DataSource = sunucuTablo;
                    cmbSunucu.DisplayMember = "Sunucu_adi";
                    cmbSunucu.ValueMember = "Sunucu_id";

                    SqlDataAdapter sezonAdapter = new SqlDataAdapter(
                        "SELECT Sezon_id, Sezon_adi FROM Sezon",
                        baglanti);

                    DataTable sezonTablo = new DataTable();
                    sezonAdapter.Fill(sezonTablo);

                    cmbSezon.DataSource = sezonTablo;
                    cmbSezon.DisplayMember = "Sezon_adi";
                    cmbSezon.ValueMember = "Sezon_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu ve sezon bilgileri alınamadı: " +
                    ex.Message);
            }
        }

        private void MaclariListele(bool arama = false)
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        @"SELECT M.Mac_id,
                          M.Sunucu_id,
                          S.Sunucu_adi,
                          M.Sezon_id,
                          Z.Sezon_adi,
                          M.Baslangic_saati,
                          M.Sure,
                          M.Kazanan_takim
                          FROM Mac M
                          LEFT JOIN Sunucu S
                          ON M.Sunucu_id = S.Sunucu_id
                          LEFT JOIN Sezon Z
                          ON M.Sezon_id = Z.Sezon_id";

                    if (arama && txtArama.Text != "Kazanan takım ara..."
                        && !string.IsNullOrWhiteSpace(txtArama.Text))
                    {
                        sorgu += " WHERE M.Kazanan_takim LIKE @arama";
                    }

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    if (sorgu.Contains("@arama"))
                    {
                        komut.Parameters.AddWithValue(
                            "@arama", "%" + txtArama.Text.Trim() + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvMaclar.DataSource = tablo;

                    if (dgvMaclar.Columns.Contains("Mac_id"))
                        dgvMaclar.Columns["Mac_id"].HeaderText = "Maç No";

                    if (dgvMaclar.Columns.Contains("Sunucu_id"))
                        dgvMaclar.Columns["Sunucu_id"].Visible = false;

                    if (dgvMaclar.Columns.Contains("Sezon_id"))
                        dgvMaclar.Columns["Sezon_id"].Visible = false;

                    if (dgvMaclar.Columns.Contains("Sunucu_adi"))
                        dgvMaclar.Columns["Sunucu_adi"].HeaderText = "Sunucu";

                    if (dgvMaclar.Columns.Contains("Sezon_adi"))
                        dgvMaclar.Columns["Sezon_adi"].HeaderText = "Sezon";

                    if (dgvMaclar.Columns.Contains("Baslangic_saati"))
                        dgvMaclar.Columns["Baslangic_saati"].HeaderText =
                            "Başlangıç";

                    if (dgvMaclar.Columns.Contains("Sure"))
                        dgvMaclar.Columns["Sure"].HeaderText = "Süre (dk)";

                    if (dgvMaclar.Columns.Contains("Kazanan_takim"))
                        dgvMaclar.Columns["Kazanan_takim"].HeaderText =
                            "Kazanan Takım";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Maçlar listelenemedi: " + ex.Message);
            }
        }

        private bool AlanlariKontrolEt()
        {
            if (cmbSunucu.SelectedValue == null ||
                cmbSezon.SelectedValue == null)
            {
                MessageBox.Show("Önce sunucu ve sezon eklemelisin.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKazanan.Text))
            {
                MessageBox.Show("Kazanan takım alanını doldur.");
                return false;
            }

            if (txtKazanan.Text.Trim().Length > 20)
            {
                MessageBox.Show("Kazanan takım en fazla 20 karakter olabilir.");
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
                    string sorgu =
                        @"INSERT INTO Mac
                        (Sunucu_id, Sezon_id, Baslangic_saati,
                         Sure, Kazanan_takim)
                        VALUES
                        (@sunucu, @sezon, @tarih, @sure, @kazanan)";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue(
                        "@sunucu", cmbSunucu.SelectedValue);
                    komut.Parameters.AddWithValue(
                        "@sezon", cmbSezon.SelectedValue);
                    komut.Parameters.AddWithValue(
                        "@tarih", dtpBaslangic.Value);
                    komut.Parameters.AddWithValue(
                        "@sure", nudSure.Value);
                    komut.Parameters.AddWithValue(
                        "@kazanan", txtKazanan.Text.Trim());

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Maç başarıyla eklendi.");
                MaclariListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Maç eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMacId == 0)
            {
                MessageBox.Show("Lütfen listeden bir maç seç.");
                return;
            }

            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        @"UPDATE Mac SET
                        Sunucu_id = @sunucu,
                        Sezon_id = @sezon,
                        Baslangic_saati = @tarih,
                        Sure = @sure,
                        Kazanan_takim = @kazanan
                        WHERE Mac_id = @id";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue(
                        "@sunucu", cmbSunucu.SelectedValue);
                    komut.Parameters.AddWithValue(
                        "@sezon", cmbSezon.SelectedValue);
                    komut.Parameters.AddWithValue(
                        "@tarih", dtpBaslangic.Value);
                    komut.Parameters.AddWithValue(
                        "@sure", nudSure.Value);
                    komut.Parameters.AddWithValue(
                        "@kazanan", txtKazanan.Text.Trim());
                    komut.Parameters.AddWithValue("@id", seciliMacId);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Maç güncellendi.");
                MaclariListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Maç güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMacId == 0)
            {
                MessageBox.Show("Silmek için listeden bir maç seç.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili maçı ve maça bağlı oyuncu kayıtlarını silmek istiyor musun?",
                "Maç Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        SqlCommand oyunculariSil = new SqlCommand(
                            "DELETE FROM MacOyuncu WHERE Mac_id = @id",
                            baglanti, islem);

                        oyunculariSil.Parameters.AddWithValue("@id", seciliMacId);
                        oyunculariSil.ExecuteNonQuery();

                        SqlCommand maciSil = new SqlCommand(
                            "DELETE FROM Mac WHERE Mac_id = @id",
                            baglanti, islem);

                        maciSil.Parameters.AddWithValue("@id", seciliMacId);
                        maciSil.ExecuteNonQuery();

                        islem.Commit();

                        MessageBox.Show("Maç ve bağlı oyuncu kayıtları silindi.");
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }

                MaclariListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi başarısız: " + ex.Message);
            }
        }

        private void dgvMaclar_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvMaclar.Rows[e.RowIndex];

            seciliMacId = Convert.ToInt32(satir.Cells["Mac_id"].Value);

            cmbSunucu.SelectedValue =
                Convert.ToInt32(satir.Cells["Sunucu_id"].Value);

            cmbSezon.SelectedValue =
                Convert.ToInt32(satir.Cells["Sezon_id"].Value);

            if (satir.Cells["Baslangic_saati"].Value != DBNull.Value)
                dtpBaslangic.Value =
                    Convert.ToDateTime(satir.Cells["Baslangic_saati"].Value);

            if (satir.Cells["Sure"].Value != DBNull.Value)
                nudSure.Value = Math.Max(1, Math.Min(10000,
                    Convert.ToInt32(satir.Cells["Sure"].Value)));

            txtKazanan.Text =
                satir.Cells["Kazanan_takim"].Value == DBNull.Value
                ? ""
                : satir.Cells["Kazanan_takim"].Value.ToString();
        }

        private void AlanlariTemizle()
        {
            seciliMacId = 0;

            txtKazanan.Clear();
            nudSure.Value = 30;
            dtpBaslangic.Value = DateTime.Now;

            if (cmbSunucu.Items.Count > 0)
                cmbSunucu.SelectedIndex = 0;

            if (cmbSezon.Items.Count > 0)
                cmbSezon.SelectedIndex = 0;

            dgvMaclar.ClearSelection();
        }
        private void FrmMacYonetimi_Load(object sender, EventArgs e)
        {

        }
    }
}
