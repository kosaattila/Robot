using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal enum Difficulty
    {
        Easy,
        Normal,
        Hard
    }

    internal class DifficultySettings
    {
        public DifficultySettings(Difficulty level)
        {
            Level = level;
            switch (level)
            {
                case Difficulty.Easy:
                    StartHp = 60;
                    EnemyHpPercent = 80;
                    HealBetweenMatches = 15;
                    break;
                case Difficulty.Hard:
                    StartHp = 40;
                    EnemyHpPercent = 125;
                    HealBetweenMatches = 5;
                    break;
                default:
                    StartHp = 50;
                    EnemyHpPercent = 100;
                    HealBetweenMatches = 10;
                    break;
            }
        }

        public Difficulty Level { get; }
        public int StartHp { get; }
        public int EnemyHpPercent { get; }
        public int HealBetweenMatches { get; }
  
        public int ScaleEnemyHp(int hp)
        {
            return Math.Max(1, hp * EnemyHpPercent / 100);
        }
    }
}
