using System.Text;
using static RobotArena.Card;

namespace RobotArena
{
    internal class Game
    {
        private const int StartHp = 50;

        private enum MatchResult { Won, Quit }

        private readonly ConsoleView ui = new ConsoleView();
        private readonly Random random = new Random();

        public void Run()
        {
            ui.WriteLine(Texts.Title);
            ui.WriteLine();
            ui.WriteLine(Texts.Intro);
            ui.WriteLine();

            try
            {
                Play();
            }
            catch (InputClosedException)
            {
                ui.WriteLine();
                ui.WriteLine(Texts.QuitText);
                return;
            }

            ui.WaitForEnter();
        }

        private void Play()
        {
            string playerName = ui.ReadName();
            Robot player = new Robot(playerName, StartHp, CardFactory.CreateStarterDeck(), random);
            Enemy enemy = new Enemy("Rakodó", 30); // ideiglenes, a K5-ben a robots.txt-ből jön

            MatchResult result = PlayMatch(player, enemy, 1);
            if (result == MatchResult.Quit)
            {
                ui.WriteLine(Texts.QuitText);
            }
        }

        private MatchResult PlayMatch(Robot player, Enemy enemy, int matchNumber)
        {
            player.StartMatch();
            int turn = 0;

            while (true)
            {
                turn++;
                player.StartTurn();

                bool turnOver = false;
                while (!turnOver)
                {
                    ui.ShowStatus(player, enemy, matchNumber, turn);
                    int choice = ui.ChooseAction(player);
                    int handCount = player.Hand.Count;

                    if (choice == handCount + 2)
                    {
                        return MatchResult.Quit;
                    }
                    if (choice == handCount + 1)
                    {
                        turnOver = true;
                        continue;
                    }

                    int index = choice - 1;
                    if (!player.CanPlay(index))
                    {
                        ui.WriteLine(Texts.NoEnergy);
                        continue;
                    }

                    ui.WriteLine(player.PlayCard(index, enemy));
                    if (enemy.IsDead)
                    {
                        ui.WriteLine(Texts.MatchWonTexts.Pick(random));
                        return MatchResult.Won;
                    }
                }

                player.EndTurn();
            }
        }
    }
}
