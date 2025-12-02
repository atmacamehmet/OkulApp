using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKUL_APP.Model
{
    internal class OgretmenlerModel
    {
        public int ogretmen_id { get; set; }
        public string ogretmen_ad { get; set; }
        public string ogretmen_soyad { get; set; }
        public int ders_ID { get; set; }
        public int sehir_ID { get; set; }
        public DateTime dogum_tarihi { get; set; }
        public bool cinsiyet { get; set; }
        public bool askerlik_durumu { get; set; }
        public int ders_id { get; set; }
    }
}
