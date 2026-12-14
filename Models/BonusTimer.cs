namespace Game.Models
{
    public class BonusTimer
    {
        private readonly int durationInTicks;
        private int ticksLeft;

        public bool IsActive => ticksLeft > 0;

        public double Left => (double)ticksLeft / durationInTicks;

        public BonusTimer(int durationInTicks)
        {
            this.durationInTicks = durationInTicks;
        }

        internal void Start()
        {
            ticksLeft = durationInTicks;
        }

        internal void Stop()
        {
            ticksLeft = 0;
        }

        internal void Tick()
        {
            if (ticksLeft > 0)
                ticksLeft--;
        }
    }
}
