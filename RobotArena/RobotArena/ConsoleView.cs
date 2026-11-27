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

        public void ShowStatus(Robot player, int matchNumber, int turnNumber)
        {
            Console.WriteLine();
            string playerLine = $"{player.Name} , HP {player.Hp}/{player.MaxHp} , Pajzs {player.Shield} energy {player.Energy}/{player.EnergyCap}";
            Console.WriteLine(playerLine);
        }
    }
}
