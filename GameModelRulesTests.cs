using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class GameModelRulesTests
    {
        private GameModel model;

        [SetUp]
        public void SetUp()
        {
            model = TestHelper.CreateStartedModel(new FakeRecordStorage());
        }

        [Test]
        public void ShouldAddPointsForCaughtItem()
        {
            TestHelper.CatchItem(model, ItemType.Cosmetics, 3);

            Assert.That(model.Score, Is.EqualTo(3));
            Assert.That(model.Items, Is.Empty);
        }

        [Test]
        public void ShouldShowPopupWithPoints()
        {
            TestHelper.CatchItem(model, ItemType.Clothes, 2);

            Assert.That(model.Popups, Has.Count.EqualTo(1));
            var popup = model.Popups[0];
            Assert.That(popup.Points, Is.EqualTo(2));
            Assert.That(popup.TicksLeft, Is.EqualTo(ScorePopup.Duration));

            TestHelper.RunTicks(model, ScorePopup.Duration - 1);
            Assert.That(model.Popups, Has.Count.EqualTo(1));

            TestHelper.RunTicks(model, 1);
            Assert.That(model.Popups, Is.Empty);
        }

        [Test]
        public void ShouldLoseLifeForMissedGoodItem()
        {
            TestHelper.MissItem(model, ItemType.Clothes);

            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives - 1));
            Assert.That(model.Items, Is.Empty);
        }

        [Test]
        public void ShouldNotLoseLifeForMissedBadItem()
        {
            TestHelper.MissItem(model, ItemType.Bad);

            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives));
        }

        [Test]
        public void ShouldLoseLifeForCaughtBadItem()
        {
            TestHelper.CatchItem(model, ItemType.Bad);

            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives - 1));
            Assert.That(model.Score, Is.EqualTo(0));
        }

        [Test]
        public void ShouldProtectLivesWithShield()
        {
            TestHelper.CatchItem(model, ItemType.Shield);

            TestHelper.MissItem(model, ItemType.Clothes);
            TestHelper.CatchItem(model, ItemType.Bad);

            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives));
        }

        [Test]
        public void ShouldExpireShieldAfterEightSeconds()
        {
            TestHelper.CatchItem(model, ItemType.Shield);

            TestHelper.RunTicks(model, 8 * GameModel.TicksPerSecond - 1);
            Assert.That(model.ShieldTimer.IsActive, Is.True);

            TestHelper.RunTicks(model, 1);
            Assert.That(model.ShieldTimer.IsActive, Is.False);

            TestHelper.MissItem(model, ItemType.Clothes);
            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives - 1));
        }

        [Test]
        public void ShouldAddLifeForHeart()
        {
            TestHelper.MissItem(model, ItemType.Clothes);

            TestHelper.CatchItem(model, ItemType.Heart);
            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives));

            TestHelper.CatchItem(model, ItemType.Heart);
            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives));
        }

        [Test]
        public void ShouldReverseControls()
        {
            TestHelper.CatchItem(model, ItemType.Reverse);
            var startX = model.Doll.X;

            model.MoveDollLeft();
            Assert.That(model.Doll.X, Is.GreaterThan(startX));

            model.MoveDollRight();
            model.MoveDollRight();
            Assert.That(model.Doll.X, Is.LessThan(startX));
        }

        [Test]
        public void ShouldPullGoodItemWithMagnet()
        {
            TestHelper.CatchItem(model, ItemType.Magnet);
            var item = TestHelper.CreateItem(0, 100, ItemType.Clothes);
            TestHelper.AddItem(model, item);

            model.Update();

            Assert.That(item.X, Is.EqualTo(4));
        }

        [Test]
        public void ShouldNotPullShieldAndBadItems()
        {
            TestHelper.CatchItem(model, ItemType.Magnet);
            var shieldItem = TestHelper.CreateItem(0, 100, ItemType.Shield);
            var badItem = TestHelper.CreateItem(0, 100, ItemType.Bad);
            TestHelper.AddItem(model, shieldItem);
            TestHelper.AddItem(model, badItem);

            model.Update();

            Assert.That(shieldItem.X, Is.EqualTo(0));
            Assert.That(badItem.X, Is.EqualTo(0));
        }

        [Test]
        public void ShouldMultiplyPointsByFive()
        {
            TestHelper.CatchItem(model, ItemType.ScoreMultiplier);

            TestHelper.CatchItem(model, ItemType.Cosmetics, 3);

            Assert.That(model.Score, Is.EqualTo(15));
            Assert.That(model.Popups[0].Points, Is.EqualTo(15));
        }

        [Test]
        public void ShouldStopMultiplierAfterEightSeconds()
        {
            TestHelper.CatchItem(model, ItemType.ScoreMultiplier);

            TestHelper.RunTicks(model, 8 * GameModel.TicksPerSecond - 1);
            Assert.That(model.MultiplierTimer.IsActive, Is.True);

            TestHelper.RunTicks(model, 1);
            Assert.That(model.MultiplierTimer.IsActive, Is.False);

            TestHelper.CatchItem(model, ItemType.Clothes, 1);
            Assert.That(model.Score, Is.EqualTo(1));
        }
    }
}
