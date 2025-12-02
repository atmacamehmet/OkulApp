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
    internal class SiniflarService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;
        public DataTable SelectSiniflar()
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            DataTable dt = new DataTable();
            dt = sqlHelper.GetTable("SelectSiniflar");
            return dt;
        }
        public void InsertSiniflar(SinifModel sinifModel) 
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@sinif_ad", sinifModel.sinif_ad);
            sqlHelper.ExecuteNonQuery("InsertSiniflar", parameters);
        }
        public void UpdateSiniflar(SinifModel sinifModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<String,Object>();
            parameters.Add("@sinif_id", sinifModel.sinif_id);
            parameters.Add("@sinif_ad", sinifModel.sinif_ad);
            sqlHelper.ExecuteNonQuery("UpdateSiniflar", parameters);
        }
        public void DeleteSiniflar(SinifModel sinifModel) 
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@sinif_id", sinifModel.sinif_id);
            sqlHelper.ExecuteNonQuery("DeleteSiniflar", parameters);
        }
    }
}
