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
    internal class OgrencilerService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;
        public DataTable SelectOgrenciler()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectOgrenciler");
            return dt;
        }
        public DataTable SelectOgrenciAdSoyad() 
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectOgrenciAdSoyad");
            return dt;
        }
        public void InsertOgrenciler(OgrencilerModel ogrencilerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<String,object> parameters = new Dictionary<String,object>();
            parameters.Add("@ogrenci_ad", ogrencilerModel.ogrenci_ad);
            parameters.Add("@ogrenci_soyad", ogrencilerModel.ogrenci_soyad);
            parameters.Add("@bolum_ID", ogrencilerModel.bolum_ID);
            parameters.Add("@sehir_ID", ogrencilerModel.sehir_ID);
            parameters.Add("@dogum_tarihi", ogrencilerModel.dogum_tarihi);
            parameters.Add("@cinsiyet", ogrencilerModel.cinsiyet);

            sqlHelper.ExecuteNonQuery("InsertOgrenciler", parameters);
        }
        public void UpdateOgrenciler(OgrencilerModel ogrencilerModel)
        {
            SqlHelper sqlHelper= new SqlHelper(connection_string);
            Dictionary<String,Object> parameters = new Dictionary<String,Object>();
            parameters.Add("@ogrenci_id", ogrencilerModel.ogrenci_id);
            parameters.Add("@ogrenci_ad", ogrencilerModel.ogrenci_ad);
            parameters.Add("@ogrenci_soyad", ogrencilerModel.ogrenci_soyad);
            parameters.Add("@bolum_ID", ogrencilerModel.bolum_ID);
            parameters.Add("@sehir_ID", ogrencilerModel.sehir_ID);
            parameters.Add("@dogum_tarihi", ogrencilerModel.dogum_tarihi);
            parameters.Add("@cinsiyet", ogrencilerModel.cinsiyet);

            sqlHelper.ExecuteNonQuery("UpdateOgrenciler", parameters);
        }
        public void DeleteOgrenciler(OgrencilerModel ogrencilerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<String,Object> parameters = new Dictionary<String,Object>();
            parameters.Add("@ogrenci_id",ogrencilerModel.ogrenci_id);

            sqlHelper.ExecuteNonQuery("DeleteOgrenciler", parameters);
        }
    }
}
