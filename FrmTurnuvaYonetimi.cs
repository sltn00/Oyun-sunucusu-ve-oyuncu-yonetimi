using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmTurnuvaYonetimi : Form
    {
        TextBox txtTurnuvaAdi, txtArama;
        NumericUpDown nudOdul;
        DateTimePicker dtpBaslangic;
        ComboBox cmbKazanan;
        DataGridView dgvTurnuvalar;

        public FrmTurnuvaYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            OyunculariGetir();
            TurnuvalariListele();
        }

        private void FrmTurnuvaYonetimi_Load(object sender, EventArgs e)
        {

        }

        private void TasarimOlustur()
        {
            Text = "Turnuva Yönetimi";
            Size = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);
            Font = new Font("Segoe UI", 10);

            Label baslik = new Label();
            baslik.Text = "TURNUVA YÖNETİMİ";
            baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(30, 20);
            baslik.AutoSize = true;
            Controls.Add(baslik);

            Controls.Add(Etiket("Turnuva Adı:", 35, 90));
            txtTurnuvaAdi = new TextBox();
            txtTurnuvaAdi.Location = new Point(180, 90);
            txtTurnuvaAdi.Size = new Size(220, 30);
            Controls.Add(txtTurnuvaAdi);

            Controls.Add(Etiket("Ödül Havuzu:", 35, 135));
            nudOdul = new NumericUpDown();
            nudOdul.Location = new Point(180, 135);
            nudOdul.Size = new Size(220, 30);
            nudOdul.Maximum = 100000000;
            nudOdul.DecimalPlaces = 2;
            nudOdul.ThousandsSeparator = true;
            Controls.Add(nudOdul);

            Controls.Add(Etiket("Başlangıç Tarihi:", 35, 180));
            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(180, 180);
            dtpBaslangic.Size = new Size(220, 30);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpBaslangic);

            Controls.Add(Etiket("Kazanan Oyuncu:", 35, 225));
            cmbKazanan = new ComboBox();
            cmbKazanan.Location = new Point(180, 225);
            cmbKazanan.Size = new Size(220, 30);
            cmbKazanan.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbKazanan);

            Button btnEkle = Buton("Turnuva Ekle", 450, 90);
            btnEkle.Click += BtnEkle_Click;
            Controls.Add(btnEkle);

            Button btnGuncelle = Buton("Güncelle", 450, 135);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnSil = Buton("Sil", 450, 180);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            Button btnTemizle = Buton("Temizle", 450, 225);
            btnTemizle.Click += (s, e) => AlanlariTemizle();
            Controls.Add(btnTemizle);

            txtArama = new TextBox();
            txtArama.Location = new Point(700, 90);
            txtArama.Size = new Size(160, 30);
            txtArama.Text = "Turnuva ara...";
            txtArama.ForeColor = Color.Gray;

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Turnuva ara...")
                {
                    txtArama.Clear();
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Turnuva ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };

            Controls.Add(txtArama);

            Button btnAra = Buton("Ara", 700, 135);
            btnAra.Size = new Size(65, 38);
            GraphicsPath yolAra = new GraphicsPath();
            yolAra.AddArc(0, 0, 38, 38, 90, 180);
            yolAra.AddArc(btnAra.Width - 38, 0, 38, 38, 270, 180);
            yolAra.CloseFigure();
            btnAra.Region = new Region(yolAra);
            btnAra.Click += (s, e) => TurnuvalariListele();
            Controls.Add(btnAra);

            Button btnYenile = Buton("Yenile", 785, 135);
            btnYenile.Size = new Size(65, 38);
            GraphicsPath yolYenile = new GraphicsPath();
            yolYenile.AddArc(0, 0, 38, 38, 90, 180);
            yolYenile.AddArc(btnYenile.Width - 38, 0, 38, 38, 270, 180);
            yolYenile.CloseFigure();
            btnYenile.Region = new Region(yolYenile);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Clear();
                txtArama.Text = "Turnuva ara...";
                txtArama.ForeColor = Color.Gray;
                TurnuvalariListele();
            };
            Controls.Add(btnYenile);

            dgvTurnuvalar = new DataGridView();
            dgvTurnuvalar.Location = new Point(30, 300);
            dgvTurnuvalar.Size = new Size(960, 310);
            dgvTurnuvalar.BackgroundColor = Color.White;
            dgvTurnuvalar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTurnuvalar.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTurnuvalar.MultiSelect = false;
            dgvTurnuvalar.ReadOnly = true;
            dgvTurnuvalar.AllowUserToAddRows = false;
            dgvTurnuvalar.RowHeadersVisible = false;
            dgvTurnuvalar.CellClick += DgvTurnuvalar_CellClick;
            Controls.Add(dgvTurnuvalar);
        }

        private Label Etiket(string yazi, int x, int y)
        {
            return new Label
            {
                Text = yazi,
                Location = new Point(x, y),
                ForeColor = Color.White,
                AutoSize = true
            };
        }

        private Button Buton(string yazi, int x, int y)
        {
            Button btn = new Button();

            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(150, 38);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            btn.Region = new Region(
                new GraphicsPath()
            );

            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, 38, 38, 90, 180);
            yol.AddArc(btn.Width - 38, 0, 38, 38, 270, 180);
            yol.CloseFigure();

            btn.Region = new Region(yol);

            return btn;
        }

        private void OyunculariGetir()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        "SELECT Oyuncu_id, Kullanici_adi " +
                        "FROM Oyuncu ORDER BY Kullanici_adi";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow satir = dt.NewRow();
                    satir["Oyuncu_id"] = DBNull.Value;
                    satir["Kullanici_adi"] = "Henüz belirlenmedi";
                    dt.Rows.InsertAt(satir, 0);

                    cmbKazanan.DataSource = dt;
                    cmbKazanan.DisplayMember = "Kullanici_adi";
                    cmbKazanan.ValueMember = "Oyuncu_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncular yüklenemedi: " + ex.Message);
            }
        }

        private void TurnuvalariListele()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        "SELECT T.Turnuva_id AS [Turnuva No], " +
                        "T.Turnuva_adi AS [Turnuva Adı], " +
                        "T.Odul_Havuzu AS [Ödül Havuzu], " +
                        "T.Baslangic_Tarihi AS [Başlangıç Tarihi], " +
                        "O.Kullanici_adi AS [Kazanan Oyuncu] " +
                        "FROM Turnuva T " +
                        "LEFT JOIN Oyuncu O ON " +
                        "T.Kazanan_Oyuncu_id = O.Oyuncu_id";

                    if (!string.IsNullOrWhiteSpace(txtArama.Text) && txtArama.Text != "Turnuva ara...")
                        sorgu += " WHERE T.Turnuva_adi LIKE @arama";

                    sorgu += " ORDER BY T.Turnuva_id DESC";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    if (!string.IsNullOrWhiteSpace(txtArama.Text) && txtArama.Text != "Turnuva ara...")
                        komut.Parameters.AddWithValue(
                            "@arama", "%" + txtArama.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTurnuvalar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Turnuvalar listelenemedi: " + ex.Message);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTurnuvaAdi.Text))
            {
                MessageBox.Show("Turnuva adını giriniz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        "INSERT INTO Turnuva " +
                        "(Turnuva_adi, Odul_Havuzu, Baslangic_Tarihi, Kazanan_Oyuncu_id) " +
                        "VALUES (@ad, @odul, @tarih, @kazanan)";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    ParametreleriEkle(komut);
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Turnuva eklendi.");
                AlanlariTemizle();
                TurnuvalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Turnuva eklenemedi: " + ex.Message);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvTurnuvalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek turnuvayı seçiniz.");
                return;
            }

            int id = Convert.ToInt32(
                dgvTurnuvalar.SelectedRows[0].Cells["Turnuva No"].Value);

            try
            {
                string ad = txtTurnuvaAdi.Text.Trim();
                decimal odul = nudOdul.Value;
                DateTime tarih = dtpBaslangic.Value;

                int? kazananId = null;

                if (cmbKazanan.SelectedValue != null &&
                    cmbKazanan.SelectedValue != DBNull.Value)
                {
                    kazananId = Convert.ToInt32(cmbKazanan.SelectedValue);
                }

                using (FrmTurnuvaGuncelle frm =
                    new FrmTurnuvaGuncelle(id, ad, odul, tarih, kazananId))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        TurnuvalariListele();
                        AlanlariTemizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Turnuva güncelleme ekranı açılamadı: " + ex.Message);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvTurnuvalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek turnuvayı seçiniz.");
                return;
            }

            if (MessageBox.Show("Turnuva silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(
                dgvTurnuvalar.SelectedRows[0].Cells["Turnuva No"].Value);

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    SqlCommand komut = new SqlCommand(
                        "DELETE FROM Turnuva WHERE Turnuva_id=@id", baglanti);

                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Turnuva silindi.");
                AlanlariTemizle();
                TurnuvalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Turnuva silinemedi: " + ex.Message);
            }
        }

        private void ParametreleriEkle(SqlCommand komut)
        {
            komut.Parameters.AddWithValue("@ad", txtTurnuvaAdi.Text.Trim());
            komut.Parameters.AddWithValue("@odul", nudOdul.Value);
            komut.Parameters.AddWithValue("@tarih", dtpBaslangic.Value);

            object kazanan = cmbKazanan.SelectedValue;

            komut.Parameters.AddWithValue(
                "@kazanan",
                kazanan == null || kazanan == DBNull.Value
                    ? (object)DBNull.Value
                    : kazanan);
        }

        private void DgvTurnuvalar_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvTurnuvalar.Rows[e.RowIndex];

            txtTurnuvaAdi.Text =
                satir.Cells["Turnuva Adı"].Value.ToString();

            nudOdul.Value = Convert.ToDecimal(
                satir.Cells["Ödül Havuzu"].Value);

            dtpBaslangic.Value = Convert.ToDateTime(
                satir.Cells["Başlangıç Tarihi"].Value);

            if (satir.Cells["Kazanan Oyuncu"].Value == DBNull.Value)
                cmbKazanan.SelectedIndex = 0;
            else
                cmbKazanan.Text =
                    satir.Cells["Kazanan Oyuncu"].Value.ToString();
        }

        private void AlanlariTemizle()
        {
            txtTurnuvaAdi.Clear();
            nudOdul.Value = 0;
            dtpBaslangic.Value = DateTime.Today;

            if (cmbKazanan.Items.Count > 0)
                cmbKazanan.SelectedIndex = 0;

            dgvTurnuvalar.ClearSelection();
        }
    }
}