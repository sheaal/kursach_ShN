
using System;
using kursach_ShN.Models.Enemies;

namespace kursach_ShN.Services
{
    public class EnemySpawner
    {
        private const double INITIAL_NORMAL_SPAWN_INTERVAL = 3.0;

        private const double MIN_NORMAL_SPAWN_INTERVAL = 1.5;

        private const double BOSS_SPAWN_INTERVAL = 20.0;

        private const double DIFFICULTY_INCREASE_TIME = 60.0;

        private const double SPAWN_INTERVAL_REDUCTION = 0.3;

        private readonly WordGenerator _wordGenerator;

        private double _normalSpawnTimer;

        private double _bossSpawnTimer;

        private double _gameTime;

        private int _difficultyLevel;

        public event Action<Enemy>? EnemySpawned;

        public int DifficultyLevel => _difficultyLevel + 1;

        public double NormalSpawnInterval =>
            Math.Max(
                MIN_NORMAL_SPAWN_INTERVAL,
                INITIAL_NORMAL_SPAWN_INTERVAL -
                _difficultyLevel * SPAWN_INTERVAL_REDUCTION
            );

        public EnemySpawner(WordGenerator wordGenerator)
        {
            _wordGenerator = wordGenerator
                ?? throw new ArgumentNullException(nameof(wordGenerator));
        }

        public void Update(double deltaTime, double spawnPositionX)
        {
            if (deltaTime < 0)
                throw new ArgumentOutOfRangeException(nameof(deltaTime));

            if (double.IsNaN(deltaTime) || double.IsInfinity(deltaTime))
                throw new ArgumentOutOfRangeException(nameof(deltaTime));

            if (spawnPositionX < 0 ||
                double.IsNaN(spawnPositionX) ||
                double.IsInfinity(spawnPositionX))
            {
                throw new ArgumentOutOfRangeException(nameof(spawnPositionX));
            }

            if (deltaTime == 0)
                return;

            _gameTime += deltaTime;

            UpdateDifficulty();

            _normalSpawnTimer += deltaTime;

            while (_normalSpawnTimer >= NormalSpawnInterval)
            {
                _normalSpawnTimer -= NormalSpawnInterval;

                SpawnNormalEnemy(spawnPositionX);
            }

            _bossSpawnTimer += deltaTime;

            while (_bossSpawnTimer >= BOSS_SPAWN_INTERVAL)
            {
                _bossSpawnTimer -= BOSS_SPAWN_INTERVAL;

                SpawnBossEnemy(spawnPositionX);
            }
        }

        public NormalEnemy SpawnNormalEnemy(double spawnPositionX)
        {
            string word = _wordGenerator.GenerateNormalWord();

            NormalEnemy enemy = new NormalEnemy(word, spawnPositionX);

            EnemySpawned?.Invoke(enemy);

            return enemy;
        }

        public BossEnemy SpawnBossEnemy(double spawnPositionX)
        {
            string word = _wordGenerator.GenerateBossWord();

            BossEnemy enemy = new BossEnemy(word, spawnPositionX);

            EnemySpawned?.Invoke(enemy);

            return enemy;
        }

        private void UpdateDifficulty()
        {
            int newDifficultyLevel =
                (int)(_gameTime / DIFFICULTY_INCREASE_TIME);

            if (newDifficultyLevel > _difficultyLevel)
            {
                _difficultyLevel = newDifficultyLevel;
            }
        }

        public void Reset()
        {
            _normalSpawnTimer = 0;
            _bossSpawnTimer = 0;
            _gameTime = 0;
            _difficultyLevel = 1;

            _wordGenerator.Reset();
        }
    }
}
