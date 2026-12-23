
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;

namespace OyunSunucusuYonetimi
{
    public partial class FrmIstatistikRaporlar : Form
    {
        private DataGridView dgvRapor;
        private Label lblBaslik;
        private Label lblBilgi;

        public FrmIstatistikRaporlar()
        {
            InitializeComponent();
            TasarimOlustur();
            OyuncuRaporu();
        }

        private void FrmIstatistikRaporlar_Load(object sender, EventArgs e)
        {
        }

        private void TasarimOlustur()
        {
            Text = "İstatistik ve Raporlar";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(25, 35, 55);
            Font = new Font("Segoe UI", 10);

            lblBaslik = new Label();
            lblBaslik.Text = "İSTATİSTİK VE RAPORLAR";
            lblBaslik.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 25);
            lblBaslik.AutoSize = true;
            Controls.Add(lblBaslik);

            lblBilgi = new Label();
            lblBilgi.Text = "Oyuncu performans raporu";
            lblBilgi.ForeColor = Color.LightGray;
            lblBilgi.Location = new Point(35, 85);
            lblBilgi.AutoSize = true;
            Controls.Add(lblBilgi);

            Button btnOyuncu = ButonOlustur("Oyuncu Performansı", 30, 125);
            btnOyuncu.Click += (s, e) => OyuncuRaporu();

            Button btnElo = ButonOlustur("ELO Sıralaması", 220, 125);
            btnElo.Click += (s, e) => EloRaporu();

            Button btnMac = ButonOlustur("Maç İstatistikleri", 410, 125);
            btnMac.Click += (s, e) => MacRaporu();

            Button btnTurnuva = ButonOlustur("Turnuva Raporları", 600, 125);
            btnTurnuva.Click += (s, e) => TurnuvaRaporu();

            Button btnYenile = ButonOlustur("Yenile", 790, 125);
            btnYenile.Click += (s, e) => OyuncuRaporu();

            Controls.AddRange(new Control[]
            {
                btnOyuncu, btnElo, btnMac, btnTurnuva, btnYenile
            });

            dgvRapor = new DataGridView();
            dgvRapor.Location = new Point(30, 200);
            dgvRapor.Size = new Size(1000, 420);
            dgvRapor.BackgroundColor = Color.White;
            dgvRapor.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRapor.ReadOnly = true;
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.RowHeadersVisible = false;
            dgvRapor.MultiSelect = false;

            Controls.Add(dgvRapor);
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(175, 40);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, 40, 40, 90, 180);
            yol.AddArc(135, 0, 40, 40, 270, 180);
            yol.CloseFigure();
            btn.Region = new Region(yol);

            return btn;
        }

        private void RaporGetir(string sorgu, string baslik)
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRapor.DataSource = dt;
                    lblBilgi.Text = baslik + " | Kayıt sayısı: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Rapor yüklenemedi:\n" + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OyuncuRaporu()
        {
            string sorgu =
                "SELECT O.Kullanici_adi AS [Oyuncu Adı], " +
                "O.ELO_puani AS [ELO Puanı], " +
                "O.Seviye AS [Seviye], " +
                "S.Win_rate AS [Kazanma Oranı], " +
                "S.Ortalama_skor AS [Ortalama Skor], " +
                "S.KDA AS [KDA], " +
                "S.Tarih AS [İstatistik Tarihi] " +
                "FROM Oyuncu O " +
                "LEFT JOIN Stat S ON O.Oyuncu_id = S.Oyuncu_id " +
                "ORDER BY O.ELO_puani DESC";

            RaporGetir(sorgu, "Oyuncu Performansı");
        }

        private void EloRaporu()
        {
            string sorgu =
                "SELECT Oyuncu_id AS [Oyuncu No], " +
                "Kullanici_adi AS [Oyuncu Adı], " +
                "ELO_puani AS [ELO Puanı], " +
                "Seviye AS [Seviye] " +
                "FROM Oyuncu " +
                "ORDER BY ELO_puani DESC";

            RaporGetir(sorgu, "ELO Sıralaması");
        }

        private void MacRaporu()
        {
            string sorgu =
                "SELECT M.Mac_id AS [Maç No], " +
                "S.Sunucu_adi AS [Sunucu], " +
                "M.Baslangic_saati AS [Başlangıç], " +
                "M.Sure AS [Süre], " +
                "M.Kazanan_takim AS [Kazanan Takım], " +
                "COUNT(MO.Oyuncu_id) AS [Oyuncu Sayısı], " +
                "ISNULL(SUM(MO.Öldurme), 0) AS [Toplam Öldürme], " +
                "ISNULL(SUM(MO.Ölum), 0) AS [Toplam Ölüm], " +
                "ISNULL(SUM(MO.Asist), 0) AS [Toplam Asist] " +
                "FROM Mac M " +
                "LEFT JOIN Sunucu S ON M.Sunucu_id = S.Sunucu_id " +
                "LEFT JOIN MacOyuncu MO ON M.Mac_id = MO.Mac_id " +
                "GROUP BY M.Mac_id, S.Sunucu_adi, " +
                "M.Baslangic_saati, M.Sure, M.Kazanan_takim " +
                "ORDER BY M.Baslangic_saati DESC";

            RaporGetir(sorgu, "Maç İstatistikleri");
        }

        private void TurnuvaRaporu()
        {
            string sorgu =
                "SELECT T.Turnuva_id AS [Turnuva No], " +
                "T.Turnuva_adi AS [Turnuva Adı], " +
                "T.Odul_Havuzu AS [Ödül Havuzu], " +
                "T.Baslangic_Tarihi AS [Başlangıç Tarihi], " +
                "O.Kullanici_adi AS [Kazanan Oyuncu] " +
                "FROM Turnuva T " +
                "LEFT JOIN Oyuncu O ON " +
                "T.Kazanan_Oyuncu_id = O.Oyuncu_id " +
                "ORDER BY T.Baslangic_Tarihi DESC";

            RaporGetir(sorgu, "Turnuva Raporları");
        }

       
    }
}

