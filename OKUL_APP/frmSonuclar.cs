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
    public partial class frmSonuclar : Form
    {
        public frmSonuclar()
        {
            InitializeComponent();
        }
        SonucService sonucService = new SonucService();
        private void frmSonuclar_Load(object sender, EventArgs e)
        {
            SelectSonuclar();

        }
        private void SelectSonuclar()
        {
            grdSonuclar.DataSource = sonucService.SelectSonuclar();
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

        private void bOLÜMLERToolStripMenuItem_Click(object sender, EventArgs e)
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
