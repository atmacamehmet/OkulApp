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
    public partial class frmSinavlar : Form
    {
        public frmSinavlar()
        {
            InitializeComponent();
        }
        SinavlarService sinavlarService = new SinavlarService();
        DerslerService derslerService = new DerslerService();
        SinavTipiService SinavTipiService = new SinavTipiService();
        SiniflarService SiniflarService = new SiniflarService();
        OgrencilerService ogrencilerService = new OgrencilerService();
        OgretmenlerService ogretmenlerService = new OgretmenlerService();



        private void frmSinavlar_Load(object sender, EventArgs e)
        {


            cmbSinav_Tipi.DataSource = SinavTipiService.SelectSinavTipleri();
            cmbSinav_Tipi.DisplayMember = "sinav_tipi_ad";
            cmbSinav_Tipi.ValueMember = "sinav_tipi_id";
            cmbSinav_Tipi.Text = "";

            cmbSinif.DataSource = SiniflarService.SelectSiniflar();
            cmbSinif.DisplayMember = "sinif_ad";
            cmbSinif.ValueMember = "sinif_id";
            cmbSinif.Text = "";


            cmbOgrenci.DisplayMember = "ad_soyad";
            cmbOgrenci.ValueMember = "ogrenci_id";
            cmbOgrenci.DataSource = ogrencilerService.SelectOgrenciAdSoyad();
            cmbOgrenci.Text = "";

            cmbOgretmenler.DisplayMember = "ad_soyad";
            cmbOgretmenler.ValueMember = "ogretmen_id";
            cmbOgretmenler.DataSource = ogretmenlerService.SelectOgretmenAdSoyad();
            cmbOgretmenler.Text = "";

            txt_Id.Visible = false;

            SelectSinavlar();

            lblSinavAd.Visible = false;
            lblOgrenci.Visible = false;
            lblOgretmen.Visible = false;
            lblSinavTipi.Visible = false;
            lblDers.Visible = false;
            lblSinavTarihi.Visible = false;
            lblNot.Visible = false;
            lblSinif.Visible = false;
            lblAra.Visible = false;

        }
        private void SelectSinavlar()
        {
            grdSinavlar.DataSource = sinavlarService.SelectSinavlar();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSinavAd.Text != "" && cmbOgrenci.Text != "" && cmbOgretmenler.Text != "" &&
                    cmbSinav_Tipi.Text != "" && cmbDers.Text != "" && dtpSinavlar.Text != "" && txtNotlar.Text != "" && cmbSinif.Text != "")
                {
                    SinavlarModel sinavlarModel = new SinavlarModel();
                    sinavlarModel.sinav_ad = txtSinavAd.Text;
                    sinavlarModel.ogrenci_ID = Convert.ToInt32(cmbOgrenci.SelectedValue);
                    sinavlarModel.ogretmen_ID = Convert.ToInt32(cmbOgretmenler.SelectedValue);
                    sinavlarModel.sinav_tipi_ID = Convert.ToInt32(cmbSinav_Tipi.SelectedValue);
                    sinavlarModel.ders_ID = Convert.ToInt32(cmbDers.SelectedValue);
                    sinavlarModel.sinav_tarihi = dtpSinavlar.Value;
                    sinavlarModel.notlar = Convert.ToInt32(txtNotlar.Text);
                    sinavlarModel.sinif_ID = Convert.ToInt32(cmbSinif.SelectedValue);

                    sinavlarService.InsertSinavlar(sinavlarModel);

                    MessageBox.Show("Sınav Bilgileri Kaydedildi");
                }

                if (string.IsNullOrWhiteSpace(txtSinavAd.Text))
                {
                    lblSinavAd.Visible = true;

                }
                if (string.IsNullOrWhiteSpace(cmbOgrenci.Text))
                {
                    lblOgrenci.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbOgretmenler.Text))
                {
                    lblOgretmen.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbSinav_Tipi.Text))
                {
                    lblSinavTipi.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbDers.Text))
                {
                    lblDers.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(dtpSinavlar.Text))
                {
                    lblSinavTarihi.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(txtNotlar.Text))
                {
                    lblNot.Visible = true;
                }
                if (string.IsNullOrWhiteSpace(cmbSinif.Text))
                {
                    lblSinif.Visible = true;
                }

                SelectSinavlar();
                Temizle();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());

            }

        }
        private void Temizle()
        {
            txtSinavAd.Text = string.Empty;
            cmbOgrenci.Text = string.Empty;
            cmbOgretmenler.Text = string.Empty;
            cmbSinav_Tipi.Text = string.Empty;
            cmbDers.Text = string.Empty;
            dtpSinavlar.Text = string.Empty;
            txtNotlar.Text = string.Empty;
            cmbSinif.Text = string.Empty;
        }

        private void cmbOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbOgrenci.SelectedValue != null)
            {
                int id = Convert.ToInt32(cmbOgrenci.SelectedValue);

                cmbDers.DisplayMember = "ders_ad";
                cmbDers.ValueMember = "ders_id";
                cmbDers.DataSource = derslerService.SelectDersler(id);

                cmbDers.Text = "";
            }
        }

        private void cmbDers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDers.SelectedValue != null)
            {
                int id = Convert.ToInt32(cmbDers.SelectedValue);

                cmbOgretmenler.DisplayMember = "ad_soyad";
                cmbOgretmenler.ValueMember = "ogretmen_id";
                cmbOgretmenler.DataSource = ogretmenlerService.SelectOgretmenAdSoyad(id);
                cmbOgretmenler.Text = "";
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SinavlarModel sinavlarModel = new SinavlarModel();
                sinavlarModel.sinav_id = Convert.ToInt32(txt_Id.Text);
                sinavlarModel.sinav_ad = txtSinavAd.Text;
                sinavlarModel.ogrenci_ID = Convert.ToInt32(cmbOgrenci.SelectedValue);
                sinavlarModel.ogretmen_ID = Convert.ToInt32(cmbOgretmenler.SelectedValue);
                sinavlarModel.sinav_tipi_ID = Convert.ToInt32(cmbSinav_Tipi.SelectedValue);
                sinavlarModel.ders_ID = Convert.ToInt32(cmbDers.SelectedValue);
                sinavlarModel.sinav_tarihi = dtpSinavlar.Value;
                sinavlarModel.notlar = Convert.ToInt32(txtNotlar.Text);
                sinavlarModel.sinif_ID = Convert.ToInt32(cmbSinif.SelectedValue);

                sinavlarService.UpdateSinavlar(sinavlarModel);
                MessageBox.Show("Sınav Bilgileri Güncellendi");
                SelectSinavlar();
                Temizle();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void grdSinavlar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txt_Id.Text = grdSinavlar.CurrentRow.Cells[0].Value.ToString();
            txtSinavAd.Text = grdSinavlar.CurrentRow.Cells[1].Value.ToString();
            cmbOgrenci.Text = grdSinavlar.CurrentRow.Cells[2].Value.ToString() + " " + grdSinavlar.CurrentRow.Cells[3].Value.ToString();
            cmbDers.Text = grdSinavlar.CurrentRow.Cells[7].Value.ToString();
            cmbSinav_Tipi.Text = grdSinavlar.CurrentRow.Cells[6].Value.ToString();
            cmbOgretmenler.Text = grdSinavlar.CurrentRow.Cells[4].Value.ToString() + " " + grdSinavlar.CurrentRow.Cells[5].Value.ToString();
            dtpSinavlar.Text = grdSinavlar.CurrentRow.Cells[8].Value.ToString();
            txtNotlar.Text = grdSinavlar.CurrentRow.Cells[9].Value.ToString();
            cmbSinif.Text = grdSinavlar.CurrentRow.Cells[10].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult kontrol = MessageBox.Show("Sınav Kaydını Silmeye Eminmisiniz ", "Silme", MessageBoxButtons.YesNo);
                if (kontrol == DialogResult.Yes)
                {
                    SinavlarModel sinavlarModel = new SinavlarModel();
                    sinavlarModel.sinav_id = Convert.ToInt32(txt_Id.Text);
                    sinavlarService.DeleteSinavlar(sinavlarModel);
                    MessageBox.Show("Sınav Kaydı Silindi");
                    SelectSinavlar();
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
            frmDersler frmDersler = new frmDersler();
            frmDersler.Show();
            this.Hide();
        }

        private void bölümlerToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAra.Text != "")
                {
                    lblAra.Visible= false;
                    int id = Convert.ToInt32(txtAra.Text);
                    SearchSinav(id);
                    txtAra.Text = "";
                    Temizle();
                }
                else
                {
                    lblAra.Visible = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata oluştu !!! Hata Mesajı:" + ex.Message.ToString());

            }
        }
        public void SearchSinav(int ogrenci_id)
        {
            grdSinavlar.DataSource = sinavlarService.SearchSinav(ogrenci_id);
        }

        private void sONUCLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSonuclar frSonuclar = new frmSonuclar();
            frSonuclar.Show();
            this.Hide();
        }
    }
}
