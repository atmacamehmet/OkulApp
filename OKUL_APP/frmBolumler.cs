using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using OKUL_APP.Service;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OKUL_APP.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace OKUL_APP
{
    public partial class frmBolumler : Form
    {
        public frmBolumler()
        {
            InitializeComponent();
        }
        BolumService bolumService = new BolumService();
        private void frmBolumler_Load(object sender, EventArgs e)
        {
            SelectBolumler();
            lblBolumAd.Visible = false;
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBolumAd != null)
                {
                    BolumModel bolumModel = new BolumModel();
                    bolumModel.bolum_ad = txtBolumAd.Text;
                    bolumService.InsertBolumler(bolumModel);
                    MessageBox.Show("Bölüm Eklendi");

                }
                if (string.IsNullOrWhiteSpace(txtBolumAd.Text))
                {
                    lblBolumAd.Visible = true;
                }
                SelectBolumler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }


        }
        private void SelectBolumler()
        {
            grdBolumler.DataSource= bolumService.SelectBolumler();
        }
        private void Temizle()
        {
            txtBolumAd.Text = string.Empty;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                BolumModel bolumModel = new BolumModel();
                bolumModel.bolum_id = Convert.ToInt32(txtId.Text);
                bolumModel.bolum_ad = txtBolumAd.Text;
                bolumService.UpdateBolumler(bolumModel);
                MessageBox.Show("Bolum Adı Güncellendi");
                if (string.IsNullOrWhiteSpace(txtBolumAd.Text))
                {
                    lblBolumAd.Visible = true;
                }
                SelectBolumler();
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
                    BolumModel bolumModel = new BolumModel();
                    bolumModel.bolum_id = Convert.ToInt32(txtId.Text);
                    bolumService.DeleteBolumler(bolumModel);
                    MessageBox.Show("Bolum Kaydı Silindi");
                }
                SelectBolumler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void grdBolumler_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtId.Text = grdBolumler.CurrentRow.Cells[0].Value.ToString();
            txtBolumAd.Text = grdBolumler.CurrentRow.Cells[1].Value.ToString();
        }

        private void oGRETMENLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgretmenler frmOgretmenler= new frmOgretmenler();
            frmOgretmenler.Show();
            this.Hide();
        }

        private void oĞRENCİLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgrenciler frOgrenciler= new frmOgrenciler();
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

        private void bOLÜMLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBolumler frBolumler = new frmBolumler();
            frBolumler.Show();

        }

        private void sINIFLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSiniflar frSiniflar = new frmSiniflar();
            frSiniflar.Show();
            this.Hide();
        }

        private void lOGLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoglar frLoglar = new frmLoglar();
            frLoglar.Show();
            this.Hide();
        }

        private void sONUCLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSonuclar frmSonuclar = new frmSonuclar();
            frmSonuclar.Show();
            this.Hide();
        }
    }
}
