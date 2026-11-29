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
            for (int i = 0; i < 4; i++) deck.Add(new AttackCard("Lézer", 6, 1));
            deck.Add(new JammerCard());
            for (int i = 0; i < 2; i++) deck.Add(new ShieldCard("Pajzs", 5, 1));
            deck.Add(new ReloadCard());
            deck.Add(new RepairCard("Javítás", 5, 1));
            deck.Add(new AttackCard("Túltöltés", 12, 2));
            return deck;
        }

        
        public static List<Card> CreateRewardPool()
        {
            return new List<Card>
            {
                new AttackCard("Gyorslézer", 4, 0),
                new AttackCard("Plazmavágó", 15, 2),
                new ShieldCard("Páncélfal", 8, 1),
                new ShieldCard("Erőtér", 12, 2),
                new RepairCard("Nagy javítás", 10, 2),
                new JammerCard(),
                new ReloadCard(),
            };
        }
    }
}
