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
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
            YuvarlakKose(btnCikis, 30);
            YuvarlakKose(btnMaclar, 30);
            YuvarlakKose(btnOyuncular, 30);
            YuvarlakKose(btnRaporlar, 30);
            YuvarlakKose(btnSunucular, 30);
            YuvarlakKose(btnTurnuvalar, 30);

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

        private void btnOyuncular_Click(object sender, EventArgs e)
        {
            using (FrmOyuncuYonetimi oyuncuFormu = new FrmOyuncuYonetimi())
            {
                oyuncuFormu.ShowDialog();
            }
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnSunucular_Click(object sender, EventArgs e)
        {
            using (FrmSunucuYonetimi frm = new FrmSunucuYonetimi())
            {
                frm.ShowDialog();
            }
        }

        private void btnMaclar_Click(object sender, EventArgs e)
        {

            using (FrmMacYonetimi frm = new FrmMacYonetimi())
            {
                frm.ShowDialog();
            }
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
                DialogResult sonuc = MessageBox.Show(
              "Uygulamadan çıkmak istediğinize emin misiniz?",
              "Çıkış Onayı",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question
          );

        if (sonuc == DialogResult.Yes)
        {
            Application.Exit();
        }
}
    }
}
