using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diakok_JSON_FR
{
    public class Nev
    {
        public Nev(string keresztnév, string vezeteknév)
        {
            this.keresztnév = keresztnév;
            this.vezeteknév = vezeteknév;
        }

        public string keresztnév { get; set; }
        public string vezeteknév { get; set; }

        public override string ToString()
        {
            return vezeteknév + " " + keresztnév;
        }
    }

    public class Diak
    {
        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }

        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }
    }
}
