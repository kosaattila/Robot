using Microsoft.VisualStudio.TestTools.UnitTesting;
using static RobotArena.Card;
using static RobotArena.DifficultySettings;

namespace RobotArena.Tests
{
    [TestClass]
    public class GameTests
    {
        // TODO: ide kerülnek a tesztek (K3, K4, K5 és az A4).
        // Futtatás: Test menü → Run All Tests (Test Explorer).
        private Robot robot = null!;
        private Enemy enemy = null!;
        [TestInitialize]
        public void Setup()
        {
            robot = new Robot("Teszt", 50, CardFactory.CreateStarterDeck(), new Random(1));
            enemy = new Enemy("Rakodó", 30, new EnemyStep[] { new AttackStep(7), new AttackStep(7), new BlockStep(5) });
        }

        
        private static Robot CreateRobotWith(Func<Card> createCard, int count = 10)
        {
            List<Card> deck = Enumerable.Range(0, count).Select(_ => createCard()).ToList();
            return new Robot("Teszt", 50, deck, new Random(1));
        }

        
        [TestMethod]
        public void Draw_FiveFromStarterDeck_HandHasFiveAndPileHasFive()
        {
            robot.StartMatch();
            robot.Draw(5);

            Assert.AreEqual(5, robot.Hand.Count);
            Assert.AreEqual(5, robot.DrawPile.Count);
        }

        
        [TestMethod]
        public void TakeDamage_NoShield_ReducesHp()
        {
            robot.TakeDamage(6);

            Assert.AreEqual(44, robot.Hp);
        }

        
        [TestMethod]
        public void Heal_BetweenMatches_DoesNotExceedMaxHp()
        {
            robot.TakeDamage(5);
            robot.Heal(10);

            Assert.AreEqual(50, robot.Hp);
        }

        
        [TestMethod]
        public void TakeDamage_ShieldAbsorbsFirst_ShieldZeroAndHpDownByThree()
        {
            robot.AddShield(5);
            robot.TakeDamage(8);

            Assert.AreEqual(0, robot.Shield);
            Assert.AreEqual(47, robot.Hp);
        }

        [TestMethod]
        public void PlayCard_TwoOneEnergyCards_LeavesOneEnergy()
        {
            Robot lasers = CreateRobotWith(() => new AttackCard("Lézer", 6, 1));
            lasers.StartMatch();
            lasers.StartTurn(true);

            lasers.PlayCard(0, enemy);
            lasers.PlayCard(0, enemy);

            Assert.AreEqual(1, lasers.Energy);
        }

        [TestMethod]
        public void Draw_EmptyPile_DiscardBecomesNewPileAndNoCardIsLost()
        {
            Robot lasers = CreateRobotWith(() => new AttackCard("Lézer", 6, 1));
            lasers.StartMatch();
            lasers.Draw(10);   
            lasers.EndTurn();  

            lasers.Draw(5);

            Assert.AreEqual(5, lasers.Hand.Count);
            Assert.AreEqual(5, lasers.DrawPile.Count);
            Assert.AreEqual(0, lasers.DiscardPile.Count);
            Assert.AreEqual(10, lasers.Hand.Count + lasers.DrawPile.Count + lasers.DiscardPile.Count);
        }

        [TestMethod]
        public void NextStep_ThreeStepEnemy_FourthStepIsTheFirstAgain()
        {
            EnemyStep first = enemy.NextStep();
            enemy.NextStep();
            enemy.NextStep();
            EnemyStep fourth = enemy.NextStep();

            Assert.AreSame(first, fourth);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void PlayCard_NotEnoughEnergy_Throws()
        {
            Robot overloads = CreateRobotWith(() => new AttackCard("Túltöltés", 12, 2));
            overloads.StartMatch();
            overloads.StartTurn(true); 

            overloads.PlayCard(0, enemy); 
            overloads.PlayCard(0, enemy); 
        }

        [TestMethod]
        public void Score_ChampionAndGameOverAndDifficulty()
        {
            DifficultySettings normal = new DifficultySettings(Difficulty.Normal);
            DifficultySettings easy = new DifficultySettings(Difficulty.Easy);

            Assert.AreEqual(170, ScoreCalculator.Calculate(true, 5, 35, 50, normal));
            Assert.AreEqual(132, ScoreCalculator.Calculate(true, 5, 13, 40, normal));
            Assert.AreEqual(30, ScoreCalculator.Calculate(false, 3, 0, 50, normal));
            Assert.AreEqual(85, ScoreCalculator.Calculate(true, 5, 35, 50, easy));
        }
        [TestMethod]
        public void Jammer_HalvesNextAttackRoundedDown()
        {
            enemy.ActivateJammer();

            new AttackStep(7).Execute(enemy, robot, new Random(1));

            Assert.AreEqual(47, robot.Hp);
            Assert.IsFalse(enemy.IsJammed);
        }
    }
}
