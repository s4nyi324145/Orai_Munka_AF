using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Kutya : Allat
    {
        public Kutya(string nev)
        {
            Nev = nev;
        }

        public override string HangotAd()
        {
            return "Vau!!";
        }

        public override string ToString()
        {
            return $"Állat: Kutya. {base.ToString()}";
        }


    }
}
