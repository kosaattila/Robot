using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class EnemyTemplate
    {
        public EnemyTemplate(string name, int hp, List<EnemyStep> steps)
        {
            Name = name;
            Hp = hp;
            Steps = steps;
        }

        public string Name { get; }
        public int Hp { get; }
        public List<EnemyStep> Steps { get; }

        public Enemy Create(int hp)
        {
            return new Enemy(Name, hp, Steps);
        }
    }

    internal static class EnemyLoader
    {
        public static List<EnemyTemplate> Load(string path)
        {
            List<EnemyTemplate> result = new List<EnemyTemplate>();
            if (!File.Exists(path)) return result;

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (IOException)
            {
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                return result;
            }

            foreach (string line in lines)
            {
                EnemyTemplate? template = ParseLine(line);
                if (template != null) result.Add(template);
            }
            return result;
        }
        public static EnemyTemplate? ParseLine(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 3) return null;

            string name = parts[0].Trim();
            if (name.Length == 0) return null;
            if (!int.TryParse(parts[1].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int hp) || hp <= 0)
            {
                return null;
            }

            List<EnemyStep> steps = new List<EnemyStep>();
            foreach (string code in parts[2].Split(','))
            {
                EnemyStep? step = EnemyStep.Parse(code);
                if (step == null) return null;
                steps.Add(step);
            }
            return new EnemyTemplate(name, hp, steps);
        }
    }
}
