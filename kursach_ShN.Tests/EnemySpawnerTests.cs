
using System;
using System.Collections.Generic;
using kursach_ShN.Models.Enemies;
using kursach_ShN.Services;
using Xunit;

namespace kursach_ShN.Tests
{
    public class EnemySpawnerTests
    {
        [Fact]
        public void Constructor_ShouldSetInitialValues()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Equal(1, spawner.DifficultyLevel);
            Assert.Equal(3.0, spawner.NormalSpawnInterval);
        }

        [Fact]
        public void Constructor_ShouldThrowExceptionForNullGenerator()
        {
            Assert.Throws<ArgumentNullException>(
                () => new EnemySpawner(null!)
            );
        }

        [Fact]
        public void SpawnNormalEnemy_ShouldCreateNormalEnemy()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.NotNull(enemy);
            Assert.True(enemy.IsAlive);
            Assert.Equal(500, enemy.PositionX);
            Assert.Equal(60, enemy.Speed);
            Assert.Equal(10, enemy.ScoreReward);
        }

        [Fact]
        public void SpawnBossEnemy_ShouldCreateBossEnemy()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            BossEnemy enemy = spawner.SpawnBossEnemy(700);

            Assert.NotNull(enemy);
            Assert.True(enemy.IsAlive);
            Assert.Equal(700, enemy.PositionX);
            Assert.Equal(120, enemy.Speed);
            Assert.Equal(30, enemy.ScoreReward);
        }

        [Fact]
        public void SpawnNormalEnemy_ShouldInvokeEnemySpawned()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Enemy? spawnedEnemy = null;

            spawner.EnemySpawned += enemy => spawnedEnemy = enemy;

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.Same(enemy, spawnedEnemy);
        }

        [Fact]
        public void SpawnBossEnemy_ShouldInvokeEnemySpawned()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Enemy? spawnedEnemy = null;

            spawner.EnemySpawned += enemy => spawnedEnemy = enemy;

            BossEnemy enemy = spawner.SpawnBossEnemy(500);

            Assert.Same(enemy, spawnedEnemy);
        }

        [Fact]
        public void Update_ShouldSpawnNormalEnemyAfterInterval()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            int spawnCount = 0;

            spawner.EnemySpawned += _ => spawnCount++;

            spawner.Update(2.9, 500);

            Assert.Equal(0, spawnCount);

            spawner.Update(0.1, 500);

            Assert.Equal(1, spawnCount);
        }

        [Fact]
        public void Update_ShouldNotSpawnEnemiesWhenDeltaTimeIsZero()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            int spawnCount = 0;

            spawner.EnemySpawned += _ => spawnCount++;

            spawner.Update(0, 500);

            Assert.Equal(0, spawnCount);
        }

        [Fact]
        public void Update_ShouldSpawnBossAfterInterval()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            int bossCount = 0;

            spawner.EnemySpawned += enemy =>
            {
                if (enemy is BossEnemy)
                    bossCount++;
            };

            spawner.Update(19.9, 500);

            Assert.Equal(0, bossCount);

            spawner.Update(0.1, 500);

            Assert.Equal(1, bossCount);
        }

        [Fact]
        public void Update_ShouldIncreaseDifficultyAfterSixtySeconds()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            spawner.Update(59.9, 500);

            Assert.Equal(1, spawner.DifficultyLevel);

            spawner.Update(0.1, 500);

            Assert.Equal(2, spawner.DifficultyLevel);
        }

        [Fact]
        public void Update_ShouldReduceNormalSpawnIntervalWhenDifficultyIncreases()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Equal(3.0, spawner.NormalSpawnInterval);

            spawner.Update(60, 500);

            Assert.Equal(2.7, spawner.NormalSpawnInterval);
        }

        [Fact]
        public void Update_ShouldNotReduceSpawnIntervalBelowMinimum()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            spawner.Update(600, 500);

            Assert.Equal(1.5, spawner.NormalSpawnInterval);
        }

        [Fact]
        public void Update_ShouldSpawnMultipleEnemiesWhenEnoughTimePassed()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            int spawnCount = 0;

            spawner.EnemySpawned += _ => spawnCount++;

            spawner.Update(9, 500);

            Assert.Equal(3, spawnCount);
        }

        [Fact]
        public void Update_ShouldThrowExceptionForNegativeDeltaTime()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => spawner.Update(-1, 500)
            );
        }

        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void Update_ShouldThrowExceptionForInvalidDeltaTime(double deltaTime)
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => spawner.Update(deltaTime, 500)
            );
        }

        [Fact]
        public void Update_ShouldThrowExceptionForNegativeSpawnPosition()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => spawner.Update(1, -100)
            );
        }

        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void Update_ShouldThrowExceptionForInvalidSpawnPosition(double position)
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => spawner.Update(1, position)
            );
        }

        [Fact]
        public void Reset_ShouldResetSpawnTimers()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            int spawnCount = 0;

            spawner.EnemySpawned += _ => spawnCount++;

            spawner.Update(2, 500);

            spawner.Reset();

            spawner.Update(2, 500);

            Assert.Equal(0, spawnCount);

            spawner.Update(1, 500);

            Assert.Equal(1, spawnCount);
        }

        [Fact]
        public void Reset_ShouldRestoreInitialDifficulty()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            spawner.Update(60, 500);

            Assert.Equal(2, spawner.DifficultyLevel);

            spawner.Reset();

            Assert.Equal(1, spawner.DifficultyLevel);
            Assert.Equal(3.0, spawner.NormalSpawnInterval);
        }
    }
}
