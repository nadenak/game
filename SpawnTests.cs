using System;
using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class SpawnTests
    {
        private const int Draws = 20000;

        private GameModel model;

        [SetUp]
        public void SetUp()
        {
            model = TestHelper.CreateStartedModel(new FakeRecordStorage());
        }

        [Test]
        public void ShouldNotChooseHeartWhenLivesAreFull()
        {
            var isHeartChosen = false;
            for (var i = 0; i < Draws; i++)
            {
                if (model.ChooseType() == ItemType.Heart)
                    isHeartChosen = true;
            }

            Assert.That(isHeartChosen, Is.False);
        }

        [Test]
        public void ShouldChooseOnlyBadItemsDuringAntiBonus()
        {
            TestHelper.CatchItem(model, ItemType.AntiBonus);
            Assert.That(model.AntiBonusTimer.IsActive, Is.True);

            var isOtherItemCreated = false;
            for (var i = 0; i < Draws; i++)
            {
                TestHelper.ClearItems(model);
                model.SpawnItem();
                if (model.Items[0].Type != ItemType.Bad)
                    isOtherItemCreated = true;
            }

            Assert.That(isOtherItemCreated, Is.False);
        }

        [TestCase(ItemType.Magnet)]
        [TestCase(ItemType.ScoreMultiplier)]
        public void ShouldNotRepeatBonusAlreadyFalling(ItemType bonus)
        {
            TestHelper.AddItem(model, TestHelper.CreateItem(0, -50, bonus));

            var isBonusRepeated = false;
            for (var i = 0; i < Draws; i++)
            {
                if (model.ChooseType() == bonus)
                    isBonusRepeated = true;
            }

            Assert.That(isBonusRepeated, Is.False);
        }

        [Test]
        public void ShouldCreateValidItems()
        {
            for (var i = 0; i < 3000; i++)
            {
                TestHelper.ClearItems(model);
                model.SpawnItem();
                var item = model.Items[0];

                Assert.That(item.Y, Is.EqualTo(-item.Height));
                Assert.That(item.X, Is.InRange(0, GameModel.FieldWidth - item.Width));
                Assert.That(item.Speed, Is.EqualTo(4));
                Assert.That(Math.Abs(item.RotationSpeed), Is.InRange(0.25f, 0.6f));
                Assert.That(item.Points, Is.EqualTo(GetExpectedPoints(item.Type)));
            }
        }

        [Test]
        public void ShouldChooseMultiplierRarerThanMagnet()
        {
            var multiplierCount = 0;
            var magnetCount = 0;
            for (var i = 0; i < Draws; i++)
            {
                var type = model.ChooseType();
                if (type == ItemType.ScoreMultiplier)
                    multiplierCount++;

                if (type == ItemType.Magnet)
                    magnetCount++;
            }

            Assert.That(multiplierCount, Is.GreaterThan(0));
            Assert.That(multiplierCount, Is.LessThan(magnetCount));
        }

        private static int GetExpectedPoints(ItemType type)
        {
            switch (type)
            {
                case ItemType.Clothes:
                    return 1;
                case ItemType.Accessory:
                    return 2;
                case ItemType.Cosmetics:
                    return 3;
                default:
                    return 0;
            }
        }
    }
}
