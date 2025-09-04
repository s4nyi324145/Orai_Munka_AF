using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oraimunka_2025_09_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Konyv> list = new List<Konyv>();

            Konyv k1 = new Konyv("cím 1", "Szerzo 1", 1900);
            Konyv k2 = new Konyv("cím 2", "Szerzo 2", 1900);
            Konyv k3 = new Konyv("cím 3", "Szerzo 3", 1900);


            list.Add(k1);
            list.Add(k2);
            list.Add(k3);

            Console.ReadKey();
        }
    }
}
