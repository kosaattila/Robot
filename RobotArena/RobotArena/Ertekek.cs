using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal abstract class Ertekek
    {
        public string Name { get; }
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }
        public int Shield { get; private set; }
        public bool IsDead => Hp <= 0;

        protected Ertekek(string name, int maxHp)
        {
            if (maxHp <= 0) throw new ArgumentOutOfRangeException(nameof(maxHp));
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
        }
        public int TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            int absorbed = Math.Min(Shield, amount);
            Shield -= absorbed;
            int lost = Math.Min(Hp, amount - absorbed);
            Hp -= lost;
            return lost;
        }

        public int Heal(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            int healed = Math.Min(amount, MaxHp - Hp);
            Hp += healed;
            return healed;
        }

        public void AddShield(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Shield += amount;
        }

        public void ResetShield()
        {
            Shield = 0;
        }

        public void IncreaseMaxHp(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            MaxHp += amount;
            Hp += amount;
        }
    }
}
