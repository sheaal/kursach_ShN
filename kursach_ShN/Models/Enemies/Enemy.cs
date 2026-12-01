
using System;
using System.Linq;

namespace kursach_ShN.Models.Enemies
{
    public abstract class Enemy
    {
        public Guid Id { get; }

        public string Word { get; }

        public double PositionX { get; private set; }

        public double Speed { get; }

        public bool IsAlive { get; private set; }

        public abstract int ScoreReward { get; }

        protected Enemy(string word, double startX, double speed)
        {
            if (string.IsNullOrWhiteSpace(word))
                throw new ArgumentException("Слово не может быть пустым.");

            Word = word.ToUpperInvariant();

            if (Word.Any(character => character < 'A' || character > 'Z'))
                throw new ArgumentException("Слово должно содержать только английские буквы.");

            if (startX < 0)
                throw new ArgumentOutOfRangeException(nameof(startX));

            if (speed <= 0)
                throw new ArgumentOutOfRangeException(nameof(speed));

            Id = Guid.NewGuid();
            PositionX = startX;
            Speed = speed;
            IsAlive = true;
        }

        public void Move(double deltaTime)
        {
            if (deltaTime < 0)
                throw new ArgumentOutOfRangeException(nameof(deltaTime));

            if (!IsAlive)
                return;

            PositionX = Math.Max(0, PositionX - Speed * deltaTime);
        }

        public bool HasReachedBase()
        {
            return PositionX <= 0;
        }

        public void Kill()
        {
            IsAlive = false;
        }
    }
}
