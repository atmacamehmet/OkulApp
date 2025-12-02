using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
    public partial class frmSiniflar : Form
    {
        public frmSiniflar()
        {
            InitializeComponent();
        }
        SiniflarService siniflarService = new SiniflarService();


        private void frmSiniflar_Load(object sender, EventArgs e)
        {
            SelectSiniflar();
            txtId.Visible = false;
        }
        private void SelectSiniflar()
        {
            grdSiniflar.DataSource = siniflarService.SelectSiniflar();

        }
        private void Temizle()
        {
            txtSinifAd.Text = string.Empty;
            txtId.Text = string.Empty;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSinifAd.Text != null)
                {
                    SinifModel sinifModel = new SinifModel();
                    sinifModel.sinif_ad = txtSinifAd.Text;
                    siniflarService.InsertSiniflar(sinifModel);
                    MessageBox.Show("Sinif Kaydedildi");
                }
                if (string.IsNullOrWhiteSpace(txtSinifAd.Text))
                {
                    lblSinifAd.Visible = true;
                }
                SelectSiniflar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SinifModel sinifModel = new SinifModel();
                sinifModel.sinif_id = Convert.ToInt32(txtId.Text);
                sinifModel.sinif_ad = txtSinifAd.Text;
                siniflarService.UpdateSiniflar(sinifModel);
                MessageBox.Show("Sınıf Adı Güncellendi");
                if(string.IsNullOrWhiteSpace(txtSinifAd.Text))
                {
                    lblSinifAd.Visible = true;
                }

                SelectSiniflar();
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
                    SinifModel sinifModel = new SinifModel();
                    sinifModel.sinif_id = Convert.ToInt32(txtId.Text);
                    siniflarService.DeleteSiniflar(sinifModel);
                    MessageBox.Show("Sınıf Kaydı Silindi");
                  
                }
                SelectSiniflar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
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
            frmSinavlar frSinavalar = new frmSinavlar();
            frSinavalar.Show();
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
            this.Hide();
        }

        private void sINIFLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSiniflar frSiniflar= new frmSiniflar();
            frSiniflar.Show();
            this.Hide();
        }

        private void grdSiniflar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtId.Text = grdSiniflar.CurrentRow.Cells[0].Value.ToString();
            txtSinifAd.Text = grdSiniflar.CurrentRow.Cells[1].Value.ToString();
        }

        private void lOGLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoglar frLoglar = new frmLoglar();
            frLoglar.Show();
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
