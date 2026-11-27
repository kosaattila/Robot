using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Robot : Ertekek
    {
        private readonly Random random;
        private readonly List<Card> cards;
        private readonly List<Card> drawPile = new List<Card>();
        private readonly List<Card> hand = new List<Card>();
        private readonly List<Card> discardPile = new List<Card>();
        public int Energy { get; private set; }
        public int EnergyCap { get; private set; }
        public Robot(string playerName, int baseHp) : base("RX-" + playerName, baseHp)
        {
            
        }

        public void StartMatch()
        {
            drawPile.Clear();
            hand.Clear();
            discardPile.Clear();
            drawPile.AddRange(cards);
            Energy = 0;
            EnergyCap = 0;
        }

        public int Draw(int count)
        {
            int drawn = 0;
            for (int i = 0; i < count; i++)
            {
                if (drawPile.Count == 0)
                {
                    if (discardPile.Count == 0)
                    {
                        break;
                    }
                    drawPile.AddRange(discardPile);
                    discardPile.Clear();
                    drawPile.Shuffle(random);
                }
                Card card = drawPile[drawPile.Count - 1];
                drawPile.RemoveAt(drawPile.Count - 1);
                hand.Add(card);
                drawn++;
            }
            return drawn;
        }        

        public void EndTurn()
        {
            discardPile.AddRange(hand);
            hand.Clear();
            Energy = 0;
        }
    }
}
