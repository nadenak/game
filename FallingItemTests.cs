using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class FallingItemTests
    {
        [Test]
        public void ShouldFallDownBySpeed()
        {
            var item = new GoodItem(ItemType.Clothes, 0, 40, 40, 5, 1, 70, 10, 0f, 0f);
            item.Fall();
            Assert.That(item.Y, Is.EqualTo(15));
            Assert.That(item.X, Is.EqualTo(70));
        }

        [Test]
        public void ShouldRotateBySpeedInBothDirections()
        {
            var clockwiseItem = new GoodItem(ItemType.Clothes, 0, 40, 40, 5, 1, 0, 0, 1f, 0.5f);
            var counterClockwiseItem = new GoodItem(ItemType.Clothes, 0, 40, 40, 5, 1, 0, 0, 10f, -0.5f);
            clockwiseItem.Fall();
            counterClockwiseItem.Fall();
            Assert.That(clockwiseItem.Angle, Is.EqualTo(1.5f));
            Assert.That(counterClockwiseItem.Angle, Is.EqualTo(9.5f));
        }

        [Test]
        public void ShouldExposeRotationSpeedAsReadOnlyValue()
        {
            var item = new GoodItem(ItemType.Clothes, 0, 40, 40, 5, 1, 0, 0, 0f, 0.5f);
            Assert.That(item.RotationSpeed, Is.EqualTo(0.5f));
        }
    }
}
