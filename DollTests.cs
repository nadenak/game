using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class DollTests
    {
        private const int FieldWidth = 600;
        private const int FieldHeight = 600;

        private Doll doll;

        [SetUp]
        public void SetUp()
        {
            doll = new Doll(FieldWidth, FieldHeight);
        }

        [Test]
        public void ShouldStartInMiddleNearBottom()
        {
            Assert.That(doll.X, Is.EqualTo((FieldWidth - doll.Width) / 2));
            Assert.That(doll.Y, Is.EqualTo(FieldHeight - doll.Height - 10));
        }

        [Test]
        public void ShouldMoveBySpeed()
        {
            var startX = doll.X;

            doll.MoveLeft();
            Assert.That(doll.X, Is.EqualTo(startX - doll.Speed));

            doll.MoveRight();
            doll.MoveRight();
            Assert.That(doll.X, Is.EqualTo(startX + doll.Speed));
        }

        [Test]
        public void ShouldStopAtEdges()
        {
            for (var i = 0; i < 100; i++)
                doll.MoveLeft();

            Assert.That(doll.X, Is.EqualTo(0));

            for (var i = 0; i < 100; i++)
                doll.MoveRight();

            Assert.That(doll.X, Is.EqualTo(FieldWidth - doll.Width));
        }
    }
}
