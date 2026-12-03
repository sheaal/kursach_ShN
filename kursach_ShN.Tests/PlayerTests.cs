
using kursach_ShN.Models;
using System;
using System.Numerics;
using Xunit;

namespace kursach_ShN.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void Constructor_ShouldSetInitialValues()
        {
            Player player = new Player();

            Assert.Equal(100, player.MaxHP);
            Assert.Equal(100, player.CurrentHP);
            Assert.Equal(0, player.Score);
            Assert.True(player.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldReduceHealth()
        {
            Player player = new Player();

            player.TakeDamage(30);

            Assert.Equal(70, player.CurrentHP);
            Assert.True(player.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldNotReduceHealthBelowZero()
        {
            Player player = new Player();

            player.TakeDamage(150);

            Assert.Equal(0, player.CurrentHP);
            Assert.False(player.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldInvokePlayerDiedWhenHealthReachesZero()
        {
            Player player = new Player();
            int deathEventCount = 0;

            player.PlayerDied += (_, _) => deathEventCount++;

            player.TakeDamage(100);

            Assert.False(player.IsAlive);
            Assert.Equal(1, deathEventCount);
        }

        [Fact]
        public void TakeDamage_ShouldNotChangeHealthAfterDeath()
        {
            Player player = new Player();
            int healthEventCount = 0;

            player.HealthChanged += (_, _) => healthEventCount++;

            player.TakeDamage(100);
            player.TakeDamage(20);

            Assert.Equal(0, player.CurrentHP);
            Assert.Equal(1, healthEventCount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void TakeDamage_ShouldThrowExceptionForInvalidDamage(int damage)
        {
            Player player = new Player();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => player.TakeDamage(damage)
            );
        }

        [Fact]
        public void AddScore_ShouldIncreaseScore()
        {
            Player player = new Player();

            player.AddScore(30);

            Assert.Equal(30, player.Score);
        }

        [Fact]
        public void AddScore_ShouldInvokeScoreChanged()
        {
            Player player = new Player();
            int scoreEventCount = 0;

            player.ScoreChanged += (_, _) => scoreEventCount++;

            player.AddScore(20);

            Assert.Equal(1, scoreEventCount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void AddScore_ShouldThrowExceptionForInvalidPoints(int points)
        {
            Player player = new Player();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => player.AddScore(points)
            );
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldReturnFalseWhenScoreIsInsufficient()
        {
            Player player = new Player();

            player.AddScore(40);

            bool result = player.TryUpgradeMaxHP();

            Assert.False(result);
            Assert.Equal(100, player.MaxHP);
            Assert.Equal(40, player.Score);
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldIncreaseMaxHealthAndSpendScore()
        {
            Player player = new Player();

            player.AddScore(50);

            bool result = player.TryUpgradeMaxHP();

            Assert.True(result);
            Assert.Equal(120, player.MaxHP);
            Assert.Equal(0, player.Score);
        }
        [Fact]
        public void TryUpgradeMaxHP_ShouldNotChangeCurrentHealth()
        {
            Player player = new Player();

            player.TakeDamage(30);
            player.AddScore(50);

            player.TryUpgradeMaxHP();

            Assert.Equal(70, player.CurrentHP);
            Assert.Equal(120, player.MaxHP);
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldAllowMultipleUpgrades()
        {
            Player player = new Player();

            player.AddScore(100);

            player.TryUpgradeMaxHP();
            player.TryUpgradeMaxHP();

            Assert.Equal(140, player.MaxHP);
            Assert.Equal(0, player.Score);
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldInvokeChangeEvents()
        {
            Player player = new Player();

            player.AddScore(50);

            int scoreEventCount = 0;
            int maxHealthEventCount = 0;

            player.ScoreChanged += (_, _) => scoreEventCount++;
            player.MaxHealthChanged += (_, _) => maxHealthEventCount++;

            player.TryUpgradeMaxHP();

            Assert.Equal(1, scoreEventCount);
            Assert.Equal(1, maxHealthEventCount);
        }

        [Fact]
        public void Reset_ShouldRestoreInitialValues()
        {
            Player player = new Player();

            player.TakeDamage(40);
            player.AddScore(100);
            player.TryUpgradeMaxHP();

            player.Reset();

            Assert.Equal(100, player.MaxHP);
            Assert.Equal(100, player.CurrentHP);
            Assert.Equal(0, player.Score);
            Assert.True(player.IsAlive);
        }

        [Fact]
        public void Reset_ShouldInvokeAllChangeEvents()
        {
            Player player = new Player();

            int healthEventCount = 0;
            int maxHealthEventCount = 0;
            int scoreEventCount = 0;

            player.HealthChanged += (_, _) => healthEventCount++;
            player.MaxHealthChanged += (_, _) => maxHealthEventCount++;
            player.ScoreChanged += (_, _) => scoreEventCount++;

            player.Reset();

            Assert.Equal(1, healthEventCount);
            Assert.Equal(1, maxHealthEventCount);
            Assert.Equal(1, scoreEventCount);
        }
    }
}
