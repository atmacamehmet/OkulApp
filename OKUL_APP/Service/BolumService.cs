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
    internal class BolumService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;
        public DataTable SelectBolumler()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectBolumler");
            return dt;
        }
        public void InsertBolumler(BolumModel bolumModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string,Object> parameters = new Dictionary<string,Object>();
            parameters.Add("@bolum_ad", bolumModel.bolum_ad);
            sqlHelper.ExecuteNonQuery("InsertBolumler", parameters);
        }
        public void UpdateBolumler(BolumModel bolumModel )
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, object>();
            parameters.Add("@bolum_id", bolumModel.bolum_id);
            parameters.Add("@bolum_ad", bolumModel.bolum_ad);
            sqlHelper.ExecuteNonQuery("UpdateBolumler", parameters);
        }
        public void DeleteBolumler(BolumModel bolumModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string); 
            Dictionary<string,Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@bolum_id", bolumModel.bolum_id);
            sqlHelper.ExecuteNonQuery("DeleteBolumler", parameters);
        }
        
    }
}
