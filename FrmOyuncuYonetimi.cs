using Microsoft.Data.SqlClient;
using OyunSunucuYonetimi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OyunSunucusuYonetimi
{
    public partial class FrmOyuncuYonetimi : Form
    {
        public FrmOyuncuYonetimi()
        {
            InitializeComponent();
            OyunculariListele();
          
            YuvarlakKose(btnOyuncuEkle, 20);
            YuvarlakKose(btnOyuncuGuncelle, 20);
            YuvarlakKose(btnOyuncuSil, 20);
            YuvarlakKose(btnAra, 40);
            YuvarlakKose(btnYenile, 40);
            txtArama.Text = "Kullanıcı adı ara...";
            txtArama.ForeColor = Color.Gray;

            txtArama.Enter += (s, e) =>
            {
                if (txtArama.Text == "Kullanıcı adı ara...")
                {
                    txtArama.Text = "";
                    txtArama.ForeColor = Color.Black;
                }
            };

            txtArama.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text = "Kullanıcı adı ara...";
                    txtArama.ForeColor = Color.Gray;
                }
            };
        }

        private void YuvarlakKose(Control kontrol, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(kontrol.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(kontrol.Width - radius,
                kontrol.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, kontrol.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();
            kontrol.Region = new Region(path);
        }

        private void OyunculariListele()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                        SELECT Oyuncu_id, Kullanici_adi, Email,
                               ELO_puani, Seviye
                        FROM Oyuncu";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvOyuncular.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FrmOyuncuYonetimi_Load(object sender, EventArgs e)
        {
        }

        private void btnOyuncuEkle_Click(object sender, EventArgs e)
        {
            FrmOyuncuEkle frm = new FrmOyuncuEkle();

            frm.ShowDialog();

           
            OyunculariListele();
        }

        

        private void btnOyuncuSil_Click_1(object sender, EventArgs e)
        {
            if (dgvOyuncular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz oyuncuyu seçin.");
                return;
            }

            int oyuncuId = Convert.ToInt32(
                dgvOyuncular.SelectedRows[0].Cells["Oyuncu_id"].Value
            );

            DialogResult cevap = MessageBox.Show(
                "Seçilen oyuncuyu silmek istediğinize emin misiniz?",
                "Oyuncu Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = "DELETE FROM Oyuncu WHERE Oyuncu_id = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", oyuncuId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oyuncu başarıyla silindi.");
                OyunculariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncu silinemedi: " + ex.Message);
            }
        }

        private void btnOyuncuGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOyuncular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz oyuncuyu seçin.");
                return;
            }

            DataGridViewRow satir = dgvOyuncular.SelectedRows[0];

            int id = Convert.ToInt32(satir.Cells["Oyuncu_id"].Value);
            string kullaniciAdi = satir.Cells["Kullanici_adi"].Value.ToString();
            string email = satir.Cells["Email"].Value.ToString();
            int elo = Convert.ToInt32(satir.Cells["ELO_puani"].Value);
            int seviye = Convert.ToInt32(satir.Cells["Seviye"].Value);

            using (FrmOyuncuGuncelle frm = new FrmOyuncuGuncelle(
                id, kullaniciAdi, email, elo, seviye))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    OyunculariListele();
                }
            }
        }
        private void OyuncuAra()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiAc())
                {
                    string sorgu = @"
                SELECT Oyuncu_id, Kullanici_adi, Email,
                       ELO_puani, Seviye
                FROM Oyuncu
                WHERE Kullanici_adi LIKE @arama";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        string arama = txtArama.Text.Trim();

                        if (arama == "Kullanıcı adı ara...")
                            arama = "";

                        komut.Parameters.AddWithValue("@arama", "%" + arama + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(komut))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);
                            dgvOyuncular.DataSource = tablo;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
        }
        

      

        private void btnAra_Click_1(object sender, EventArgs e)
        {
            OyuncuAra();
        }

        private void btnYenile_Click_1(object sender, EventArgs e)
        {
            txtArama.Clear();
            OyunculariListele();
        }

       
    }
}