using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using CedBiletProje.Helpers;
using System.Data.SqlClient;
using System.Data;
using OKUL_APP.Model;


namespace OKUL_APP.Service
{
    internal class OgretmenlerService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;

        public DataTable SelectOgretmenler()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectOgretmenler");
            return dt;
        }
        public DataTable SelectOgretmenAdSoyad()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectOgretmenAdSoyad");
            return dt;
        }
        public DataTable SelectOgretmenAdSoyad(int ders_id) 
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@ders_id", ders_id);
            dt = sqlHelper.GetTable("OgrencininOgretmeni", parameters);
            return dt;
        }
        public void InsertOgretmenler(OgretmenlerModel ogretmenlerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,object> parameters = new Dictionary<string,object>();
            parameters.Add("@ogretmen_ad", ogretmenlerModel.ogretmen_ad);
            parameters.Add("@ogretmen_soyad", ogretmenlerModel.ogretmen_soyad);
            parameters.Add("@ders_ID", ogretmenlerModel.ders_ID);
            parameters.Add("@sehir_ID", ogretmenlerModel.sehir_ID);
            parameters.Add("@dogum_tarihi", ogretmenlerModel.dogum_tarihi);
            parameters.Add("@cinsiyet", ogretmenlerModel.cinsiyet);
            parameters.Add("@askerlik_durumu", ogretmenlerModel.askerlik_durumu);
            

            sqlHelper.ExecuteNonQuery("InsertOgretmenler", parameters);


        }

        public void UpdateOgretmenler (OgretmenlerModel ogretmenlerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<String,object> parameters = new Dictionary<String,object>();
            parameters.Add("@ogretmen_id", ogretmenlerModel.ogretmen_id);
            parameters.Add("@ogretmen_ad", ogretmenlerModel.ogretmen_ad);
            parameters.Add("@ogretmen_soyad", ogretmenlerModel.ogretmen_soyad);
            parameters.Add("@ders_ID",ogretmenlerModel.ders_ID);
            parameters.Add("@sehir_ID", ogretmenlerModel.sehir_ID);
            parameters.Add("@dogum_tarihi", ogretmenlerModel.dogum_tarihi);
            parameters.Add("@cinsiyet", ogretmenlerModel.cinsiyet);
            parameters.Add("@askerlik_durumu", ogretmenlerModel.askerlik_durumu);

            sqlHelper.ExecuteNonQuery("UpdateOgretmenler", parameters);
        }

        public void DeleteOgretmenler (OgretmenlerModel ogretmenlerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<String, object> parameters = new Dictionary<String,object>();
            parameters.Add("@ogretmen_id", ogretmenlerModel.ogretmen_id);

            sqlHelper.ExecuteNonQuery("DeleteOgretmenler", parameters);
        }



    }
}
