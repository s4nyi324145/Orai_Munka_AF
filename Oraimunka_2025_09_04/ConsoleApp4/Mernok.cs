using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Mernok : Dolgozo, IBonusz
    {
        public int Bonusz()
        {
            return Convert.ToInt32(Alapber * 0.2);
        }

        public int TeljesBer()
        {
            return Alapber + Bonusz();
        }

        public Mernok(string nev, int alapber)
        {
            Nev = nev;
            Alapber = alapber;
        }
    }
}
