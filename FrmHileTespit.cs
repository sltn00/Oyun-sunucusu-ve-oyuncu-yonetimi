
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunSunucusuYonetimi
{
    public partial class FrmHileTespit : Form
    {
        private TextBox txtArama;
        private DataGridView dgvHile;
        private Label lblToplam;
        private Label lblSupheli;

        public FrmHileTespit()
        {
            InitializeComponent();
            TasarimOlustur();
            HileAnaliziYap();
        }

        private void TasarimOlustur()
        {
            Text = "Hile Tespit ve Performans Analizi";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);

            Label baslik = new Label();
            baslik.Text = "HİLE TESPİT VE PERFORMANS ANALİZİ";
            baslik.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(30, 20);
            baslik.AutoSize = true;
            Controls.Add(baslik);

            lblToplam = new Label();
            lblToplam.Location = new Point(35, 85);
            lblToplam.Size = new Size(250, 30);
            lblToplam.ForeColor = Color.White;
            lblToplam.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(lblToplam);

            lblSupheli = new Label();
            lblSupheli.Location = new Point(320, 85);
            lblSupheli.Size = new Size(300, 30);
            lblSupheli.ForeColor = Color.Orange;
            lblSupheli.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(lblSupheli);

            txtArama = new TextBox();
            txtArama.Location = new Point(35, 145);
            txtArama.Size = new Size(300, 30);
            txtArama.Font = new Font("Segoe UI", 10);
            txtArama.Text = "Oyuncu adı ara...";
            txtArama.ForeColor = Color.Gray;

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

            Controls.Add(txtArama);

            Button btnAra = ButonOlustur("Ara", 350, 140);
            btnAra.Click += (s, e) => HileAnaliziYap();
            Controls.Add(btnAra);

            Button btnTumOyuncular = ButonOlustur("Tüm Oyuncular", 450, 140);
            btnTumOyuncular.Click += (s, e) =>
            {
                txtArama.Text = "Oyuncu adı ara...";
                txtArama.ForeColor = Color.Gray;
                HileAnaliziYap();
            };
            Controls.Add(btnTumOyuncular);

            Button btnSupheliler = ButonOlustur("Şüphelileri Göster", 650, 140);
            btnSupheliler.Size = new Size(190, 38);
            btnSupheliler.Click += (s, e) => SuphelileriGoster();
            Controls.Add(btnSupheliler);

            Button btnYenile = ButonOlustur("Yenile", 850, 140);
            btnYenile.Size = new Size(130, 38);
            btnYenile.Click += (s, e) => HileAnaliziYap();
            Controls.Add(btnYenile);

            dgvHile = new DataGridView();
            dgvHile.Location = new Point(35, 210);
            dgvHile.Size = new Size(950, 400);
            dgvHile.BackgroundColor = Color.White;
            dgvHile.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvHile.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvHile.MultiSelect = false;
            dgvHile.ReadOnly = true;
            dgvHile.AllowUserToAddRows = false;
            dgvHile.RowHeadersVisible = false;
            Controls.Add(dgvHile);

            Label aciklama = new Label();
            aciklama.Text =
                "Not: Şüpheli olarak işaretlenen oyuncuların performansı incelenmelidir. Bu sonuç kesin hile kanıtı değildir.";
            aciklama.Location = new Point(35, 625);
            aciklama.Size = new Size(950, 35);
            aciklama.ForeColor = Color.LightGray;
            aciklama.Font = new Font("Segoe UI", 9);
            Controls.Add(aciklama);
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(90, 38);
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

        private void HileAnaliziYap()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT
                            O.Oyuncu_id AS [Oyuncu No],
                            O.Kullanici_adi AS [Oyuncu Adı],
                            SUM(MO.Öldurme) AS [Toplam Öldürme],
                            SUM(MO.Ölum) AS [Toplam Ölüm],
                            SUM(MO.Asist) AS [Toplam Asist],
                            CAST(
                                (SUM(CAST(MO.Öldurme AS FLOAT)) +
                                 SUM(CAST(MO.Asist AS FLOAT))) /
                                NULLIF(SUM(CAST(MO.Ölum AS FLOAT)), 0)
                                AS DECIMAL(10,2)
                            ) AS [KDA],
                            CASE
                                WHEN SUM(MO.Öldurme) >= 20
                                 AND
                                 (
                                    SUM(MO.Öldurme) +
                                    SUM(MO.Asist)
                                 ) / NULLIF(
                                    CAST(SUM(MO.Ölum) AS FLOAT), 0
                                 ) >= 5
                                THEN 'İncelenmeli'
                                ELSE 'Normal'
                            END AS [Analiz Sonucu]
                        FROM Oyuncu O
                        INNER JOIN MacOyuncu MO
                            ON O.Oyuncu_id = MO.Oyuncu_id
                        WHERE O.Kullanici_adi LIKE @arama
                        GROUP BY O.Oyuncu_id, O.Kullanici_adi
                        ORDER BY SUM(MO.Öldurme) DESC";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    string arama =
                        txtArama.Text == "Oyuncu adı ara..."
                        ? "" : txtArama.Text.Trim();

                    komut.Parameters.AddWithValue(
                        "@arama", "%" + arama + "%");

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvHile.DataSource = dt;

                    int supheliSayisi = 0;

                    foreach (DataRow satir in dt.Rows)
                    {
                        if (satir["Analiz Sonucu"].ToString() ==
                            "İncelenmeli")
                        {
                            supheliSayisi++;
                        }
                    }

                    lblToplam.Text =
                        "Toplam Oyuncu: " + dt.Rows.Count;

                    lblSupheli.Text =
                        "İncelenmesi Gereken: " + supheliSayisi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hile analizi sırasında hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SuphelileriGoster()
        {
            HileAnaliziYap();

            if (dgvHile.DataSource == null)
                return;

            DataTable dt = (DataTable)dgvHile.DataSource;
            DataView gorunum = dt.DefaultView;

            gorunum.RowFilter = "[Analiz Sonucu] = 'İncelenmeli'";
            dgvHile.DataSource = gorunum;
        }
    }
}

