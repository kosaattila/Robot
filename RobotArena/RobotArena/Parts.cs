using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Part
    {
        public Part(string name, int startShield, int firstTurnEnergy, int damageBonus, int maxHpBonus)
        {
            Name = name;
            StartShield = startShield;
            FirstTurnEnergy = firstTurnEnergy;
            DamageBonus = damageBonus;
            MaxHpBonus = maxHpBonus;
        }

        public string Name { get; }
        public int StartShield { get; }
        public int FirstTurnEnergy { get; }
        public int DamageBonus { get; }
        public int MaxHpBonus { get; }

        public string Describe()
        {
            List<string> effects = new List<string>();
            if (StartShield > 0) effects.Add($"+{StartShield} kezdőpajzs");
            if (FirstTurnEnergy > 0) effects.Add($"+{FirstTurnEnergy} energia az 1. körben");
            if (DamageBonus > 0) effects.Add($"+{DamageBonus} sebzés");
            if (MaxHpBonus > 0) effects.Add($"+{MaxHpBonus} max HP");
            return $"{Name} ({string.Join(", ", effects)})";
        }

        public static List<Part> CreateAll()
        {
            return new List<Part>
            {
                new Part("Páncéllemez", 6, 0, 0, 0),
                new Part("Akkumulátor", 0, 1, 0, 0),
                new Part("Célzó", 0, 0, 1, 0),
                new Part("Cella", 0, 0, 0, 10),
            };
        }
    }
}
