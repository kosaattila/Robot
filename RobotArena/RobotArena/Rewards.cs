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
    }
}
