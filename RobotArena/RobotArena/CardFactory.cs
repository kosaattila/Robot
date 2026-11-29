using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal static class CardFactory
    {
        public static List<Card> CreateStarterDeck()
        {
            List<Card> deck = new List<Card>();
            for (int i = 0; i < 5; i++) deck.Add(new Card("Lézer", CardType.Attack, 6, 1));
            for (int i = 0; i < 3; i++) deck.Add(new Card("Pajzs", CardType.Shield, 5, 1));
            deck.Add(new Card("Javítás", CardType.Repair, 5, 1));
            deck.Add(new Card("Túltöltés", CardType.Attack, 12, 2));
            return deck;
        }

        public static List<Card> CreateRewardPool()
        {
            return new List<Card>
            {
                new Card("Gyorslézer", CardType.Attack, 4, 0),
                new Card("Plazmavágó", CardType.Attack, 15, 2),
                new Card("Páncélfal", CardType.Shield, 8, 1),
                new Card("Erőtér", CardType.Shield, 12, 2),
                new Card("Nagy javítás", CardType.Repair, 10, 2),
            };
        }
    }
}
