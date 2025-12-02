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
    internal class SehirService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["OkulConnection"].ConnectionString;
        
        public DataTable SelectSehirler()
        {
           DataTable dt = new DataTable();
           SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("SelectSehirler");
            return dt;
        }
    }
}
