
using System;
using kursach_ShN.Models.Enemies;
using Xunit;

namespace kursach_ShN.Tests
{
    public class EnemyTests
    {
        [Fact]
        public void NormalEnemy_ShouldHaveCorrectInitialValues()
        {
            NormalEnemy enemy = new NormalEnemy("dragon", 500);

            Assert.NotEqual(Guid.Empty, enemy.Id);
            Assert.Equal("DRAGON", enemy.Word);
            Assert.Equal(500, enemy.PositionX);
            Assert.Equal(60, enemy.Speed);
            Assert.Equal(10, enemy.ScoreReward);
            Assert.True(enemy.IsAlive);
        }

        [Fact]
        public void BossEnemy_ShouldHaveCorrectInitialValues()
        {
            BossEnemy enemy = new BossEnemy("monster", 700);

            Assert.NotEqual(Guid.Empty, enemy.Id);
            Assert.Equal("MONSTER", enemy.Word);
            Assert.Equal(700, enemy.PositionX);
            Assert.Equal(120, enemy.Speed);
            Assert.Equal(30, enemy.ScoreReward);
            Assert.True(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_ShouldConvertWordToUpperCase()
        {
            NormalEnemy enemy = new NormalEnemy("castle", 100);

            Assert.Equal("CASTLE", enemy.Word);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Enemy_ShouldThrowExceptionForEmptyWord(string word)
        {
            Assert.Throws<ArgumentException>(
                () => new NormalEnemy(word, 100)
            );
        }

        [Theory]
        [InlineData("HELLO123")]
        [InlineData("HELLO!")]
        [InlineData("ПРИВЕТ")]
        [InlineData("HELLO WORLD")]
        public void Enemy_ShouldThrowExceptionForInvalidWord(string word)
        {
            Assert.Throws<ArgumentException>(
                () => new NormalEnemy(word, 100)
            );
        }

        [Fact]
        public void Enemy_ShouldThrowExceptionForNegativePosition()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new NormalEnemy("DRAGON", -10)
            );
        }

        [Fact]
        public void NormalEnemy_Move_ShouldReducePosition()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 200);

            enemy.Move(1);

            Assert.Equal(140, enemy.PositionX);
        }

        [Fact]
        public void BossEnemy_Move_ShouldReducePosition()
        {
            BossEnemy enemy = new BossEnemy("MONSTER", 300);

            enemy.Move(1);

            Assert.Equal(180, enemy.PositionX);
        }

        [Fact]
        public void Enemy_Move_ShouldNotGoBelowZero()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 30);

            enemy.Move(2);

            Assert.Equal(0, enemy.PositionX);
        }

        [Fact]
        public void Enemy_Move_ShouldThrowExceptionForNegativeDeltaTime()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 100);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => enemy.Move(-1)
            );
        }

        [Fact]
        public void Enemy_Move_ShouldNotChangePositionAfterDeath()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 100);

            enemy.Kill();
            enemy.Move(1);

            Assert.Equal(100, enemy.PositionX);
            Assert.False(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_HasReachedBase_ShouldReturnTrueAtZeroPosition()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 60);

            enemy.Move(1);

            Assert.True(enemy.HasReachedBase());
            Assert.Equal(0, enemy.PositionX);
        }

        [Fact]
        public void Enemy_HasReachedBase_ShouldReturnFalseBeforeZeroPosition()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 200);

            enemy.Move(1);

            Assert.False(enemy.HasReachedBase());
        }

        [Fact]
        public void Enemy_Kill_ShouldSetIsAliveToFalse()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 100);

            enemy.Kill();

            Assert.False(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_Kill_ShouldKeepEnemyDead()
        {
            NormalEnemy enemy = new NormalEnemy("DRAGON", 100);

            enemy.Kill();
            enemy.Kill();

            Assert.False(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_ShouldHaveUniqueIds()
        {
            NormalEnemy firstEnemy = new NormalEnemy("DRAGON", 100);
            NormalEnemy secondEnemy = new NormalEnemy("CASTLE", 200);

            Assert.NotEqual(firstEnemy.Id, secondEnemy.Id);
        }
    }
}
