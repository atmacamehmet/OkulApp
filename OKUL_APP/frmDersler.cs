using System;
using System.Collections.Generic;
using OKUL_APP.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OKUL_APP.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace OKUL_APP
{
    public partial class frmDersler : Form
    {
        public frmDersler()
        {
            InitializeComponent();
        }
        DerslerService derslerService = new DerslerService();


        private void frmDersler_Load(object sender, EventArgs e)
        {
            txtId.Visible = false;
            lblDersAd.Visible = false;
            SelectDersler();

        }
        private void SelectDersler()
        {
            grdDersler.DataSource = derslerService.SelectDersler();
        }

        private void oGRETMENLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgretmenler frOgretmenler = new frmOgretmenler();
            frOgretmenler.Show();
            this.Hide();
        }

        private void oĞRENCİLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgrenciler frOgrenciler = new frmOgrenciler();
            frOgrenciler.Show();
            this.Hide();
        }

        private void sINAVLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSinavlar frSinavlar = new frmSinavlar();
            frSinavlar.Show();
            this.Hide();
        }

        private void dERSLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDersler frDersler = new frmDersler();
            frDersler.Show();
            this.Hide();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDersAd != null)
                {
                    DerslerModel derslerModel = new DerslerModel();
                    derslerModel.ders_ad = txtDersAd.Text;
                    derslerService.InsertDersler(derslerModel);
                    MessageBox.Show("Ders Kaydedildi");
                }
                if (string.IsNullOrWhiteSpace(txtDersAd.Text))
                {
                    lblDersAd.Visible = true;
                }

                SelectDersler();
                Temizle();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }
        private void Temizle()
        {
            txtDersAd.Text = string.Empty;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                DerslerModel derslerModel = new DerslerModel();
                derslerModel.ders_id = Convert.ToInt32(txtId.Text);
                derslerModel.ders_ad = txtDersAd.Text;
                derslerService.UpdateDersler(derslerModel);
                MessageBox.Show("Ders Güncellendi");

                if (string.IsNullOrWhiteSpace(txtDersAd.Text))
                {
                    lblDersAd.Visible = true;
                }
                SelectDersler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());

            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult kontrol = MessageBox.Show("Sınav Kaydını Silmeye Eminmisiniz ", "Silme", MessageBoxButtons.YesNo);
                if (kontrol == DialogResult.Yes)
                {
                    DerslerModel derslerModel = new DerslerModel();
                    derslerModel.ders_id = Convert.ToInt32(txtId.Text);
                    derslerService.DeleteDersler(derslerModel);
                    MessageBox.Show("Ders Kaydı Silindi");
                }
                SelectDersler();
                Temizle() ; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void grdDersler_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtId.Text = grdDersler.CurrentRow.Cells[0].Value.ToString();
            txtDersAd.Text = grdDersler.CurrentRow.Cells[1].Value.ToString();   
        }

        private void bÖLÜMLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBolumler frBolumler = new frmBolumler();
            frBolumler.Show();
            this.Hide();
        }

        private void sINIFLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSiniflar frSiniflar = new frmSiniflar();
            frSiniflar.Show();
            this.Hide();    
        }

        private void lOGLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoglar frLogalr = new frmLoglar();
            frLogalr.Show();
            this.Hide();
        }

        private void sONUCLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSonuclar frSonuclar = new frmSonuclar();
            frSonuclar.Show();
            this.Hide();
        }
    }
}
