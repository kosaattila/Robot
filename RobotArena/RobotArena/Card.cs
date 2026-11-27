using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal abstract class Card
    {
        public string Name { get; }
        public int Value { get; }
        public int Cost { get; }

        protected Card(string name, int value, int cost)
        {
            Name = name;
            Value = value;
            Cost = cost;
        }

        internal class AttackCard : Card
        {
            public AttackCard(string name, int value, int cost) : base(name, value, cost)
            {
            
            }
        }

        internal class ShieldCard : Card
        {
            public ShieldCard(string name, int value, int cost) : base(name, value, cost)
            {

            }
        }

        internal class RepairCard : Card
        {
            public RepairCard(string name, int value, int cost) : base(name, value, cost)
            {
            
            }
        }

        internal static class CardFactory
        {
            public static List<Card> CreateStarterDeck()
            {
                List<Card> deck = new List<Card>();
                for (int i = 0; i < 4; i++)
                {
                    deck.Add(new AttackCard("Lézer", 6, 1));
                }                
                for (int i = 0; i < 2; i++)
                {
                    deck.Add(new ShieldCard("Pajzs", 5, 1));
                }
                deck.Add(new RepairCard("Javítás", 5, 1));
                deck.Add(new AttackCard("Túltöltés", 12, 2));
                return deck;
            }
        }
}
