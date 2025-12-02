using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKUL_APP.Model
{
    internal class SonucModel
    {
        public int sonuc_id { get; set; }
        public int ogrenci_ID { get; set; }
        public int ders_ID { get; set; }
        public bool durum { get; set; }
    }
}
