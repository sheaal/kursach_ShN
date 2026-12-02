
using System;

namespace kursach_ShN.Models
{
    public class Player
    {
        private const int INITIAL_MAX_HP = 100;

        private const int UPGRADE_COST = 50;

        private const int UPGRADE_HP_AMOUNT = 20;

        public int CurrentHP { get; private set; }

        public int MaxHP { get; private set; }

        public int Score { get; private set; }

        public bool IsAlive => CurrentHP > 0;

        public event EventHandler? HealthChanged;

        public event EventHandler? MaxHealthChanged;

        public event EventHandler? ScoreChanged;

        public event EventHandler? PlayerDied;

        public Player()
        {
            MaxHP = INITIAL_MAX_HP;
            CurrentHP = MaxHP;
            Score = 0;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)
                throw new ArgumentOutOfRangeException(nameof(damage));

            if (!IsAlive)
                return;

            CurrentHP = Math.Max(0, CurrentHP - damage);

            HealthChanged?.Invoke(this, EventArgs.Empty);

            if (!IsAlive)
            {
                PlayerDied?.Invoke(this, EventArgs.Empty);
            }
        }

        public void AddScore(int points)
        {
            if (points <= 0)
                throw new ArgumentOutOfRangeException(nameof(points));

            Score += points;

            ScoreChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool TryUpgradeMaxHP()
        {
            if (Score < UPGRADE_COST)
                return false;

            Score -= UPGRADE_COST;

            MaxHP += UPGRADE_HP_AMOUNT;

            ScoreChanged?.Invoke(this, EventArgs.Empty);
            MaxHealthChanged?.Invoke(this, EventArgs.Empty);

            return true;
        }

        public void Reset()
        {
            MaxHP = INITIAL_MAX_HP;
            CurrentHP = MaxHP;
            Score = 0;

            HealthChanged?.Invoke(this, EventArgs.Empty);
            MaxHealthChanged?.Invoke(this, EventArgs.Empty);
            ScoreChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
