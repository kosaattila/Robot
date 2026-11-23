using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    public class Robot
    {
        public string Nev { get; set; }
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }
        public int Pajzs { get; set; }
        public Robot(string nev, int maxHp, int pajzs)
        {
            Nev = nev;
            Hp = 50;
            MaxHp = maxHp;
            Pajzs = pajzs;
        }
    }
}
