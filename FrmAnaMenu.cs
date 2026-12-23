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
            YuvarlakKose(btnBan, 30);
            YuvarlakKose(btnSikayet, 30);
            YuvarlakKose(btnEnvanter, 30);
            YuvarlakKose(btnHiletespit, 30);
            YuvarlakKose(btnGorevler, 30);
            YuvarlakKose(btnMicrotransaction, 30);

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
            private void btnTurnuvalar_Click(object sender, EventArgs e)
    {
        using (FrmTurnuvaYonetimi frm = new FrmTurnuvaYonetimi())
        {
            frm.ShowDialog();
        }
    }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            using (FrmIstatistikRaporlar frm = new FrmIstatistikRaporlar())
            {
                frm.ShowDialog();
            }
        }
        private void btnHiletespit_Click(object sender, EventArgs e)
        {
            using (FrmHileTespit frm = new FrmHileTespit())
            {
                frm.ShowDialog();
            }
        }

        private void btnBan_Click(object sender, EventArgs e)
        {
            using (FrmBanYonetimi frm = new FrmBanYonetimi())
            {
                frm.ShowDialog();
            }
        }
        
        private void btnSikayet_Click(object sender, EventArgs e)
        {
            using (FrmSikayetYonetimi frm = new FrmSikayetYonetimi())
            {
                frm.ShowDialog();
            }
        }
        
        private void btnEnvanter_Click(object sender, EventArgs e)
        {
            using (FrmEnvanterYonetimi frm = new FrmEnvanterYonetimi())
            {
                frm.ShowDialog();
            }
        }
        
        private void btnGorevler_Click(object sender, EventArgs e)
        {
            using (FrmGorevYonetimi frm = new FrmGorevYonetimi())
            {
                frm.ShowDialog();
            }
        }
        
        private void btnMivrotransaction_Click(object sender, EventArgs e)
        {
            using (FrmMicrotransactionYonetimi frm = new FrmMicrotransactionYonetimi())
            {
                frm.ShowDialog();
            }
        }
    }
}
