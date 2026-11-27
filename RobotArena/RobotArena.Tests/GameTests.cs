using Microsoft.VisualStudio.TestTools.UnitTesting;
using static RobotArena.Card;

namespace RobotArena.Tests
{
    [TestClass]
    public class GameTests
    {
        // TODO: ide kerülnek a tesztek (K3, K4, K5 és az A4).
        // Futtatás: Test menü → Run All Tests (Test Explorer).
        [TestMethod]
        public void Draw_FiveFromStarterDeck_HandHasFiveAndPileHasFive()
        {
            Robot robot = new Robot("Teszt", 50, CardFactory.CreateStarterDeck(), new Random(1));
            robot.StartMatch();

            robot.Draw(5);

            Assert.AreEqual(5, robot.Hand.Count);
            Assert.AreEqual(5, robot.DrawPile.Count);
        }
    }
}
