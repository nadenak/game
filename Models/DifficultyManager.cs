using System;

namespace Game.Models
{
    internal sealed class DifficultyManager
    {
        private const int BaseSpeed = 4;
        private const int MaxSpeed = 20;
        private const int BaseSpawnInterval = 40;
        private const int MinSpawnInterval = 10;

        public int GetFallSpeed(int level, int lives)
        {
            var speed = Math.Min(BaseSpeed + level - 1, MaxSpeed);
            return lives == 1 ? Math.Max(BaseSpeed, speed - 2) : speed;
        }

        public int GetSpawnInterval(int speed, int lives)
        {
            var interval = Math.Max(MinSpawnInterval, BaseSpawnInterval * BaseSpeed / speed);
            return lives == 1 ? Math.Min(BaseSpawnInterval + 12, interval + 12) : interval;
        }
    }
}
