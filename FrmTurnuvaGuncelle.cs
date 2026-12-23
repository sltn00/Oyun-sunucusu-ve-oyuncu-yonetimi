
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;

namespace OyunSunucusuYonetimi
{
    public partial class FrmTurnuvaGuncelle : Form
    {
        private int turnuvaId;

        private TextBox txtTurnuvaAdi;
        private NumericUpDown nudOdul;
        private DateTimePicker dtpBaslangic;
        private ComboBox cmbKazanan;

        public FrmTurnuvaGuncelle(
            int id,
            string ad,
            decimal odul,
            DateTime tarih,
            int? kazananId)
        {
            InitializeComponent();

            turnuvaId = id;

            TasarimOlustur();

            txtTurnuvaAdi.Text = ad;
            nudOdul.Value = Math.Max(
                nudOdul.Minimum,
                Math.Min(nudOdul.Maximum, odul));

            dtpBaslangic.Value = tarih;

            OyunculariGetir(kazananId);
        }

        private void TasarimOlustur()
        {
            this.Text = "Turnuva Güncelle";
            this.Size = new Size(600, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(25, 35, 55);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblBaslik = new Label();
            lblBaslik.Text = "TURNUVA GÜNCELLE";
            lblBaslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(150, 25);
            lblBaslik.Size = new Size(320, 40);
            Controls.Add(lblBaslik);

            Label lblAd = EtiketOlustur("Turnuva Adı", 100);
            Controls.Add(lblAd);

            txtTurnuvaAdi = new TextBox();
            txtTurnuvaAdi.Location = new Point(180, 100);
            txtTurnuvaAdi.Size = new Size(250, 30);
            Controls.Add(txtTurnuvaAdi);

            Label lblOdul = EtiketOlustur("Ödül Havuzu", 155);
            Controls.Add(lblOdul);

            nudOdul = new NumericUpDown();
            nudOdul.Location = new Point(180, 155);
            nudOdul.Size = new Size(250, 30);
            nudOdul.Maximum = 1000000000;
            nudOdul.DecimalPlaces = 2;
            Controls.Add(nudOdul);

            Label lblTarih = EtiketOlustur("Başlangıç Tarihi", 210);
            Controls.Add(lblTarih);

            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(180, 210);
            dtpBaslangic.Size = new Size(250, 30);
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBaslangic.ShowUpDown = true;
            Controls.Add(dtpBaslangic);

            Label lblKazanan = EtiketOlustur("Kazanan Oyuncu", 265);
            Controls.Add(lblKazanan);

            cmbKazanan = new ComboBox();
            cmbKazanan.Location = new Point(180, 265);
            cmbKazanan.Size = new Size(250, 30);
            cmbKazanan.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbKazanan);

            Button btnGuncelle = ButonOlustur("GÜNCELLE", 180, 335);
            btnGuncelle.Click += BtnGuncelle_Click;
            Controls.Add(btnGuncelle);

            Button btnIptal = ButonOlustur("İPTAL", 340, 335);
            btnIptal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
            Controls.Add(btnIptal);
        }

        private Label EtiketOlustur(string yazi, int y)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.Location = new Point(60, y);
            lbl.Size = new Size(115, 30);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            return lbl;
        }

        private Button ButonOlustur(string yazi, int x, int y)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Location = new Point(x, y);
            btn.Size = new Size(140, 42);
            btn.BackColor = Color.FromArgb(35, 110, 180);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, 38, 38, 90, 180);
            yol.AddArc(btn.Width - 38, 0, 38, 38, 270, 180);
            yol.CloseFigure();

            btn.Region = new Region(yol);

            return btn;
        }

        private void OyunculariGetir(int? kazananId)
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu =
                        "SELECT Oyuncu_id, Kullanici_adi FROM Oyuncu";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow bosSatir = dt.NewRow();
                    bosSatir["Oyuncu_id"] = 0;
                    bosSatir["Kullanici_adi"] = "Kazanan seçilmedi";
                    dt.Rows.InsertAt(bosSatir, 0);

                    cmbKazanan.DataSource = dt;
                    cmbKazanan.DisplayMember = "Kullanici_adi";
                    cmbKazanan.ValueMember = "Oyuncu_id";

                    cmbKazanan.SelectedValue = kazananId ?? 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncular yüklenemedi: " + ex.Message);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTurnuvaAdi.Text))
            {
                MessageBox.Show("Turnuva adı boş bırakılamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        UPDATE Turnuva
                        SET Turnuva_adi = @ad,
                            Odul_Havuzu = @odul,
                            Baslangic_Tarihi = @tarih,
                            Kazanan_Oyuncu_id = @kazanan
                        WHERE Turnuva_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtTurnuvaAdi.Text.Trim());
                        komut.Parameters.AddWithValue("@odul", nudOdul.Value);
                        komut.Parameters.AddWithValue("@tarih", dtpBaslangic.Value);

                        int kazanan = Convert.ToInt32(cmbKazanan.SelectedValue);

                        komut.Parameters.Add("@kazanan", SqlDbType.Int).Value =
                            kazanan == 0 ? (object)DBNull.Value : kazanan;

                        komut.Parameters.AddWithValue("@id", turnuvaId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Turnuva başarıyla güncellendi!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }


        }

        private void FrmTurnuvaGuncelle_Load(object sender, EventArgs e)
        {

        }
    }
}
