using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Robot : Ertekek
    {
        public int Energy { get; private set; }
        public int EnergyCap { get; private set; }
        public Robot(string playerName, int baseHp) : base("RX-" + playerName, baseHp)
        {
            
        }
    }
}
