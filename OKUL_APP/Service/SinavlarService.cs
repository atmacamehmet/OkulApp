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
    internal class SinavlarService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;

        public DataTable SelectSinavlar()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);   
            dt = sqlHelper.GetTable("SelectSinavlar");
            return dt;
        }
        public DataTable SearchSinav(int ogrenci_id)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            DataTable dt = new DataTable();
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@ogrenci_id", ogrenci_id);
            dt = sqlHelper.GetTable("SearchSinav", parameters);
            return dt;
        }

        public void InsertSinavlar(SinavlarModel sinavlarModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters= new Dictionary<string,Object>();

            parameters.Add("@sinav_ad", sinavlarModel.sinav_ad);
            parameters.Add("ogrenci_ID", sinavlarModel.ogrenci_ID);
            parameters.Add("@ogretmen_ID", sinavlarModel.ogretmen_ID);
            parameters.Add("@sinav_tipi_ID", sinavlarModel.sinav_tipi_ID);
            parameters.Add("@ders_ID", sinavlarModel.ders_ID);
            parameters.Add("@sinav_tarihi", sinavlarModel.sinav_tarihi);
            parameters.Add("@notlar", sinavlarModel.notlar);
            parameters.Add("@sinif_ID", sinavlarModel.sinif_ID);

            sqlHelper.ExecuteNonQuery("InsertSinavlar", parameters);
        }

        public void UpdateSinavlar(SinavlarModel sinavlarModel)
        {
            SqlHelper sqlHelper= new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();

            parameters.Add("@sinav_id", sinavlarModel.sinav_id);
            parameters.Add("@sinav_ad", sinavlarModel.sinav_ad);
            parameters.Add("@ogrenci_ID",sinavlarModel.ogrenci_ID);
            parameters.Add("@ogretmen_ID", sinavlarModel.ogretmen_ID);
            parameters.Add("@sinav_tipi_ID", sinavlarModel.sinav_tipi_ID);
            parameters.Add("@ders_ID", sinavlarModel.ders_ID);
            parameters.Add("@sinav_tarihi", sinavlarModel.sinav_tarihi);
            parameters.Add("@notlar", sinavlarModel.notlar);
            parameters.Add("@sinif_ID", sinavlarModel.sinif_ID);

            sqlHelper.ExecuteNonQuery("UpdateSinavlar", parameters);
        }

        public void DeleteSinavlar(SinavlarModel sinavlarModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();

            parameters.Add("@sinav_id", sinavlarModel.sinav_id);
            sqlHelper.ExecuteNonQuery("DeleteSinavlar", parameters);
        }


    }
}
