using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Game.Models
{
    public class GameModel
    {
        public const int FieldWidth = 600;
        public const int FieldHeight = 600;

        public const int TicksPerSecond = 50;
        public const int DollCount = 3;
        public const int WardrobeCount = 3;
        public const int MaxLives = 3;

        private const int PointsPerLevel = 20;

        private const int BadChance = 4;
        private const int BonusChance = 8;
        private const int HeartChance = 40;
        private const int MultiplierChance = 80;

        private const int MultiplierFactor = 5;
        private const int MagnetPull = 4;
        private const int MagnetSeconds = 6;
        private const int ShieldSeconds = 8;
        private const int ReverseSeconds = 6;
        private const int AntiBonusSeconds = 6;
        private const int MultiplierSeconds = 8;

        private readonly Random random;
        private readonly IRecordStorage recordStorage;
        private readonly DifficultyManager difficultyManager = new DifficultyManager();
        private readonly BonusTimer[] timers;
        private int spawnCounter;
        private readonly List<FallingItem> items = new List<FallingItem>();
        private readonly List<ScorePopup> popups = new List<ScorePopup>();
        private readonly ReadOnlyCollection<FallingItem> readOnlyItems;
        private readonly ReadOnlyCollection<ScorePopup> readOnlyPopups;

        public event EventHandler StateChanged;
        private void NotifyStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);

        public Doll Doll { get; private set; }

        public IReadOnlyList<FallingItem> Items => readOnlyItems;

        public IReadOnlyList<ScorePopup> Popups => readOnlyPopups;

        public BonusTimer MagnetTimer { get; } = new BonusTimer(MagnetSeconds * TicksPerSecond);

        public BonusTimer ShieldTimer { get; } = new BonusTimer(ShieldSeconds * TicksPerSecond);

        public BonusTimer ReverseTimer { get; } = new BonusTimer(ReverseSeconds * TicksPerSecond);

        public BonusTimer AntiBonusTimer { get; } = new BonusTimer(AntiBonusSeconds * TicksPerSecond);

        public BonusTimer MultiplierTimer { get; } = new BonusTimer(MultiplierSeconds * TicksPerSecond);

        public int Score { get; private set; }

        public int Lives { get; private set; }

        public int Level { get; private set; }

        public int Record { get; private set; }

        public int SelectedDoll { get; private set; }

        public int SelectedWardrobe { get; private set; }

        public bool IsNewRecord { get; private set; }

        public bool IsRunning { get; private set; }

        public bool IsPaused { get; private set; }

        public bool IsGameOver { get; private set; }

        public bool IsRulesScreenOpen { get; private set; }

        public bool IsChoiceScreenOpen { get; private set; }

        private int CurrentSpeed => difficultyManager.GetFallSpeed(Level, Lives);
        private int CurrentSpawnInterval => difficultyManager.GetSpawnInterval(CurrentSpeed, Lives);

        public GameModel(Random random = null, IRecordStorage recordStorage = null)
        {
            this.random = random ?? new Random();
            this.recordStorage = recordStorage ?? new FileRecordStorage();
            timers = new[] { MagnetTimer, ShieldTimer, ReverseTimer, AntiBonusTimer, MultiplierTimer };
            readOnlyItems = items.AsReadOnly();
            readOnlyPopups = popups.AsReadOnly();
            Record = this.recordStorage.Load();
            Reset();
        }

        public void SelectDoll(int index)
        {
            if (IsRunning || index < 0 || index >= DollCount)
            {
                return;
            }

            SelectedDoll = index;
            NotifyStateChanged();
        }

        public void SelectWardrobe(int index)
        {
            if (IsRunning || index < 0 || index >= WardrobeCount)
            {
                return;
            }

            SelectedWardrobe = index;
            NotifyStateChanged();
        }

        public void OpenRules()
        {
            if (IsRunning) return;
            IsRulesScreenOpen = true;
            IsChoiceScreenOpen = false;
            NotifyStateChanged();
        }

        public void OpenChoice()
        {
            if (IsRunning) return;
            IsChoiceScreenOpen = true;
            IsRulesScreenOpen = false;
            NotifyStateChanged();
        }

        public void GoBack()
        {
            IsRulesScreenOpen = false;
            IsChoiceScreenOpen = false;
            NotifyStateChanged();
        }

        public void Start()
        {
            Reset();
            IsRunning = true;
            NotifyStateChanged();
        }

        public void Reset()
        {
            Doll = new Doll(FieldWidth, FieldHeight);
            items.Clear();
            popups.Clear();
            foreach (var timer in timers) timer.Stop();
            Score = 0;
            Lives = MaxLives;
            Level = 1;
            spawnCounter = 0;
            IsNewRecord = false;
            IsRunning = false;
            IsPaused = false;
            IsGameOver = false;
            IsRulesScreenOpen = false;
            IsChoiceScreenOpen = false;
            NotifyStateChanged();
        }

        public void TogglePause()
        {
            if (IsRunning)
            {
                IsPaused = !IsPaused;
                NotifyStateChanged();
            }
        }

        public void MoveDollLeft()
        {
            if (ReverseTimer.IsActive)
                Doll.MoveRight();
            else
                Doll.MoveLeft();
        }

        public void MoveDollRight()
        {
            if (ReverseTimer.IsActive)
                Doll.MoveLeft();
            else
                Doll.MoveRight();
        }

        public void Update()
        {
            if (!IsRunning || IsPaused)
            {
                return;
            }

            foreach (var timer in timers)
            {
                timer.Tick();
            }

            UpdatePopups();
            TrySpawnItem();
            UpdateItems();
            if (Lives <= 0)
            {
                FinishGame();
            }
            NotifyStateChanged();
        }

        internal ItemType ChooseType()
        {
            if (AntiBonusTimer.IsActive)
            {
                return ItemType.Bad;
            }

            if (Lives < MaxLives && !IsOnField(ItemType.Heart) && random.Next(HeartChance) == 0)
            {
                return ItemType.Heart;
            }

            if (IsBonusAvailable(ItemType.ScoreMultiplier, MultiplierTimer) && random.Next(MultiplierChance) == 0)
            {
                return ItemType.ScoreMultiplier;
            }

            if (random.Next(BonusChance) == 0)
            {
                var bonuses = GetAvailableBonuses();
                if (bonuses.Count > 0)
                {
                    return bonuses[random.Next(bonuses.Count)];
                }
            }

            if (random.Next(BadChance) == 0)
            {
                return ItemType.Bad;
            }

            return (ItemType)random.Next(3);
        }

        internal void SpawnItem()
        {
            var type = ChooseType();
            var variant = IsBonus(type) ? 0 : random.Next(2);
            var (width, height) = GetItemSize(type, variant);

            var rotationSpeed = (float)(0.25 + random.NextDouble() * 0.35);
            if (random.Next(2) == 0)
            {
                rotationSpeed = -rotationSpeed;
            }

            var x = random.Next(0, FieldWidth - width + 1);
            x = FindReachableSpawnX(x, width, height, CurrentSpeed);
            var angle = random.Next(-20, 21);
            FallingItem item;
            if (IsGood(type))
                item = new GoodItem(type, variant, width, height, CurrentSpeed, (int)type + 1, x, -height, angle, rotationSpeed);
            else if (type == ItemType.Bad)
                item = new HarmfulItem(variant, width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
            else
                item = CreateBonusItem(type, width, height, x, angle, rotationSpeed);
            items.Add(item);
        }

        private static bool IsGood(ItemType type)
        {
            return type == ItemType.Clothes
                || type == ItemType.Accessory
                || type == ItemType.Cosmetics;
        }

        private static bool IsBonus(ItemType type)
        {
            return type == ItemType.Magnet
                || type == ItemType.Shield
                || type == ItemType.Reverse
                || type == ItemType.Heart
                || type == ItemType.AntiBonus
                || type == ItemType.ScoreMultiplier;
        }

        private static (int Width, int Height) GetItemSize(ItemType type, int variant)
        {
            return (type, variant) switch
            {
                (ItemType.Clothes, 0) => (47, 60),
                (ItemType.Clothes, 1) => (60, 49),
                (ItemType.Accessory, 0) => (60, 57),
                (ItemType.Accessory, 1) => (70, 18),
                (ItemType.Cosmetics, 0) => (20, 70),
                (ItemType.Cosmetics, 1) => (45, 60),
                (ItemType.Bad, 0) => (64, 56),
                (ItemType.Bad, 1) => (56, 64),
                (ItemType.Magnet, 0) => (49, 50),
                (ItemType.Shield, 0) => (49, 55),
                (ItemType.Reverse, 0) => (50, 50),
                (ItemType.Heart, 0) => (40, 33),
                (ItemType.AntiBonus, 0) => (60, 57),
                (ItemType.ScoreMultiplier, 0) => (49, 50),
                _ => throw new InvalidOperationException("Неизвестный предмет")
            };
        }

        private int FindReachableSpawnX(int spawnX, int itemWidth, int itemHeight, int fallSpeed)
        {
            var ticksToCatchHeight = Math.Max(1, Doll.Y / Math.Max(1, fallSpeed));
            var maxTravel = ticksToCatchHeight * Doll.Speed;
            var minDollX = Math.Max(0, Doll.X - maxTravel);
            var maxDollX = Math.Min(FieldWidth - Doll.Width, Doll.X + maxTravel);
            var itemMinDollX = Math.Max(0, spawnX - Doll.Width);
            var itemMaxDollX = Math.Min(FieldWidth - Doll.Width, spawnX + itemWidth);

            if (itemMaxDollX >= minDollX && itemMinDollX <= maxDollX)
                return spawnX;

            var targetDollX = itemMaxDollX < minDollX ? minDollX : maxDollX;
            return Math.Max(0, Math.Min(FieldWidth - itemWidth, targetDollX + Doll.Width / 2 - itemWidth / 2));
        }

        private void TrySpawnItem()
        {
            spawnCounter++;
            if (spawnCounter < CurrentSpawnInterval)
            {
                return;
            }

            spawnCounter = 0;
            SpawnItem();
        }

        private void UpdateItems()
        {
            for (var i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];
                item.Speed = CurrentSpeed;
                if (MagnetTimer.IsActive && IsGood(item.Type))
                    PullToDoll(item);

                item.Fall();
                if (item.Bounds.Intersects(Doll.Bounds))
                {
                    CatchItem(item);
                    items.RemoveAt(i);
                }
                else if (item.Y > FieldHeight)
                {
                    item.Miss(this);
                    items.RemoveAt(i);
                }
            }
        }

        private void CatchItem(FallingItem item) => item.Catch(this);

        private FallingItem CreateBonusItem(ItemType type, int width, int height, int x, float angle, float rotationSpeed)
        {
            switch (type)
            {
                case ItemType.Magnet: return new MagnetItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                case ItemType.Shield: return new ShieldItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                case ItemType.Reverse: return new ReverseItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                case ItemType.Heart: return new HeartItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                case ItemType.AntiBonus: return new AntiBonusItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                case ItemType.ScoreMultiplier: return new MultiplierItem(width, height, CurrentSpeed, x, -height, angle, rotationSpeed);
                default: throw new InvalidOperationException("Неизвестный бонус");
            }
        }

        internal void ActivateMagnet() => MagnetTimer.Start();
        internal void ActivateShield() => ShieldTimer.Start();
        internal void ActivateReverse() => ReverseTimer.Start();
        internal void ActivateAntiBonus() => AntiBonusTimer.Start();
        internal void ActivateMultiplier() => MultiplierTimer.Start();
        internal void AddLife() { if (Lives < MaxLives) Lives++; }
        internal void RemoveLife() => LoseLife();
        internal void CollectPoints(int points) => AddScore(points);

        private void AddScore(int basePoints)
        {
            var points = MultiplierTimer.IsActive ? basePoints * MultiplierFactor : basePoints;
            Score += points;
            Level = Score / PointsPerLevel + 1;
            popups.Add(new ScorePopup
            {
                X = Doll.X + Doll.Width / 2,
                Y = Doll.Y - 10,
                Points = points,
                TicksLeft = ScorePopup.Duration
            });
        }

        private void LoseLife()
        {
            if (!ShieldTimer.IsActive)
                Lives--;
        }

        private void UpdatePopups()
        {
            for (var i = popups.Count - 1; i >= 0; i--)
            {
                var popup = popups[i];
                popup.Y -= 1f;
                popup.TicksLeft--;
                if (popup.TicksLeft <= 0)
                    popups.RemoveAt(i);
            }
        }

        private void PullToDoll(FallingItem item)
        {
            var difference = Doll.X + Doll.Width / 2 - (item.X + item.Width / 2);
            var step = Math.Min(Math.Abs(difference), MagnetPull);
            item.X += Math.Sign(difference) * step;
        }

        private void FinishGame()
        {
            IsRunning = false;
            IsGameOver = true;
            popups.Clear();
            if (Score <= Record)
            {
                return;
            }

            Record = Score;
            IsNewRecord = true;
            recordStorage.Save(Record);
        }

        private List<ItemType> GetAvailableBonuses()
        {
            var bonuses = new List<ItemType>();
            AddIfAvailable(bonuses, ItemType.Magnet, MagnetTimer);
            AddIfAvailable(bonuses, ItemType.Shield, ShieldTimer);
            AddIfAvailable(bonuses, ItemType.Reverse, ReverseTimer);
            AddIfAvailable(bonuses, ItemType.AntiBonus, AntiBonusTimer);
            return bonuses;
        }

        private void AddIfAvailable(List<ItemType> bonuses, ItemType type, BonusTimer timer)
        {
            if (IsBonusAvailable(type, timer))
                bonuses.Add(type);
        }

        private bool IsBonusAvailable(ItemType type, BonusTimer timer)
        {
            return !timer.IsActive && !IsOnField(type);
        }

        private bool IsOnField(ItemType type)
        {
            return items.Exists(item => item.Type == type);
        }
    }
}
