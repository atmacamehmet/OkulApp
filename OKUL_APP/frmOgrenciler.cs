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
    public partial class frmOgrenciler : Form
    {
        public frmOgrenciler()
        {
            InitializeComponent();
        }




        OgrencilerService ogrencilerService = new OgrencilerService();
        SehirService sehirService = new SehirService();
        BolumService bolumService = new BolumService();


        private void frmOgrenciler_Load(object sender, EventArgs e)
        {
            cmbBolum.DataSource = bolumService.SelectBolumler();
            cmbBolum.DisplayMember = "bolum_ad";
            cmbBolum.ValueMember = "bolum_id";
            cmbBolum.Text = "";


            cmbSehir.DataSource = sehirService.SelectSehirler();
            cmbSehir.DisplayMember = "sehir_ad";
            cmbSehir.ValueMember = "sehir_id";
            cmbSehir.Text = "";

            txt_ogrenci_id.Visible = false;
            SelectOgrenciler();
        }
        private void SelectOgrenciler()
        {
            grdOgrenciler.DataSource = ogrencilerService.SelectOgrenciler();

        }

        private void grdOgrenciler_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txt_ogrenci_id.Text = grdOgrenciler.CurrentRow.Cells[0].Value.ToString();
            txtOgrenciAd.Text = grdOgrenciler.CurrentRow.Cells[1].Value.ToString();
            txtOgrenciSoyad.Text = grdOgrenciler.CurrentRow.Cells[2].Value.ToString();
            cmbBolum.Text = grdOgrenciler.CurrentRow.Cells[3].Value.ToString();
            cmbSehir.Text = grdOgrenciler.CurrentRow.Cells[4].Value.ToString();
            dtpOgrenciler.Text = grdOgrenciler.CurrentRow.Cells[5].Value.ToString();

            int cinsiyet = Convert.ToInt32(grdOgrenciler.CurrentRow.Cells[6].Value);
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

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtOgrenciAd.Text != "" && txtOgrenciSoyad.Text != "" && cmbBolum.Text != "" && cmbSehir.Text != "" && dtpOgrenciler.Text != "")
                {
                    OgrencilerModel ogrencilerModel = new OgrencilerModel();
                    ogrencilerModel.ogrenci_ad = txtOgrenciAd.Text;
                    ogrencilerModel.ogrenci_soyad = txtOgrenciSoyad.Text;
                    ogrencilerModel.bolum_ID = Convert.ToInt32(cmbBolum.SelectedValue);
                    ogrencilerModel.sehir_ID = Convert.ToInt32(cmbSehir.SelectedValue);
                    ogrencilerModel.dogum_tarihi = dtpOgrenciler.Value;
                    ogrencilerModel.cinsiyet = rdmErkek.Checked ? true : rdmKadin.Checked ? false : false;

                    ogrencilerService.InsertOgrenciler(ogrencilerModel);
                    MessageBox.Show("Öğrenci Kaydedildi");
                }
                lblAd.Visible = false;
                lblSoyad.Visible = false;
                lblBolum.Visible = false;
                lblSehir.Visible = false;
                lblDogum.Visible = false;

                

                if (string.IsNullOrWhiteSpace(txtOgrenciAd.Text))
                {
                    lblAd.Visible = true;
                    
                }

                if (string.IsNullOrWhiteSpace(txtOgrenciSoyad.Text))
                {
                    lblSoyad.Visible = true;
                    
                }
                if (string.IsNullOrWhiteSpace(cmbBolum.Text))
                {
                    lblBolum.Visible = true;
                    
                }
                if (string.IsNullOrWhiteSpace(cmbSehir.Text))
                {
                    lblSehir.Visible = true;
                    
                }
                if (string.IsNullOrWhiteSpace(dtpOgrenciler.Text))
                {
                    lblDogum.Visible = true;
                    
                }



                SelectOgrenciler();
                Temizle();
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());

            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                OgrencilerModel ogrencilerModel = new OgrencilerModel();
                ogrencilerModel.ogrenci_id = Convert.ToInt32(txt_ogrenci_id.Text);
                ogrencilerModel.ogrenci_ad = txtOgrenciAd.Text;
                ogrencilerModel.ogrenci_soyad = txtOgrenciSoyad.Text;
                ogrencilerModel.bolum_ID = Convert.ToInt32(cmbBolum.SelectedValue);
                ogrencilerModel.sehir_ID = Convert.ToInt32(cmbSehir.SelectedValue);
                ogrencilerModel.dogum_tarihi = dtpOgrenciler.Value;
                ogrencilerModel.cinsiyet = rdmErkek.Checked ? true : rdmKadin.Checked ? false : false;

                ogrencilerService.UpdateOgrenciler(ogrencilerModel);

                MessageBox.Show("Öğrenci Güncellendi");
                SelectOgrenciler();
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
                DialogResult kontrol = MessageBox.Show("Öğrenci Verilerini Silmeye Eminmisiniz ", "Silme", MessageBoxButtons.YesNo);
                if (kontrol == DialogResult.Yes)
                {
                    OgrencilerModel ogrencilerModel = new OgrencilerModel();
                    ogrencilerModel.ogrenci_id = Convert.ToInt32(txt_ogrenci_id.Text);

                    ogrencilerService.DeleteOgrenciler(ogrencilerModel);

                    MessageBox.Show("Öğrenci Kaydı Silindi");
                    SelectOgrenciler();
                    Temizle();

                }
                else
                {
                    SelectOgrenciler();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }



        }

        private void oGRETMENLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgretmenler frOgretmenler= new frmOgretmenler();
            frOgretmenler.Show();
            this.Hide();
        }

        private void oĞRENCİLERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOgrenciler frOgrenciler= new frmOgrenciler();
            frOgrenciler.Show();
            this.Hide();
        }
        private void Temizle()
        {
            txtOgrenciAd.Text = string.Empty;
            txtOgrenciSoyad.Text = string.Empty;
            txt_ogrenci_id.Text = string.Empty; 
            cmbBolum.Text = string.Empty;
            cmbSehir.Text = string.Empty;
            dtpOgrenciler.Text = string.Empty;
            rdmErkek.Checked = false;
            rdmKadin.Checked = false;
        }

        private void sINAVLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSinavlar frSinavlar= new frmSinavlar();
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
