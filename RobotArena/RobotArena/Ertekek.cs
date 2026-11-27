using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal abstract class Ertekek
    {
        public string Name { get; }
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }
        public int Shield { get; private set; }

        protected Ertekek(string name, int maxHp)
        {
            if (maxHp <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHp));
            }
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
        }
    }
}
