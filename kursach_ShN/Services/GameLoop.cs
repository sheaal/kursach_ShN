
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
        private readonly DispatcherTimer _timer;
        private readonly Stopwatch _stopwatch;

        private double _previousTime;

        public event Action? Updated;

        public bool IsRunning => _timer.IsEnabled;

        public GameLoop(GameController gameController)
        {
            _gameController = gameController
                ?? throw new ArgumentNullException(nameof(gameController));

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

        private void OnTimerTick(object? sender, EventArgs e)
        {
            double currentTime = _stopwatch.Elapsed.TotalSeconds;

            double deltaTime = currentTime - _previousTime;

            _previousTime = currentTime;

            //заглушка
            _gameController.Update(deltaTime, 0);

            Updated?.Invoke();

            if (_gameController.IsGameOver)
            {
                Stop();
            }
        }
    }
}
