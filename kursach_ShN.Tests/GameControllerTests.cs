
using System;
using kursach_ShN.Controllers;
using kursach_ShN.Models;
using kursach_ShN.Models.Enemies;
using kursach_ShN.Services;
using Xunit;

namespace kursach_ShN.Tests
{
    public class GameControllerTests
    {
        private GameController CreateController()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            return new GameController(player, spawner);
        }

        [Fact]
        public void Constructor_ShouldSetInitialValues()
        {
            GameController controller = CreateController();

            Assert.NotNull(controller.Player);
            Assert.Empty(controller.Enemies);
            Assert.Equal(string.Empty, controller.InputBuffer);
            Assert.Null(controller.TargetEnemy);
            Assert.False(controller.IsRunning);
            Assert.False(controller.IsGameOver);
        }

        [Fact]
        public void Constructor_ShouldThrowExceptionForNullPlayer()
        {
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);

            Assert.Throws<ArgumentNullException>(
                () => new GameController(null!, spawner)
            );
        }

        [Fact]
        public void Constructor_ShouldThrowExceptionForNullSpawner()
        {
            Player player = new Player();

            Assert.Throws<ArgumentNullException>(
                () => new GameController(player, null!)
            );
        }

        [Fact]
        public void StartGame_ShouldSetIsRunningToTrue()
        {
            GameController controller = CreateController();

            controller.StartGame();

            Assert.True(controller.IsRunning);
            Assert.False(controller.IsGameOver);
        }

        [Fact]
        public void StartGame_ShouldInvokeGameStarted()
        {
            GameController controller = CreateController();

            int eventCount = 0;

            controller.GameStarted += (_, _) => eventCount++;

            controller.StartGame();

            Assert.Equal(1, eventCount);
        }

        [Fact]
        public void StartGame_ShouldNotStartAgainWhenAlreadyRunning()
        {
            GameController controller = CreateController();

            int eventCount = 0;

            controller.GameStarted += (_, _) => eventCount++;

            controller.StartGame();
            controller.StartGame();

            Assert.Equal(1, eventCount);
        }

        [Fact]
        public void StopGame_ShouldSetIsRunningToFalse()
        {
            GameController controller = CreateController();

            controller.StartGame();
            controller.StopGame();

            Assert.False(controller.IsRunning);
        }

        [Fact]
        public void ProcessInput_ShouldIgnoreInputWhenGameIsNotRunning()
        {
            GameController controller = CreateController();

            controller.ProcessInput('A');

            Assert.Equal(string.Empty, controller.InputBuffer);
        }

        [Fact]
        public void EnemySpawned_ShouldAddEnemyToCollection()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.Contains(enemy, controller.Enemies);
        }

        [Fact]
        public void EnemySpawned_ShouldInvokeControllerEvent()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            Enemy? spawnedEnemy = null;

            controller.EnemySpawned += enemy => spawnedEnemy = enemy;

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.Same(enemy, spawnedEnemy);
        }

        [Fact]
        public void EnemySpawned_ShouldSelectFirstEnemyAsTarget()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.Same(enemy, controller.TargetEnemy);
        }

        [Fact]
        public void EnemySpawned_ShouldKeepCurrentTargetAlive()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy firstEnemy = spawner.SpawnNormalEnemy(500);
            NormalEnemy secondEnemy = spawner.SpawnNormalEnemy(100);

            Assert.Same(firstEnemy, controller.TargetEnemy);
            Assert.Contains(secondEnemy, controller.Enemies);
        }

        [Fact]
        public void ProcessInput_ShouldConvertCharacterToUpperCase()
        {
            GameController controller = CreateController();

            NormalEnemy enemy = new NormalEnemy("DRAGON", 500);

            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            Player player = new Player();

            controller = new GameController(player, spawner);

            spawner.EnemySpawned += _ => { };
            enemy = spawner.SpawnNormalEnemy(500);

            controller.StartGame();
            controller.ProcessInput(char.ToLowerInvariant(enemy.Word[0]));

            Assert.Equal(enemy.Word[..1], controller.InputBuffer);
        }

        [Fact]
        public void ProcessInput_ShouldClearBufferWhenWordIsIncorrect()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.StartGame();

            char wrongCharacter = enemy.Word[0] == 'A' ? 'B' : 'A';

            controller.ProcessInput(wrongCharacter);

            Assert.Equal(string.Empty, controller.InputBuffer);
        }

        [Theory]
        [InlineData('1')]
        [InlineData('!')]
        [InlineData(' ')]
        [InlineData('Я')]
        public void ProcessInput_ShouldIgnoreInvalidCharacters(char character)
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            spawner.SpawnNormalEnemy(500);

            controller.StartGame();
            controller.ProcessInput(character);

            Assert.Equal(string.Empty, controller.InputBuffer);
        }

        [Fact]
        public void ProcessInput_ShouldKillEnemyAndAddScoreWhenWordIsCompleted()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.StartGame();

            foreach (char character in enemy.Word)
            {
                controller.ProcessInput(character);
            }

            Assert.False(enemy.IsAlive);
            Assert.DoesNotContain(enemy, controller.Enemies);
            Assert.Equal(10, player.Score);
            Assert.Equal(string.Empty, controller.InputBuffer);
        }

        [Fact]
        public void ProcessInput_ShouldAddBossRewardWhenBossIsKilled()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            BossEnemy boss = spawner.SpawnBossEnemy(500);

            controller.StartGame();

            foreach (char character in boss.Word)
            {
                controller.ProcessInput(character);
            }

            Assert.False(boss.IsAlive);
            Assert.Equal(30, player.Score);
        }

        [Fact]
        public void ProcessInput_ShouldInvokeEnemyRemovedWhenEnemyIsKilled()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Enemy? removedEnemy = null;

            controller.EnemyRemoved += value => removedEnemy = value;

            controller.StartGame();

            foreach (char character in enemy.Word)
            {
                controller.ProcessInput(character);
            }

            Assert.Same(enemy, removedEnemy);
        }

        [Fact]
        public void Update_ShouldMoveEnemiesWhenGameIsRunning()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.StartGame();
            controller.Update(1, 1000);

            Assert.Equal(440, enemy.PositionX);
        }

        [Fact]
        public void Update_ShouldNotMoveEnemiesWhenGameIsStopped()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.Update(1, 1000);

            Assert.Equal(500, enemy.PositionX);
        }

        [Fact]
        public void Update_ShouldDamagePlayerWhenNormalEnemyReachesBase()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(60);

            controller.StartGame();
            controller.Update(1, 1000);

            Assert.Equal(90, player.CurrentHP);
            Assert.False(enemy.IsAlive);
            Assert.Empty(controller.Enemies);
        }

        [Fact]
        public void Update_ShouldDamagePlayerWhenBossReachesBase()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            BossEnemy boss = spawner.SpawnBossEnemy(120);

            controller.StartGame();
            controller.Update(1, 1000);

            Assert.Equal(75, player.CurrentHP);
            Assert.False(boss.IsAlive);
            Assert.Empty(controller.Enemies);
        }

        [Fact]
        public void PlayerDied_ShouldSetGameOverAndInvokeEvent()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            int gameOverEventCount = 0;

            controller.GameOver += (_, _) => gameOverEventCount++;

            controller.StartGame();
            player.TakeDamage(100);

            Assert.False(controller.IsRunning);
            Assert.True(controller.IsGameOver);
            Assert.Equal(1, gameOverEventCount);
        }

        [Fact]
        public void StartGame_ShouldNotStartAfterGameOver()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            controller.StartGame();
            player.TakeDamage(100);

            controller.StartGame();

            Assert.False(controller.IsRunning);
            Assert.True(controller.IsGameOver);
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldReturnFalseWhenGameIsNotRunning()
        {
            GameController controller = CreateController();

            controller.Player.AddScore(50);

            bool result = controller.TryUpgradeMaxHP();

            Assert.False(result);
            Assert.Equal(100, controller.Player.MaxHP);
        }

        [Fact]
        public void TryUpgradeMaxHP_ShouldIncreasePlayerMaxHealth()
        {
            GameController controller = CreateController();

            controller.Player.AddScore(50);
            controller.StartGame();

            bool result = controller.TryUpgradeMaxHP();

            Assert.True(result);
            Assert.Equal(120, controller.Player.MaxHP);
            Assert.Equal(0, controller.Player.Score);
        }

        [Fact]
        public void ResetGame_ShouldRestoreInitialGameState()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.StartGame();

            controller.ProcessInput(enemy.Word[0]);

            player.TakeDamage(30);
            player.AddScore(50);

            controller.ResetGame();

            Assert.False(controller.IsRunning);
            Assert.False(controller.IsGameOver);

            Assert.Empty(controller.Enemies);
            Assert.Null(controller.TargetEnemy);

            Assert.Equal(string.Empty, controller.InputBuffer);

            Assert.Equal(100, player.CurrentHP);
            Assert.Equal(100, player.MaxHP);
            Assert.Equal(0, player.Score);

            Assert.False(enemy.IsAlive);
        }

        [Fact]
        public void ResetGame_ShouldInvokeGameReset()
        {
            GameController controller = CreateController();

            int resetEventCount = 0;

            controller.GameReset += (_, _) => resetEventCount++;

            controller.ResetGame();

            Assert.Equal(1, resetEventCount);
        }

        [Fact]
        public void Update_ShouldThrowExceptionForNegativeDeltaTime()
        {
            GameController controller = CreateController();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => controller.Update(-1, 500)
            );
        }

        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void Update_ShouldThrowExceptionForInvalidDeltaTime(double deltaTime)
        {
            GameController controller = CreateController();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => controller.Update(deltaTime, 500)
            );
        }

        [Fact]
        public void Update_ShouldThrowExceptionForNegativeSpawnPosition()
        {
            GameController controller = CreateController();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => controller.Update(1, -100)
            );
        }


        [Fact]
        public void Update_ShouldInvokeEnemyMoved()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            Enemy? movedEnemy = null;

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.EnemyMoved += value => movedEnemy = value;

            controller.StartGame();
            controller.Update(1, 1000);

            Assert.Same(enemy, movedEnemy);
        }

        [Fact]
        public void EnemySpawned_ShouldInvokeTargetChanged()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            Enemy? changedTarget = null;

            controller.TargetChanged += enemy => changedTarget = enemy;

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            Assert.Same(enemy, changedTarget);
        }

        [Fact]
        public void ProcessInput_ShouldChangeTargetAfterEnemyKilled()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            NormalEnemy firstEnemy = spawner.SpawnNormalEnemy(500);
            NormalEnemy secondEnemy = spawner.SpawnNormalEnemy(600);

            controller.StartGame();

            foreach (char character in firstEnemy.Word)
            {
                controller.ProcessInput(character);
            }

            Assert.Same(secondEnemy, controller.TargetEnemy);
        }

        [Fact]
        public void ProcessInput_ShouldInvokeInputProgressChanged()
        {
            Player player = new Player();
            WordGenerator generator = new WordGenerator();
            EnemySpawner spawner = new EnemySpawner(generator);
            GameController controller = new GameController(player, spawner);

            string? changedBuffer = null;

            NormalEnemy enemy = spawner.SpawnNormalEnemy(500);

            controller.InputProgressChanged += value => changedBuffer = value;

            controller.StartGame();
            controller.ProcessInput(enemy.Word[0]);

            Assert.Equal(enemy.Word[..1], changedBuffer);
        }

        [Fact]
        public void PlayerHealthChanged_ShouldInvokeControllerEvent()
        {
            GameController controller = CreateController();

            int currentHP = 0;
            int maxHP = 0;

            controller.HealthChanged += (current, maximum) =>
            {
                currentHP = current;
                maxHP = maximum;
            };

            controller.Player.TakeDamage(20);

            Assert.Equal(80, currentHP);
            Assert.Equal(100, maxHP);
        }

        [Fact]
        public void PlayerMaxHealthChanged_ShouldInvokeControllerEvent()
        {
            GameController controller = CreateController();

            int changedMaxHP = 0;

            controller.MaxHealthChanged += value => changedMaxHP = value;

            controller.Player.AddScore(50);
            controller.StartGame();
            controller.TryUpgradeMaxHP();

            Assert.Equal(120, changedMaxHP);
        }

        [Fact]
        public void PlayerScoreChanged_ShouldInvokeControllerEvent()
        {
            GameController controller = CreateController();

            int changedScore = -1;

            controller.ScoreChanged += value => changedScore = value;

            controller.Player.AddScore(30);

            Assert.Equal(30, changedScore);
        }

        [Fact]
        public void ResetGame_ShouldInvokeInputProgressChanged()
        {
            GameController controller = CreateController();

            string? changedBuffer = null;

            controller.InputProgressChanged += value => changedBuffer = value;

            controller.ResetGame();

            Assert.Equal(string.Empty, changedBuffer);
        }

    }
}
