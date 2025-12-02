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
    internal class DerslerService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;
        public DataTable SelectDersler(int ogrenci_id)
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string , Object> parameters = new Dictionary<string , Object>();
            parameters.Add("@ogrenci_id", ogrenci_id);

            dt = sqlHelper.GetTable("OgrencininDersleri",parameters);

            return dt;
        }

        public DataTable SelectDersler()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectDersler");
            return dt;  
        }
        public  void  InsertDersler(DerslerModel derslerModel) 
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@ders_ad", derslerModel.ders_ad);
            sqlHelper.ExecuteNonQuery("InsertDersler",parameters);
        }
        public void UpdateDersler(DerslerModel derslerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@ders_id",derslerModel.ders_id);
            parameters.Add("@ders_ad", derslerModel.ders_ad);
            sqlHelper.ExecuteNonQuery("UpdateDersler", parameters);
        }
        public void DeleteDersler(DerslerModel derslerModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object>parameters = new Dictionary<string, Object>();
            parameters.Add("@ders_id", derslerModel.ders_id);
            sqlHelper.ExecuteNonQuery("DeleteDersler", parameters);
        }

    }
}
