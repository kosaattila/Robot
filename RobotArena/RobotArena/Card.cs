using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal enum CardType
    {
        Attack,
        Shield,
        Repair
    }

    internal class Card
    {
        public Card(string name, CardType type, int value, int cost)
        {
            Name = name;
            Type = type;
            Value = value;
            Cost = cost;
        }

        public string Name { get; }
        public CardType Type { get; }
        public int Value { get; }
        public int Cost { get; }    

        public string Describe()
        {
            return $"{Name} ({Value}, {Cost}E)";
        }
    }
}
