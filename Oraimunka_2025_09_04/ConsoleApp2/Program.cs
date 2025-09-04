using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Termek> list = new List<Termek>();

            Termek f1 = new Termek("Tea 1 ",999);
            Termek f2 = new Termek("Tea 2 ", 180);

            list.Add(f1);
            list.Add(f2);

            int kedvezmeny = 15;

            foreach (Termek termek in list)
            {
                Console.WriteLine($"{termek}. Kedvezménnyel: {termek.Kedvezmenyesar(kedvezmeny)}");
            }


            foreach (Termek f in list)
            {
                Console.WriteLine(f);
            }
        }
    }
}
