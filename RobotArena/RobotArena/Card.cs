using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal abstract class Card
    {
        protected Card(string name, int value, int cost)
        {
            Name = name;
            Value = value;
            Cost = cost;
        }

        public string Name { get; }
        public int Value { get; }
        public int Cost { get; }

       
        public virtual bool IsAttack => false;

        public abstract string Play(Robot player, Enemy enemy, Random random);

        public string Describe()
        {
            return Value > 0 ? $"{Name} ({Value}, {Cost}E)" : $"{Name} ({Cost}E)";
        }
    }

    internal class AttackCard : Card
    {
        public AttackCard(string name, int value, int cost) : base(name, value, cost)
        {
        }

        public override bool IsAttack => true;

        public override string Play(Robot player, Enemy enemy, Random random)
        {
            int damage = Value + player.DamageBonus;
            enemy.TakeDamage(damage);
            return $"{Texts.AttackTexts.Pick(random)} {Name}: {damage} sebzés. {enemy.Name}: HP {enemy.Hp}/{enemy.MaxHp}";
        }
    }

    internal class ShieldCard : Card
    {
        public ShieldCard(string name, int value, int cost) : base(name, value, cost)
        {
        }

        public override string Play(Robot player, Enemy enemy, Random random)
        {
            player.AddShield(Value);
            return $"{Texts.BlockTexts.Pick(random)} {Name}: +{Value} pajzs. Pajzsod: {player.Shield}";
        }
    }

    internal class RepairCard : Card
    {
        public RepairCard(string name, int value, int cost) : base(name, value, cost)
        {
        }

        public override string Play(Robot player, Enemy enemy, Random random)
        {
            int healed = player.Heal(Value);
            return $"{Texts.RepairTexts.Pick(random)} {Name}: +{healed} HP. HP: {player.Hp}/{player.MaxHp}";
        }
    }

    
    internal class JammerCard : Card
    {
        public JammerCard() : base("Zavaró jel", 0, 1)
        {
        }

        public override string Play(Robot player, Enemy enemy, Random random)
        {
            enemy.ActivateJammer();
            return Texts.JammerText;
        }
    }

   
    internal class ReloadCard : Card
    {
        public ReloadCard() : base("Újratöltés", 0, 1)
        {
        }

        public override string Play(Robot player, Enemy enemy, Random random)
        {
            player.Draw(2);
            return Texts.ReloadText;
        }
    }
}
