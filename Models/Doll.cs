namespace Game.Models
{
    public class Doll
    {
        private readonly int fieldWidth;
        public int X { get; private set; }
        public int Y { get; }
        public int Width { get; } = 89;
        public int Height { get; } = 110;
        public int Speed { get; } = 10;
        public HitBox Bounds => new HitBox(X, Y, Width, Height);

        public Doll(int fieldWidth, int fieldHeight)
        {
            this.fieldWidth = fieldWidth;
            X = (fieldWidth - Width) / 2;
            Y = fieldHeight - Height - 10;
        }
        public void MoveLeft() { X = System.Math.Max(0, X - Speed); }
        public void MoveRight() { X = System.Math.Min(fieldWidth - Width, X + Speed); }
    }
}
