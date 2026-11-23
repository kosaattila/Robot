using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    public class Lap
    {
        public string Nev { get; set; }
        public string Fajta { get; set; }
        public int Ertek { get; set; }
        public int Energia { get; set; }

        public Lap(string nev, string fajta, int ertek, int energia)
        {
            Nev = nev;
            Fajta = fajta;
            Ertek = ertek;
            Energia = energia;
        }
    }
}
