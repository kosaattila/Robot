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
        public int ScoreMultiplierPercent { get; }
        public DifficultySettings(Difficulty level)
        {
            Level = level;
            switch (level)
            {
                case Difficulty.Easy:
                    StartHp = 60;
                    EnemyHpPercent = 80;
                    HealBetweenMatches = 15;
                    ScoreMultiplierPercent = 50;
                    break;
                case Difficulty.Hard:
                    StartHp = 40;
                    EnemyHpPercent = 125;
                    HealBetweenMatches = 5;
                    ScoreMultiplierPercent = 150;
                    break;
                default:
                    StartHp = 50;
                    EnemyHpPercent = 100;
                    HealBetweenMatches = 10;
                    ScoreMultiplierPercent = 100;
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
        internal static class ScoreCalculator
        {            
            public static int Calculate(bool champion, int defeated, int hp, int maxHp, DifficultySettings settings)
            {
                int baseScore = champion ? 100 + hp * 100 / maxHp : defeated * 10;
                return baseScore * settings.ScoreMultiplierPercent / 100;
            }
        }
    }
}
