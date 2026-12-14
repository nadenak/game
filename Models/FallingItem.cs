namespace Game.Models
{
    public abstract class FallingItem
    {
        public int X { get; internal set; }
        public int Y { get; internal set; }
        public int Width { get; }
        public int Height { get; }
        public int Speed { get; internal set; }
        public ItemType Type { get; }
        public int Variant { get; }
        public int Points { get; }
        public float Angle { get; internal set; }
        public float RotationSpeed { get; }
        public HitBox Bounds => new HitBox(X, Y, Width, Height);
        public bool IsGood => Type == ItemType.Clothes || Type == ItemType.Accessory || Type == ItemType.Cosmetics;

        protected FallingItem(ItemType type, int variant, int width, int height, int speed, int points,
            int x, int y, float angle, float rotationSpeed)
        {
            Type = type; Variant = variant; Width = width; Height = height; Speed = speed;
            Points = points; X = x; Y = y; Angle = angle; RotationSpeed = rotationSpeed;
        }

        public void Fall() { Y += Speed; Angle += RotationSpeed; }
        public abstract void Catch(GameModel game);
        public virtual void Miss(GameModel game) { }
    }

    public sealed class GoodItem : FallingItem
    {
        public GoodItem(ItemType type, int variant, int width, int height, int speed, int points,
            int x, int y, float angle, float rotationSpeed)
            : base(type, variant, width, height, speed, points, x, y, angle, rotationSpeed) { }
        public override void Catch(GameModel game) { game.CollectPoints(Points); }
        public override void Miss(GameModel game) { game.RemoveLife(); }
    }

    public sealed class HarmfulItem : FallingItem
    {
        public HarmfulItem(int variant, int width, int height, int speed, int x, int y, float angle, float rotationSpeed)
            : base(ItemType.Bad, variant, width, height, speed, 0, x, y, angle, rotationSpeed) { }
        public override void Catch(GameModel game) { game.RemoveLife(); }
    }

    public abstract class BonusItem : FallingItem
    {
        protected BonusItem(ItemType type, int width, int height, int speed, int x, int y, float angle, float rotationSpeed)
            : base(type, 0, width, height, speed, 0, x, y, angle, rotationSpeed) { }
    }

    public sealed class MagnetItem : BonusItem
    {
        public MagnetItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.Magnet, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.ActivateMagnet();
    }
    public sealed class ShieldItem : BonusItem
    {
        public ShieldItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.Shield, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.ActivateShield();
    }
    public sealed class ReverseItem : BonusItem
    {
        public ReverseItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.Reverse, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.ActivateReverse();
    }
    public sealed class HeartItem : BonusItem
    {
        public HeartItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.Heart, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.AddLife();
    }
    public sealed class AntiBonusItem : BonusItem
    {
        public AntiBonusItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.AntiBonus, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.ActivateAntiBonus();
    }
    public sealed class MultiplierItem : BonusItem
    {
        public MultiplierItem(int w, int h, int speed, int x, int y, float a, float r) : base(ItemType.ScoreMultiplier, w, h, speed, x, y, a, r) { }
        public override void Catch(GameModel game) => game.ActivateMultiplier();
    }
}
