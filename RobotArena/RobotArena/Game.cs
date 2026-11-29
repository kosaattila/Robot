using System.Numerics;
using System.Text;
using static RobotArena.Card;
using static RobotArena.DifficultySettings;

namespace RobotArena
{
    internal class Game
    {
        private const string RobotsFile = "robots.txt";
        private const string LeaderboardFile = "leaderboard.txt";

        private const int ServiceHeal = 15;

        private enum MatchResult { Won, Lost, Quit }
        private enum Outcome { Champion, GameOver, Quit }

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

            Leaderboard leaderboard = new Leaderboard(LeaderboardFile);
            if (!leaderboard.Load())
            {
                ui.WriteLine("A ranglista nem olvasható, üres ranglistával indulunk.");
            }

            string playerName = ui.ReadName();
            DifficultySettings settings = new DifficultySettings(ui.ChooseDifficulty());

            Robot player = new Robot(playerName, settings.StartHp, CardFactory.CreateStarterDeck(), random);
            Rewards rewards = new Rewards(random);

            int defeated = 0;
            Outcome outcome = Outcome.Champion;

            for (int i = 0; i < templates.Count; i++)
            {
                Enemy enemy = templates[i].Create(settings.ScaleEnemyHp(templates[i].Hp));
                MatchResult result = PlayMatch(player, enemy, i + 1);
                if (result == MatchResult.Lost)
                {
                    outcome = Outcome.GameOver;
                    break;
                }
                if (result == MatchResult.Quit)
                {
                    outcome = Outcome.Quit;
                    break;
                }

                defeated++;
                if (i < templates.Count - 1)
                {
                    AfterWin(player, settings, rewards);
                }
            }

            ShowEnd(outcome, defeated, templates.Count, player, settings, leaderboard, playerName);
        }


        private void ShowEnd(Outcome outcome, int defeated, int total, Robot player,DifficultySettings settings, Leaderboard leaderboard, string playerName)
        {
            ui.WriteLine();
            if (outcome == Outcome.Champion)
            {
                ui.WriteLine(Texts.Champion);
            }
            else if (outcome == Outcome.GameOver)
            {
                ui.WriteLine(Texts.GameOver);
            }
            else
            {
                ui.WriteLine(Texts.QuitText);
            }

            ui.WriteLine($"Legyőzött robotok: {defeated}/{total}");
            ui.WriteLine($"Megmaradt HP: {player.Hp}/{player.MaxHp}");

            int score = ScoreCalculator.Calculate(outcome == Outcome.Champion, defeated, player.Hp, player.MaxHp, settings);
            ui.WriteLine($"Pontszám: {score}");

            if (outcome == Outcome.Quit)
            {
                ui.WriteLine("Kilépéskor a pontszám nem kerül a ranglistára.");
            }
            else if (!leaderboard.Submit(playerName, score, settings.Level))
            {
                ui.WriteLine("A ranglistát nem sikerült elmenteni.");
            }

            ui.ShowLeaderboard(leaderboard.Entries);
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
                player.StartTurn(turn == 1);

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
        private void AfterWin(Robot player, DifficultySettings settings, Rewards rewards)
        {
            ui.WriteLine();
            int healed = player.Heal(settings.HealBetweenMatches);
            ui.WriteLine($"Javítás: +{healed} HP ({player.Hp}/{player.MaxHp}).");

            OfferNewCard(player, rewards);
            OfferPart(player, rewards);
            Service(player);
        }

        private void OfferPart(Robot player, Rewards rewards)
        {
            Part part = rewards.RollPart();
            if (part == null) return;

            player.AddPart(part);
            ui.WriteLine();
            ui.WriteLine($"{Texts.PartFound} {part.Describe()}");
        }


        private void OfferNewCard(Robot player, Rewards rewards)
        {
            ui.WriteLine();
            ui.WriteLine(Texts.NewCardsIntro);
            List<Card> offered = rewards.OfferCards(3);
            List<string> items = offered.Select(c => c.Describe()).ToList();
            items.Add("Kihagyom");

            int choice = ui.Choose(items);
            if (choice <= offered.Count)
            {
                Card picked = offered[choice - 1];
                player.AddCard(picked);
                ui.WriteLine($"{picked.Name} bekerult a pakliba.");
            }
        }

        private void Service(Robot player)
        {
            ui.WriteLine();
            ui.WriteLine(Texts.ServiceIntro);
            while (true)
            {
                List<Card> removable = player.Cards.Where(player.CanRemoveCard).ToList();
                List<string> items = new List<string> { $"+{ServiceHeal} HP" };
                if (removable.Count > 0)
                {
                    items.Add("Egy lap vegleges torlese a paklibol");
                }

                int choice = ui.Choose(items, 1);
                if (choice == 1)
                {
                    int healed = player.Heal(ServiceHeal);
                    ui.WriteLine($"Javitas: +{healed} HP ({player.Hp}/{player.MaxHp}).");
                    return;
                }

                List<string> cardItems = removable.Select(c => c.Describe()).ToList();
                cardItems.Add("Megse");
                int cardChoice = ui.Choose(cardItems);
                if (cardChoice <= removable.Count)
                {
                    Card removed = removable[cardChoice - 1];
                    player.RemoveCard(removed);
                    ui.WriteLine($"{removed.Name} torolve let a paklibol.");
                    return;
                }
            }
        }
    }
}
