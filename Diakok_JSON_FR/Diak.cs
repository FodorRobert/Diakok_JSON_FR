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
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;

            return base.ToString();
        }
    }

    public class Diak
    {
        public Diak(Nev nev, string telefonszam, string emailcim, int zsebpenz, string telefontipus)
        {
            this.nev = nev;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefontipus = telefontipus;
        }

        public Nev nev { get; set; }
        public string telefonszam { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz { get; set; }
        public string telefontipus { get; set; }
    }
}
