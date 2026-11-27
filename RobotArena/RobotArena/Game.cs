using System.Text;

namespace RobotArena
{
    internal class Game
    {
        private readonly ConsoleView console = new ConsoleView();
        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8; // hogy az ékezetes betűk jól jelenjenek meg
            console.WriteLine(Texts.Title);
            console.WriteLine();
            console.WriteLine(Texts.Intro);
            console.WriteLine();


            // TODO: a játék főciklusa (K1-K6)
            Play();
        }

        private void Play()
        {
            string playerName = console.ReadName();
        }
    }
}
