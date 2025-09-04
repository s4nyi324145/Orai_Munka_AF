using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    abstract class Allat
    {
        public string Nev { get; set; }
        public abstract string HangotAd();

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
