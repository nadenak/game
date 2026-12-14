using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Models;

namespace Game.Tests
{
    internal static class TestHelper
    {
        private static readonly FieldInfo ItemsField =
            typeof(GameModel).GetField("items", BindingFlags.Instance | BindingFlags.NonPublic);

        private static List<FallingItem> GetMutableItems(GameModel model)
        {
            return (List<FallingItem>)ItemsField.GetValue(model);
        }

        public static void AddItem(GameModel model, FallingItem item) => GetMutableItems(model).Add(item);
        public static void ClearItems(GameModel model) => GetMutableItems(model).Clear();

        public static GameModel CreateStartedModel(FakeRecordStorage storage, int seed = 1)
        {
            var model = new GameModel(new Random(seed), storage);
            model.Start();
            return model;
        }

        public static FallingItem CreateItem(int x, int y, ItemType type, int points = 0)
        {
            const int size = 40;
            const int speed = 4;
            switch (type)
            {
                case ItemType.Clothes:
                case ItemType.Accessory:
                case ItemType.Cosmetics:
                    return new GoodItem(type, 0, size, size, speed, points, x, y, 0f, 0f);
                case ItemType.Bad: return new HarmfulItem(0, size, size, speed, x, y, 0f, 0f);
                case ItemType.Magnet: return new MagnetItem(size, size, speed, x, y, 0f, 0f);
                case ItemType.Shield: return new ShieldItem(size, size, speed, x, y, 0f, 0f);
                case ItemType.Reverse: return new ReverseItem(size, size, speed, x, y, 0f, 0f);
                case ItemType.Heart: return new HeartItem(size, size, speed, x, y, 0f, 0f);
                case ItemType.AntiBonus: return new AntiBonusItem(size, size, speed, x, y, 0f, 0f);
                case ItemType.ScoreMultiplier: return new MultiplierItem(size, size, speed, x, y, 0f, 0f);
                default: throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип предмета");
            }
        }

        public static FallingItem CreateItemAtDoll(GameModel model, ItemType type, int points) =>
            CreateItem(model.Doll.X + 10, model.Doll.Y, type, points);
        public static FallingItem CreateItemOnFloor(ItemType type) =>
            CreateItem(0, GameModel.FieldHeight - 2, type);

        public static void CatchItem(GameModel model, ItemType type, int points = 0)
        {
            AddItem(model, CreateItemAtDoll(model, type, points));
            model.Update();
        }
        public static void MissItem(GameModel model, ItemType type)
        {
            AddItem(model, CreateItemOnFloor(type));
            model.Update();
        }
        public static void RunTicks(GameModel model, int ticks)
        {
            for (var i = 0; i < ticks; i++) { model.Update(); ClearItems(model); }
        }
        public static void LoseAllLives(GameModel model)
        {
            for (var i = 0; i < GameModel.MaxLives; i++) AddItem(model, CreateItemOnFloor(ItemType.Clothes));
            model.Update();
        }
    }
}
