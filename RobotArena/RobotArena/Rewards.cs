using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Rewards
    {
        private readonly Random random;
        private readonly List<Part> unownedParts = Part.CreateAll();

        public Rewards(Random random)
        {
            this.random = random;
        }

        public List<Card> OfferCards(int count)
        {
            List<Card> pool = CardFactory.CreateRewardPool();
            pool.Shuffle(random);
            return pool.Take(count).ToList();
        }
        public Part RollPart()
        {
            if (unownedParts.Count == 0 || random.Next(100) >= 50)
            {
                return null;
            }
            Part part = unownedParts[random.Next(unownedParts.Count)];
            unownedParts.Remove(part);
            return part;
        }
    }
}
