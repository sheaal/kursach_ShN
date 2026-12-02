
using System;
using System.Diagnostics;
using System.Windows.Threading;
using kursach_ShN.Controllers;

namespace kursach_ShN.Services
{
    public class GameLoop
    {
        private const double TIMER_INTERVAL = 16;

        private readonly GameController _gameController;
        private readonly Func<double> _getSpawnPositionX;
        private readonly DispatcherTimer _timer;
        private readonly Stopwatch _stopwatch;

        private double _previousTime;

        public event Action? Updated;

        public bool IsRunning => _timer.IsEnabled;

        public GameLoop(
            GameController gameController,
            Func<double> getSpawnPositionX)
        {
            _gameController = gameController
                ?? throw new ArgumentNullException(nameof(gameController));

            _getSpawnPositionX = getSpawnPositionX
                ?? throw new ArgumentNullException(nameof(getSpawnPositionX));

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(TIMER_INTERVAL)
            };

            _stopwatch = new Stopwatch();

            _timer.Tick += OnTimerTick;
        }

        public void Start()
        {
            if (_timer.IsEnabled)
                return;

            _previousTime = 0;
            _stopwatch.Restart();

            _gameController.StartGame();

            if (_gameController.IsRunning)
            {
                _timer.Start();
            }
            else
            {
                _stopwatch.Stop();
            }
        }

        public void Stop()
        {
            _timer.Stop();
            _stopwatch.Stop();

            _gameController.StopGame();
        }
        public void ResetGame()
        {
            _timer.Stop();
            _stopwatch.Stop();

            _previousTime = 0;

            _gameController.ResetGame();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            double currentTime = _stopwatch.Elapsed.TotalSeconds;
            double deltaTime = currentTime - _previousTime;

            _previousTime = currentTime;

            double spawnPositionX = _getSpawnPositionX();

            _gameController.Update(deltaTime, spawnPositionX);

            Updated?.Invoke();

            if (_gameController.IsGameOver)
                Stop();
        }
    }
}
