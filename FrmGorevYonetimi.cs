
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmGorevYonetimi : Form
    {
        private TextBox txtGorevAdi;
        private TextBox txtAciklama;
        private TextBox txtOdulXP;
        private TextBox txtArama;
        private ComboBox cmbOyuncu;
        private ComboBox cmbGorev;
        private DataGridView dgvGorevler;

        public FrmGorevYonetimi()
        {
            InitializeComponent();
            TasarimOlustur();
            OyunculariGetir();
            GorevleriGetir();
        }

        private void TasarimOlustur()
        {
            Text = "Görev Yönetimi";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);

            Label lblBaslik = new Label();
            lblBaslik.Text = "GÖREV YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.AutoSize = true;
            Controls.Add(lblBaslik);

            EtiketOlustur("Görev Adı", 35, 85);
            txtGorevAdi = AlanOlustur(35, 115, 280);

            EtiketOlustur("Açıklama", 35, 155);
            txtAciklama = AlanOlustur(35, 185, 280);

            EtiketOlustur("Ödül XP", 35, 225);
            txtOdulXP = AlanOlustur(35, 255, 280);

            Button btnEkle = ButonOlustur("Görev Ekle", 350, 115);
            btnEkle.Click += BtnEkle_Click;
            Controls.Add(btnEkle);

            Button btnGuncelle = ButonOlustur("Güncelle", 350, 160);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnSil = ButonOlustur("Sil", 350, 205);
            btnSil.Click += BtnSil_Click;
            Controls.Add(btnSil);

            EtiketOlustur("Oyuncuya Görev Ata", 620, 85);
            cmbOyuncu = ComboOlustur(620, 115, 300);

            EtiketOlustur("Atanacak Görev", 620, 155);
            cmbGorev = ComboOlustur(620, 185, 300);

            Button btnAta = ButonOlustur("Görev Ata", 620, 230);
            btnAta.Click += BtnAta_Click;
            Controls.Add(btnAta);

            Button btnTamamla = ButonOlustur("Tamamlandı İşaretle", 790, 230);
            btnTamamla.Size = new Size(170, 38);
            btnTamamla.Click += BtnTamamla_Click;
            Controls.Add(btnTamamla);

            txtArama = new TextBox();
            txtArama.Location = new Point(35, 325);
            txtArama.Size = new Size(280, 30);
            txtArama.Font = new Font("Segoe UI", 10);
            txtArama.Text = "Görev ara...";
            txtArama.ForeColor = Color.Gray;
            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Görev ara...")
                {
                    txtArama.Text = "";
                    txtArama.ForeColor = Color.Black;
                }
            };
            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Görev ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };
            Controls.Add(txtArama);

            Button btnAra = ButonOlustur("Ara", 330, 322);
            btnAra.Click += (s, e) => GorevleriGetir();
            Controls.Add(btnAra);

            Button btnYenile = ButonOlustur("Yenile", 445, 322);
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = "Görev ara...";
                txtArama.ForeColor = Color.Gray;
                GorevleriGetir();
            };
            Controls.Add(btnYenile);

            dgvGorevler = new DataGridView();
            dgvGorevler.Location = new Point(35, 375);
            dgvGorevler.Size = new Size(950, 250);
            dgvGorevler.BackgroundColor = Color.White;
            dgvGorevler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGorevler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGorevler.MultiSelect = false;
            dgvGorevler.ReadOnly = true;
            dgvGorevler.AllowUserToAddRows = false;
            dgvGorevler.CellClick += DgvGorevler_CellClick;
            Controls.Add(dgvGorevler);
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

        private void GorevleriGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            {
                string arama = txtArama.Text == "Görev ara..." ? "" : txtArama.Text.Trim();

                string sorgu = @"
                    SELECT G.Gorev_id AS [Görev No],
                           G.Gorev_adi AS [Görev Adı],
                           G.Aciklama AS [Açıklama],
                           G.Odul_XP AS [Ödül XP],
                           COUNT(OG.Oyuncu_id) AS [Atanan Oyuncu Sayısı],
                           SUM(CASE WHEN OG.Tamamlandi_Mi = 1 THEN 1 ELSE 0 END) AS [Tamamlanan]
                    FROM Gorev G
                    LEFT JOIN OyuncuGorev OG ON G.Gorev_id = OG.Gorev_id
                    WHERE G.Gorev_adi LIKE @arama
                    GROUP BY G.Gorev_id, G.Gorev_adi, G.Aciklama, G.Odul_XP
                    ORDER BY G.Gorev_id DESC";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@arama", "%" + arama + "%");

                    DataTable tablo = new DataTable();
                    tablo.Load(komut.ExecuteReader());
                    dgvGorevler.DataSource = tablo;
                }

                using (SqlCommand komut = new SqlCommand(
                    "SELECT Gorev_id, Gorev_adi FROM Gorev ORDER BY Gorev_adi", baglanti))
                {
                    DataTable tablo = new DataTable();
                    tablo.Load(komut.ExecuteReader());

                    cmbGorev.DataSource = tablo;
                    cmbGorev.DisplayMember = "Gorev_adi";
                    cmbGorev.ValueMember = "Gorev_id";
                    cmbGorev.SelectedIndex = -1;
                }
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGorevAdi.Text) ||
                string.IsNullOrWhiteSpace(txtOdulXP.Text))
            {
                MessageBox.Show("Görev adı ve ödül XP alanlarını doldurun.");
                return;
            }

            if (!int.TryParse(txtOdulXP.Text, out int xp) || xp < 0)
            {
                MessageBox.Show("Ödül XP sıfır veya pozitif bir tam sayı olmalıdır.");
                return;
            }

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                "INSERT INTO Gorev (Gorev_adi, Aciklama, Odul_XP) VALUES (@ad, @aciklama, @xp)", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", txtGorevAdi.Text.Trim());
                komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                komut.Parameters.AddWithValue("@xp", xp);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Görev eklendi.");
            AlanlariTemizle();
            GorevleriGetir();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvGorevler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek görevi seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGorevAdi.Text) ||
                !int.TryParse(txtOdulXP.Text, out int xp) || xp < 0)
            {
                MessageBox.Show("Görev adı ve geçerli ödül XP girin.");
                return;
            }

            int id = Convert.ToInt32(dgvGorevler.SelectedRows[0].Cells["Görev No"].Value);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                "UPDATE Gorev SET Gorev_adi=@ad, Aciklama=@aciklama, Odul_XP=@xp WHERE Gorev_id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", txtGorevAdi.Text.Trim());
                komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                komut.Parameters.AddWithValue("@xp", xp);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Görev güncellendi.");
            AlanlariTemizle();
            GorevleriGetir();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvGorevler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek görevi seçin.");
                return;
            }

            int id = Convert.ToInt32(dgvGorevler.SelectedRows[0].Cells["Görev No"].Value);

            DialogResult cevap = MessageBox.Show(
                "Bu görevi ve oyunculara atanmış kayıtlarını silmek istiyor musunuz?",
                "Görev Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes) return;

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlTransaction islem = baglanti.BeginTransaction())
            {
                try
                {
                    using (SqlCommand komut = new SqlCommand(
                        "DELETE FROM OyuncuGorev WHERE Gorev_id=@id", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@id", id);
                        komut.ExecuteNonQuery();
                    }

                    using (SqlCommand komut = new SqlCommand(
                        "DELETE FROM Gorev WHERE Gorev_id=@id", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@id", id);
                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }

            MessageBox.Show("Görev silindi.");
            AlanlariTemizle();
            GorevleriGetir();
        }

        private void BtnAta_Click(object sender, EventArgs e)
        {
            if (cmbOyuncu.SelectedValue == null || cmbGorev.SelectedValue == null)
            {
                MessageBox.Show("Oyuncu ve görev seçin.");
                return;
            }

            int oyuncuId = Convert.ToInt32(cmbOyuncu.SelectedValue);
            int gorevId = Convert.ToInt32(cmbGorev.SelectedValue);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand kontrol = new SqlCommand(
                "SELECT COUNT(*) FROM OyuncuGorev WHERE Oyuncu_id=@oyuncu AND Gorev_id=@gorev", baglanti))
            {
                kontrol.Parameters.AddWithValue("@oyuncu", oyuncuId);
                kontrol.Parameters.AddWithValue("@gorev", gorevId);

                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Bu görev oyuncuya zaten atanmış.");
                    return;
                }

                using (SqlCommand komut = new SqlCommand(
                    "INSERT INTO OyuncuGorev (Oyuncu_id, Gorev_id, Tamamlandi_Mi, Tamamlanma_Tarihi) VALUES (@oyuncu, @gorev, 0, NULL)", baglanti))
                {
                    komut.Parameters.AddWithValue("@oyuncu", oyuncuId);
                    komut.Parameters.AddWithValue("@gorev", gorevId);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Görev oyuncuya atandı.");
            GorevleriGetir();
        }

        private void BtnTamamla_Click(object sender, EventArgs e)
        {
            if (dgvGorevler.SelectedRows.Count == 0 ||
                cmbOyuncu.SelectedValue == null)
            {
                MessageBox.Show("Görev listesinden bir görev ve oyuncu seçin.");
                return;
            }

            int gorevId = Convert.ToInt32(dgvGorevler.SelectedRows[0].Cells["Görev No"].Value);
            int oyuncuId = Convert.ToInt32(cmbOyuncu.SelectedValue);

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand komut = new SqlCommand(
                @"UPDATE OyuncuGorev
                  SET Tamamlandi_Mi=1, Tamamlanma_Tarihi=GETDATE()
                  WHERE Oyuncu_id=@oyuncu AND Gorev_id=@gorev", baglanti))
            {
                komut.Parameters.AddWithValue("@oyuncu", oyuncuId);
                komut.Parameters.AddWithValue("@gorev", gorevId);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Bu görev seçilen oyuncuya atanmış değil.");
                    return;
                }
            }

            MessageBox.Show("Görev tamamlandı olarak işaretlendi.");
            GorevleriGetir();
        }

        private void DgvGorevler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvGorevler.Rows[e.RowIndex];

            txtGorevAdi.Text = satir.Cells["Görev Adı"].Value.ToString();
            txtAciklama.Text = satir.Cells["Açıklama"].Value == DBNull.Value
                ? ""
                : satir.Cells["Açıklama"].Value.ToString();
            txtOdulXP.Text = satir.Cells["Ödül XP"].Value.ToString();
        }

        private void AlanlariTemizle()
        {
            txtGorevAdi.Clear();
            txtAciklama.Clear();
            txtOdulXP.Clear();
            cmbOyuncu.SelectedIndex = -1;
            cmbGorev.SelectedIndex = -1;
        }
    }
}
