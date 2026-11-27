using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class ConsoleView
    {
        public string ReadName()
        {
            while (true)
            {
                Console.Write("Add meg a neved: ");
                string name = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
                Console.WriteLine("A név nem lehet üres.");
            }
        }
    }
}
