using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Enemy : Ertekek
    {
        private readonly List<EnemyStep> steps;
        private int stepIndex;

        private bool jammed;

        public bool IsJammed => jammed;
        public void ActivateJammer() => jammed = true;

        public Enemy(string name, int hp, IEnumerable<EnemyStep> steps) : base(name, hp)
        {
            this.steps = steps.ToList();
            if (this.steps.Count == 0)
            {
                throw new ArgumentException("Az ellenfélnek legalább egy lépése kell legyen.", nameof(steps));
            }
        }

        public EnemyStep PeekStep()
        {
            return steps[stepIndex];
        }

        public EnemyStep NextStep()
        {
            EnemyStep step = steps[stepIndex];
            stepIndex = (stepIndex + 1) % steps.Count;
            return step;
        }

        public string TakeTurn(Robot player, Random random)
        {
            ResetShield();
            return NextStep().Execute(this, player, random);
        }
        

        public bool ConsumeJammer()
        {
            bool was = jammed;
            jammed = false;
            return was;
        }

    }
}
