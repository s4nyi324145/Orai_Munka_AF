using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Macska : Allat
    {
        public Macska(string nev)
        {
            Nev = nev;
        }

        public override string HangotAd()
        {
            return "Miau!!";
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
