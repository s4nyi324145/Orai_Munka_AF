using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Termek
    {
        public string Nev { get; set; }
        public int Ar { get; set; }

        public Termek(string nev, int ar)
        {
            Nev = nev;
            Ar = ar;
        }

        public int Kedvezmenyesar(int szazalek)
        {
            int kedvezmeny = Convert.ToInt32((Ar / 100.0) * szazalek);
            return Ar - kedvezmeny;
        }

        public override string ToString()
        {
            return $"{Nev} - {Ar}";
        }
    }
}
