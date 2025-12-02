using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKUL_APP.Model
{
    internal class OgrencilerModel
    {
        public int ogrenci_id { get; set; }
        public string ogrenci_ad { get; set; }
        public string ogrenci_soyad { get; set; }
        public int bolum_ID { get; set; }
        public int sehir_ID { get; set; }
        public DateTime dogum_tarihi { get; set; }
        public bool cinsiyet { get; set; }

    }
}
