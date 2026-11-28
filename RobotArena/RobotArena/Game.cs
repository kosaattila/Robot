using System.Text;
using static RobotArena.Card;

namespace RobotArena
{
    internal class Game
    {
        private const string RobotsFile = "robots.txt";
        private const int StartHp = 50;
        private const int HealBetweenMatches = 10;

        private enum MatchResult { Won, Lost, Quit }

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
            List<EnemyTemplate> templates = EnemyLoader.Load(RobotsFile);
            if (templates.Count == 0)
            {
                ui.WriteLine(Texts.FileError);
                return;
            }

            string playerName = ui.ReadName();
            Robot player = new Robot(playerName, StartHp, CardFactory.CreateStarterDeck(), random);

            for (int i = 0; i < templates.Count; i++)
            {
                Enemy enemy = templates[i].Create();
                MatchResult result = PlayMatch(player, enemy, i + 1);
                if (result != MatchResult.Won)
                {
                    break;
                }

                if (i < templates.Count - 1)
                {
                    int healed = player.Heal(HealBetweenMatches);
                    ui.WriteLine($"Javítás: +{healed} HP ({player.Hp}/{player.MaxHp}).");
                }
            }
        }

        private MatchResult PlayMatch(Robot player, Enemy enemy, int matchNumber)
        {
            ui.WriteLine();
            ui.WriteLine($"=== {matchNumber}. meccs: {enemy.Name} ===");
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
                        ui.WriteLine($"Legyőzted: {enemy.Name}.");
                        return MatchResult.Won;
                    }
                }

                player.EndTurn();
                ui.WriteLine(enemy.TakeTurn(player, random));
                if (player.IsDead)
                {
                    return MatchResult.Lost;
                }
            }
        }
    }
}
