
using System;
using System.Collections.Generic;
using System.Linq;
using kursach_ShN.Models;
using kursach_ShN.Models.Enemies;
using kursach_ShN.Services;

namespace kursach_ShN.Controllers
{
    public class GameController
    {
        private const int NORMAL_ENEMY_DAMAGE = 10;
        private const int BOSS_ENEMY_DAMAGE = 25;

        private readonly Player _player;
        private readonly EnemySpawner _enemySpawner;

        private readonly List<Enemy> _enemies = new();

        private string _inputBuffer = string.Empty;
        private Enemy? _targetEnemy;

        private bool _isRunning;
        private bool _isGameOver;

        public IReadOnlyCollection<Enemy> Enemies => _enemies.AsReadOnly();

        public Player Player => _player;

        public string InputBuffer => _inputBuffer;
        public Enemy? TargetEnemy => _targetEnemy;

        public bool IsRunning => _isRunning;

        public bool IsGameOver => _isGameOver;

        public event Action<Enemy>? EnemySpawned;
        public event Action<Enemy>? EnemyMoved;
        public event Action<Enemy>? EnemyRemoved;
        public event Action<Enemy?>? TargetChanged;

        public event Action<string>? InputProgressChanged;

        public event Action<int, int>? HealthChanged;
        public event Action<int>? MaxHealthChanged;
        public event Action<int>? ScoreChanged;

        public event EventHandler? GameStarted;
        public event EventHandler? GameOver;
        public event EventHandler? GameReset;

        public GameController(Player player, EnemySpawner enemySpawner)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _enemySpawner = enemySpawner
                ?? throw new ArgumentNullException(nameof(enemySpawner));

            _enemySpawner.EnemySpawned += OnEnemySpawned;

            _player.HealthChanged += OnHealthChanged;
            _player.MaxHealthChanged += OnMaxHealthChanged;
            _player.ScoreChanged += OnScoreChanged;
            _player.PlayerDied += OnPlayerDied;
        }

        public void StartGame()
        {
            if (_isRunning || _isGameOver || !_player.IsAlive)
                return;

            _isRunning = true;
            GameStarted?.Invoke(this, EventArgs.Empty);
        }

        public void StopGame()
        {
            _isRunning = false;

        }
        public void ResetGame()
        {
            _isRunning = false;
            _isGameOver = false;

            _inputBuffer = string.Empty;
            InputProgressChanged?.Invoke(_inputBuffer);

            foreach (Enemy enemy in _enemies.ToList())
            {
                enemy.Kill();
                EnemyRemoved?.Invoke(enemy);
            }

            _enemies.Clear();

            SelectTarget();

            _enemySpawner.Reset();

            _player.Reset();

            GameReset?.Invoke(this, EventArgs.Empty);
        }

        public void Update(double deltaTime, double spawnPositionX)
        {
            if (deltaTime < 0 ||
                double.IsNaN(deltaTime) ||
                double.IsInfinity(deltaTime))
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            if (spawnPositionX < 0 ||
                double.IsNaN(spawnPositionX) ||
                double.IsInfinity(spawnPositionX))
            {
                throw new ArgumentOutOfRangeException(nameof(spawnPositionX));
            }

            if (!_isRunning || _isGameOver || deltaTime == 0)
                return;

            _enemySpawner.Update(deltaTime, spawnPositionX);

            List<Enemy> enemiesToRemove = new();

            foreach (Enemy enemy in _enemies)
            {
                if (!enemy.IsAlive)
                {
                    enemiesToRemove.Add(enemy);
                    continue;
                }

                enemy.Move(deltaTime);

                EnemyMoved?.Invoke(enemy);

                if (enemy.HasReachedBase())
                {
                    enemiesToRemove.Add(enemy);
                }
            }

            foreach (Enemy enemy in enemiesToRemove)
            {
                if (enemy.IsAlive)
                {
                    int damage = enemy is BossEnemy
                        ? BOSS_ENEMY_DAMAGE
                        : NORMAL_ENEMY_DAMAGE;

                    enemy.Kill();
                    _player.TakeDamage(damage);
                }

                RemoveEnemy(enemy);

                if (_isGameOver)
                    return;
            }
        }

        public void ProcessInput(char character)
        {
            if (!_isRunning || _isGameOver)
                return;

            if (_targetEnemy == null || !_targetEnemy.IsAlive)
            {
                SelectTarget();

                if (_targetEnemy == null)
                    return;
            }

            character = char.ToUpperInvariant(character);

            if (character < 'A' || character > 'Z')
                return;

            _inputBuffer += character;

            if (!_targetEnemy.Word.StartsWith(
                _inputBuffer,
                StringComparison.Ordinal))
            {
                _inputBuffer = string.Empty;

                InputProgressChanged?.Invoke(_inputBuffer);

                return;
            }

            if (_targetEnemy.Word == _inputBuffer)
            {
                Enemy completedEnemy = _targetEnemy;

                completedEnemy.Kill();

                _player.AddScore(completedEnemy.ScoreReward);

                _inputBuffer = string.Empty;

                RemoveEnemy(completedEnemy);
            }

            InputProgressChanged?.Invoke(_inputBuffer);
        }

        public bool TryUpgradeMaxHP()
        {
            if (!_isRunning || _isGameOver)
                return false;

            return _player.TryUpgradeMaxHP();
        }

        private void OnEnemySpawned(Enemy enemy)
        {
            _enemies.Add(enemy);

            EnemySpawned?.Invoke(enemy);

            if (_targetEnemy == null || !_targetEnemy.IsAlive)
            {
                SelectTarget();
            }
        }

        private void RemoveEnemy(Enemy enemy)
        {
            if (!_enemies.Remove(enemy))
                return;

            bool wasTarget = _targetEnemy == enemy;

            if (wasTarget)
            {
                if (!string.IsNullOrEmpty(_inputBuffer))
                {
                    _inputBuffer = string.Empty;
                    InputProgressChanged?.Invoke(_inputBuffer);
                }

                EnemyRemoved?.Invoke(enemy);

                SelectTarget();

                return;
            }

            EnemyRemoved?.Invoke(enemy);
        }

        private void OnHealthChanged(object? sender, EventArgs e)
        {
            HealthChanged?.Invoke(_player.CurrentHP, _player.MaxHP);
        }

        private void OnMaxHealthChanged(object? sender, EventArgs e)
        {
            MaxHealthChanged?.Invoke(_player.MaxHP);
        }

        private void OnScoreChanged(object? sender, EventArgs e)
        {
            ScoreChanged?.Invoke(_player.Score);
        }

        private void OnPlayerDied(object? sender, EventArgs e)
        {
            _isRunning = false;
            _isGameOver = true;

            _inputBuffer = string.Empty;
            InputProgressChanged?.Invoke(_inputBuffer);

            GameOver?.Invoke(this, EventArgs.Empty);
        }
        private void SelectTarget()
        {
            Enemy? newTarget = _enemies
                .Where(enemy => enemy.IsAlive)
                .OrderBy(enemy => enemy.PositionX)
                .FirstOrDefault();

            if (_targetEnemy == newTarget)
                return;

            _targetEnemy = newTarget;

            TargetChanged?.Invoke(_targetEnemy);
        }

    }

}
