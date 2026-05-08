using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orai_ora_munka_ora_dolog_feladat
{
    public class sebesseg
    {
        public int maxTavolsag {  get; set; }
        public int tavolsag { get; set; }
        public string information { get; set; }

        public sebesseg(int tavolsag, string information, int maxTavolsag)
        {
            this.maxTavolsag = maxTavolsag;
            this.tavolsag = tavolsag;
            this.information = information;
        }


        public override string ToString()
        {
            return $"A max tavolsag: {maxTavolsag}, a tavolsag: {tavolsag}, jelzések/ informacio: {information}";
        }
    }
}
