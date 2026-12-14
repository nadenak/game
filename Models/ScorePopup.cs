namespace Game.Models
{
    public class ScorePopup
    {
        public const int Duration = 40;

        public int X { get; internal set; }

        public float Y { get; internal set; }

        public int Points { get; internal set; }

        public int TicksLeft { get; internal set; }

        public float Opacity => (float)TicksLeft / Duration;
    }
}
