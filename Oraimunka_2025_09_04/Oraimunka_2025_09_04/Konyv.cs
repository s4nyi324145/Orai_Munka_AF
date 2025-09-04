using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oraimunka_2025_09_04
{
    internal class Konyv
    {
        public string Cim { get; set; }
        public string Szerzo { get; set; }
        public int KiadasEv { get; set; }

        public override string ToString()
        {
            return $"{Cim} - {Szerzo} - ({KiadasEv})";
        }
    }
}
