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

namespace OKUL_APP
{
    public partial class frmOgretmenler : Form
    {
        public frmOgretmenler()
        {
            InitializeComponent();
        }
        OgretmenlerService ogretmenlerService = new OgretmenlerService();
        DerslerService derslerservice = new DerslerService();
        SehirService sehirService = new SehirService();
        private void frmOgretmenle2_Load(object sender, EventArgs e)
        {
            cmbDers.DataSource = derslerservice.SelectDersler();
            cmbDers.DisplayMember = "ders_ad";
            cmbDers.ValueMember = "ders_id";
            cmbDers.Text = "";

            cmbSehir.DataSource = sehirService.SelectSehirler();
            cmbSehir.DisplayMember = "sehir_ad";
            cmbSehir.ValueMember = "sehir_id";
            cmbSehir.Text = "";

            groupBox1.Visible = true;
            textBox1.Visible = false;
            SelectOgretmenler();

        }
        void SelectOgretmenler()
        {
            grdOgretmenler.DataSource = ogretmenlerService.SelectOgretmenler();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                OgretmenlerModel ogretmenlerModel = new OgretmenlerModel();

                if (txtOgretmenAd.Text != "" && txtOgretmenSoyad.Text != "" && cmbDers.Text != "" && cmbSehir.Text != "" && dtpOgretmenler.Text != "")
                {
                    ogretmenlerModel.ogretmen_ad = txtOgretmenAd.Text;
                    ogretmenlerModel.ogretmen_soyad = txtOgretmenSoyad.Text;
                    ogretmenlerModel.ders_ID = Convert.ToInt32(cmbDers.SelectedValue);
                    ogretmenlerModel.sehir_ID = Convert.ToInt32(cmbSehir.SelectedValue);
                    ogretmenlerModel.dogum_tarihi = dtpOgretmenler.Value;
                    ogretmenlerModel.cinsiyet = rdmErkek.Checked ? true : rdmKadin.Checked ? false : false;
                    ogretmenlerModel.askerlik_durumu = rdmYapti.Checked ? true : rdmYapmadi.Checked ? false : false;

                    ogretmenlerService.InsertOgretmenler(ogretmenlerModel);

                    MessageBox.Show("Ogretmen Kaydedildi");
                }
                lblAd.Visible = false;
                lblSoyad.Visible = false;
                lblDers.Visible = false;
                lblSehir.Visible = false;
                lblDogum.Visible = false;

                if (string.IsNullOrWhiteSpace(txtOgretmenAd.Text))
                {
                    lblAd.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(txtOgretmenSoyad.Text))
                {
                    lblSoyad.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbDers.Text))
                {
                    lblDers.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbSehir.Text))
                {
                    lblSehir.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(dtpOgretmenler.Text))
                {
                    lblDogum.Visible = true;
                }
                SelectOgretmenler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void grdOgretmenler_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {


            textBox1.Text = grdOgretmenler.CurrentRow.Cells[0].Value.ToString();
            txtOgretmenAd.Text = grdOgretmenler.CurrentRow.Cells[1].Value.ToString();
            txtOgretmenSoyad.Text = grdOgretmenler.CurrentRow.Cells[2].Value.ToString();
            cmbDers.Text = grdOgretmenler.CurrentRow.Cells[3].Value.ToString();
            cmbSehir.Text = grdOgretmenler.CurrentRow.Cells[4].Value.ToString();
            dtpOgretmenler.Text = grdOgretmenler.CurrentRow.Cells[5].Value.ToString();

            int cinsiyet = Convert.ToInt32(grdOgretmenler.CurrentRow.Cells[6].Value);
            if (cinsiyet == 1)
            {
                rdmErkek.Checked = true;
                rdmKadin.Checked = false;
            }
            else
            {
                rdmKadin.Checked = true;
                rdmErkek.Checked = false;
            }

            int askerlik = Convert.ToInt32(grdOgretmenler.CurrentRow.Cells[7].Value);
            if (askerlik == 1)
            {
                rdmYapti.Checked = true;
                rdmYapmadi.Checked = false;
            }
            else
            {
                rdmYapmadi.Checked = true;
                rdmYapti.Checked = false;
            }


        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                OgretmenlerModel ogretmenlerModel = new OgretmenlerModel();

                ogretmenlerModel.ogretmen_id = Convert.ToInt32(textBox1.Text);
                ogretmenlerModel.ogretmen_ad = txtOgretmenAd.Text;
                ogretmenlerModel.ogretmen_soyad = txtOgretmenSoyad.Text;
                ogretmenlerModel.ders_ID = Convert.ToInt32(cmbDers.SelectedValue);
                ogretmenlerModel.sehir_ID = Convert.ToInt32(cmbSehir.SelectedValue);
                ogretmenlerModel.dogum_tarihi = dtpOgretmenler.Value;
                ogretmenlerModel.cinsiyet = rdmErkek.Checked ? true : rdmKadin.Checked ? false : false;
                ogretmenlerModel.askerlik_durumu = rdmYapti.Checked ? true : rdmYapmadi.Checked ? false : false;

                ogretmenlerService.UpdateOgretmenler(ogretmenlerModel);
                MessageBox.Show("Ogretmen Bilgileri Guncellendi");

                SelectOgretmenler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            OgretmenlerModel ogretmenlerModel = new OgretmenlerModel();
            ogretmenlerModel.ogretmen_id = Convert.ToInt32(textBox1.Text);

            ogretmenlerService.DeleteOgretmenler(ogretmenlerModel);
            MessageBox.Show("Ogretmen Silindi");

            SelectOgretmenler();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            try
            {
                DialogResult kontrol = MessageBox.Show("Ogretmeni Silmeye Eminmisiniz ", "Silme", MessageBoxButtons.YesNo);
                if (kontrol == DialogResult.Yes)
                {
                    OgretmenlerModel ogretmenlerModel = new OgretmenlerModel();
                    ogretmenlerModel.ogretmen_id = Convert.ToInt32(textBox1.Text);

                    ogretmenlerService.DeleteOgretmenler(ogretmenlerModel);
                    MessageBox.Show("Ogretmen Silindi");

                    SelectOgretmenler();
                    Temizle();
                }
                else
                {
                    SelectOgretmenler();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }


        }

        private void oĞRENCİLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgrenciler frOgrenciler = new frmOgrenciler();
            frOgrenciler.Show();
            this.Hide();
        }

        private void oGRETMENLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgretmenler frOgretmenler = new frmOgretmenler();
            frOgretmenler.Show();
            this.Hide();
        }
        private void Temizle()
        {
            txtOgretmenAd.Text = string.Empty;
            txtOgretmenSoyad.Text = string.Empty;
            textBox1.Text = string.Empty;
            cmbDers.Text = string.Empty;
            cmbSehir.Text = string.Empty;
            dtpOgretmenler.Text = string.Empty;
            rdmErkek.Checked = false;
            rdmKadin.Checked = false;
            rdmYapti.Checked = false;
            rdmYapmadi.Checked = false;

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
