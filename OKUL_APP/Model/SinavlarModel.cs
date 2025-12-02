using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKUL_APP.Model
{
    internal class SinavlarModel
    {
        public int sinav_id { get; set; }
        public string sinav_ad { get; set; }
        public int ogrenci_ID { get; set; }
        public int ogretmen_ID { get; set; }
        public int sinav_tipi_ID { get; set; }
        public int ders_ID { get; set; }
        public DateTime sinav_tarihi { get; set; }
        public int notlar { get; set; }
        public int sinif_ID { get; set; }
    }
}
