using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diakok_JSON_FR
{
    public class Nev
    {
        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }

        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }

        public override string ToString()
        {
            return vezeteknev + " " + keresztnev;
        }
    }

    public class Diak
    {
        public Diak(Nev nev, string telefonszam, string emailcim, int zsebpenz, string telefontipus)
        {
            this.név = nev;
            this.telefonszám = telefonszam;
            this.emailcím = emailcim;
            this.zsebpénz = zsebpenz;
            this.telefontípus = telefontipus;
        }

        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefontípus { get; set; }
    }
}
