using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OKUL_APP
{
    public partial class frmAnasayfa : Form
    {
        public frmAnasayfa()
        {
            InitializeComponent();
        }

       SqlConnection baglanti = new SqlConnection("Server=DESKTOP-F02I1UI\\SQLEXPRESS;Database=OKUL_DB;Trusted_Connection=True");

        private void frmOgretmenler_Load(object sender, EventArgs e)
        {
            //dataGride veri çekme kısmı burası
            baglanti.Open();
            SqlCommand cmd = new SqlCommand
            ("SELECT * , CASE WHEN cinsiyet = 1 THEN 'ERKEK' WHEN cinsiyet=0 THEN 'KADIN' END AS 'Cinsiyet' , CASE WHEN askerlik_durumu = 1 THEN 'Yaptı' WHEN askerlik_durumu =0 THEN 'Yapmadı' END AS 'Askerlik Durumu' FROM Ogretmenler", baglanti);
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            grdOgretmenler.DataSource = dt;
            grdOgretmenler.Columns[6].Visible= false;
            grdOgretmenler.Columns[7].Visible= false;
            dr.Close();

            //comboboxa dersleri çekme kısmı 
            SqlCommand cmd2 = new SqlCommand("SELECT ders_id,ders_ad FROM Dersler", baglanti);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                Ders ders = new Ders()
                {
                    ders_id = Convert.ToInt32(dr2["ders_id"]),
                    ders_ad = dr2["ders_ad"].ToString()
                };
                cmbDers.Items.Add(ders);
            }
            dr2.Close();

            //comboboxdan şehirleri çekme kısmı 
            SqlCommand cmd3 = new SqlCommand("SELECT sehir_id,sehir_ad FROM Sehirler", baglanti);
            SqlDataReader dr3 = cmd3.ExecuteReader();
            while (dr3.Read())
            {
                Sehir sehir = new Sehir()
                {
                    sehir_id = Convert.ToInt32(dr3["sehir_id"]),
                    sehir_ad = dr3["sehir_ad"].ToString()
                };
                cmbSehir.Items.Add(sehir);
            }
            dr3.Close();

            baglanti.Close();
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Ders secilenDers = (Ders)cmbDers.SelectedItem;
            int ders_id = secilenDers.ders_id;
            Sehir secilenSehir = (Sehir)cmbSehir.SelectedItem;
            int sehir_id = secilenSehir.sehir_id;

            bool cinsiyet_kontrol = true;
            bool askerlik_kontrol = true;
            if (rdmErkek.Checked == true && rdmKadin.Checked == false)
            {
                cinsiyet_kontrol = true;
            }
            else
            {
                cinsiyet_kontrol = false;
            }

            if (rdmYapti.Checked == true && rdmYapmadi.Checked == false)
            {
                askerlik_kontrol = true;
            }
            else
            {
                askerlik_kontrol = false;
            }

            baglanti.Open();
            SqlCommand cmd = new SqlCommand("InsertOgretmenler", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ogretmen_ad", SqlDbType.VarChar, 50).Value = txtOgretmenAd.Text;
            cmd.Parameters.Add("@ogretmen_soyad", SqlDbType.VarChar, 50).Value = txtOgretmenSoyad.Text;
            cmd.Parameters.Add("ders_ID", SqlDbType.SmallInt).Value = ders_id;
            cmd.Parameters.Add("@sehir_ID", SqlDbType.SmallInt).Value = sehir_id;
            cmd.Parameters.Add("@dogum_tarihi", SqlDbType.DateTime).Value = mskOgretmenDogumTarihi.Text;
            cmd.Parameters.Add("@cinsiyet", SqlDbType.Bit).Value = cinsiyet_kontrol;
            cmd.Parameters.Add("@askerlik_durumu", SqlDbType.Bit).Value = askerlik_kontrol;
            cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler",baglanti);
            DataTable dt = new DataTable(); 
            da.Fill(dt);
            grdOgretmenler.DataSource = dt;
            
            baglanti.Close();
            MessageBox.Show("Ogretmen Eklendi");

        }

        public class Ders
        {
            public int ders_id { get; set; }
            public string ders_ad { get; set; }
            public override string ToString()
            {
                return ders_ad;
            }
        }
        public class Sehir
        {
            public int sehir_id { get; set; }
            public string sehir_ad { get; set; }
            public override string ToString()
            {
                return sehir_ad;
            }
        }

        private void grdOgretmenler_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtOgretmenAd.Text = grdOgretmenler.CurrentRow.Cells[1].Value.ToString();
            txtOgretmenSoyad.Text = grdOgretmenler.CurrentRow.Cells[2].Value.ToString();
            cmbDers.Text = grdOgretmenler.CurrentRow.Cells[3].Value.ToString();
            cmbSehir.Text = grdOgretmenler.CurrentRow.Cells[4].Value.ToString();
            mskOgretmenDogumTarihi.Text = grdOgretmenler.CurrentRow.Cells[5].Value.ToString();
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
            if(askerlik == 1) 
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
            Ders secilenDers = (Ders)cmbDers.SelectedItem;
            int ders_id = secilenDers.ders_id;
            Sehir secilenSehir = (Sehir)cmbSehir.SelectedItem;
            int sehir_id = secilenSehir.sehir_id;

            bool cinsiyet_kontrol = true;
            bool askerlik_kontrol = true;
            if (rdmErkek.Checked == true && rdmKadin.Checked == false)
            {
                cinsiyet_kontrol = true;
            }
            else
            {
                cinsiyet_kontrol = false;
            }

            if (rdmYapti.Checked == true && rdmYapmadi.Checked == false)
            {
                askerlik_kontrol = true;
            }
            else
            {
                askerlik_kontrol = false;
            }

            string ogretmen_id;

            ogretmen_id = grdOgretmenler.CurrentRow.Cells[0].Value.ToString();

            baglanti.Open();
            SqlCommand cmd = new SqlCommand("UpdateOgretmenler", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ogretmen_id", SqlDbType.SmallInt).Value= Convert.ToInt32(ogretmen_id); 
            cmd.Parameters.Add("@ogretmen_ad", SqlDbType.VarChar, 50).Value = txtOgretmenAd.Text;
            cmd.Parameters.Add("@ogretmen_soyad", SqlDbType.VarChar, 50).Value = txtOgretmenSoyad.Text;
            cmd.Parameters.Add("ders_ID", SqlDbType.SmallInt).Value = ders_id;
            cmd.Parameters.Add("@sehir_ID", SqlDbType.SmallInt).Value = sehir_id;
            cmd.Parameters.Add("@dogum_tarihi", SqlDbType.DateTime).Value = mskOgretmenDogumTarihi.Text;
            cmd.Parameters.Add("@cinsiyet", SqlDbType.Bit).Value = cinsiyet_kontrol;
            cmd.Parameters.Add("@askerlik_durumu", SqlDbType.Bit).Value = askerlik_kontrol;
            cmd.ExecuteNonQuery();

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            grdOgretmenler.DataSource = dt;
            baglanti.Close();

            MessageBox.Show("Kayıt Güncellendi");

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            string ogretmen_id;

            ogretmen_id = grdOgretmenler.CurrentRow.Cells[0].Value.ToString();

            baglanti.Open();
            SqlCommand cmd = new SqlCommand("DeleteOgretmenler", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ogretmen_id", SqlDbType.SmallInt).Value = Convert.ToInt32(ogretmen_id);
            cmd.ExecuteNonQuery();

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            grdOgretmenler.DataSource = dt;

            baglanti.Close();
            MessageBox.Show("Kayıt Silindi");

        }

        private void grdOgretmenler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
