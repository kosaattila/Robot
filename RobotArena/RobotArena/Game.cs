using System.Text;

namespace RobotArena
{
    internal class Game
    {
        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8; // hogy az ékezetes betűk jól jelenjenek meg
            Console.WriteLine(Texts.Title);
            Console.WriteLine();
            Console.WriteLine(Texts.Intro);
            Console.WriteLine();

            // TODO: a játék főciklusa (K1-K6)
            //Nev
            Console.WriteLine("Add meg a neved: ");
            string playerName = Console.ReadLine();
            while (playerName == string.Empty)
            {
                Console.WriteLine("Add meg a neved: ");
                playerName = Console.ReadLine();
            }
            playerName = "RX-" + playerName;
            Console.WriteLine(playerName);

            Console.WriteLine("Nyomj meg egy billentyűt a kilépéshez.");
            Console.ReadKey(true);
        }
    }
}
