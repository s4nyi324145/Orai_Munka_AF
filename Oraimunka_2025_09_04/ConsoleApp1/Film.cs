using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Film
    {
        public string FilmCim { get; set; }
        public int FilmKeszitesEve { get; set; }
        public int FilmHossz { get; set; }

        public Film(string filmCim, int filmKeszitesEve, int filmHossz)
        {
            FilmCim = filmCim;
            FilmKeszitesEve = filmKeszitesEve;
            FilmHossz = filmHossz;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }

}
