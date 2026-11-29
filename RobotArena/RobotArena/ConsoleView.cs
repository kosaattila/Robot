using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class InputClosedException : Exception
    {

    }
    internal class ConsoleView
    {
        private string ReadLine()
        {
            string input = Console.ReadLine();
            if (input == null)
            {
                throw new InputClosedException();
            }
            return input;
        }

        public void WriteLine(string text = "")
        {
            Console.WriteLine(text);
        }

        public string ReadName()
        {
            while (true)
            {
                Console.Write("Nev: ");
                string name = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
                Console.WriteLine("Nem lehet ures");
            }
        }

        public int ReadNumber(int min, int max)
        {
            while (true)
            {
                Console.Write("> ");
                string input = ReadLine();
                if (int.TryParse(input, out int number) && number >= min && number <= max)
                {
                    return number;
                }
                Console.WriteLine($"{min} és {max} kozott legyen");
            }
        }

        public int Choose(List<string> items, int perRow = 3)
        {
            for (int i = 0; i < items.Count; i += perRow)
            {
                string sor = "";
                for (int j = i; j < Math.Min(i + perRow, items.Count); j++)
                {
                    string cell = $"{j + 1} {items[j]}";
                    sor += perRow > 1 ? cell.PadRight(28) : cell;
                }
                Console.WriteLine(sor.TrimEnd());
            }
            return ReadNumber(1, items.Count);
        }
        public void WaitForEnter()
        {
            Console.WriteLine("Nyomj Entert a kilépéshez.");
            try { Console.ReadLine(); } catch (IOException) { }
        }

        public int ChooseAction(Robot player)
        {
            List<string> items = player.Hand.Select(c => c.Describe()).ToList();
            items.Add("Kör vége");
            items.Add("Kilépés");
            return Choose(items);
        }

        public void ShowStatus(Robot player, Enemy enemy, int matchNumber, int turnNumber)
        {
            Console.WriteLine();
            Console.WriteLine($"{player.Name} | HP {player.Hp}/{player.MaxHp} | Pajzs {player.Shield} | Energia {player.Energy}/{player.EnergyCap} | {matchNumber}. meccs, {turnNumber}. kör");
            Console.WriteLine($"{enemy.Name} | HP {enemy.Hp}/{enemy.MaxHp} | Pajzs {enemy.Shield} | Következő lépés: {enemy.PeekStep().Describe(enemy.IsJammed)}");
            Console.WriteLine();
        }
        public Difficulty ChooseDifficulty()
        {
            Difficulty[] levels = Enum.GetValues<Difficulty>();
            Console.WriteLine("Válassz nehézséget:");
            int choice = Choose(levels.Select(l => l.ToString()).ToList());
            return levels[choice - 1];
        }
        public void ShowLeaderboard(IReadOnlyList<LeaderboardEntry> entries)
        {
            Console.WriteLine();
            Console.WriteLine("Top 10:");
            if (entries.Count == 0)
            {
                Console.WriteLine("(még nincs eredmény)");
            }
            for (int i = 0; i < entries.Count; i++)
            {
                Console.WriteLine($"{i + 1,2}. {entries[i].Name,-20} {entries[i].Score,5}  ({entries[i].Difficulty})");
            }
        }
    }
}
