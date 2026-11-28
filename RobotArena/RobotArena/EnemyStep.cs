using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal abstract class EnemyStep
    {
        public abstract string Describe();
        public abstract string Execute(Enemy self, Robot player, Random random);

        public static EnemyStep? Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            char kind = char.ToUpperInvariant(text[0]);
            if (!int.TryParse(text.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value <= 0)
            {
                return null;
            }

            switch (kind)
            {
                case 'T': return new AttackStep(value);
                case 'P': return new BlockStep(value);
                default: return null;
            }
        }
    }

    internal class AttackStep : EnemyStep
    {
        public AttackStep(int damage)
        {
            Damage = damage;
        }

        public int Damage { get; }

        public override string Describe() => $"támadás {Damage}";

        public override string Execute(Enemy self, Robot player, Random random)
        {
            player.TakeDamage(Damage);
            return $"{self.Name} {Texts.EnemyAttackTexts.Pick(random)} {Damage} sebzés. {player.Name}: HP {player.Hp}/{player.MaxHp}";
        }
    }

    internal class BlockStep : EnemyStep
    {
        private readonly int value;

        public BlockStep(int value)
        {
            this.value = value;
        }

        public override string Describe() => $"pajzs {value}";

        public override string Execute(Enemy self, Robot player, Random random)
        {
            self.AddShield(value);
            return $"{self.Name} {Texts.EnemyBlockTexts.Pick(random)} Pajzs: +{value}";
        }
    }
}
