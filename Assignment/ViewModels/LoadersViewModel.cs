
using Assignment.Commands;
using Assignment.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Assignment.ViewModels
{
    public class LoadersViewModel : ViewModelBase
    {
        private readonly CancellationTokenSource[] _cancellationSources;
        private readonly int _updateIntervalMilliseconds;

        private int _totalProgress;

        public ObservableCollection<ThreadWorker> Workers { get; private set; }

        public ICommand CancelWorkerCommand { get; private set; }

        public int TotalProgress
        {
            get => _totalProgress;
            private set
            {
                if (_totalProgress == value)
                    return;

                _totalProgress = value;
                OnPropertyChanged(nameof(TotalProgress));
            }
        }

        // Default constructor used by the application.
        // Starts three workers with random durations.
        public LoadersViewModel()
            : this(1000, null, true)
        {
        }

        // Configurable constructor used by integration tests.
        public LoadersViewModel(
            int updateIntervalMilliseconds,
            int[] durations)
            : this(updateIntervalMilliseconds, durations, true)
        {
        }

        // Constructor used by unit tests and integration tests.
        // startWorkers = false prevents asynchronous execution.
        public LoadersViewModel(
            int updateIntervalMilliseconds,
            int[] durations,
            bool startWorkers)
        {
            if (updateIntervalMilliseconds <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(updateIntervalMilliseconds));

            if (durations != null && durations.Length != 3)
                throw new ArgumentException(
                    "Exactly three durations must be provided.",
                    nameof(durations));

            if (durations != null && durations.Any(duration => duration <= 0))
                throw new ArgumentException(
                    "Worker durations must be greater than zero.",
                    nameof(durations));

            _updateIntervalMilliseconds = updateIntervalMilliseconds;

            Workers = new ObservableCollection<ThreadWorker>();

            _cancellationSources = new CancellationTokenSource[3];

            CancelWorkerCommand = new RelayCommand(CancelWorker);

            InitializeWorkers(durations, startWorkers);
        }

        private void InitializeWorkers(
            int[] durations,
            bool startWorkers)
        {
            Random random = new Random();

            // Create exactly three workers.
            for (int i = 0; i < 3; i++)
            {
                int duration = durations == null
                    ? random.Next(10, 51)
                    : durations[i];

                ThreadWorker worker = new ThreadWorker
                {
                    Duration = duration,
                    Elapsed = 0
                };

                // Update TotalProgress whenever a worker changes.
                worker.PropertyChanged += (sender, args) =>
                {
                    if (args.PropertyName == nameof(ThreadWorker.Progress) ||
                        args.PropertyName == nameof(ThreadWorker.IsCancelled))
                    {
                        UpdateTotalProgress();
                    }
                };

                Workers.Add(worker);

                _cancellationSources[i] = new CancellationTokenSource();
            }

            UpdateTotalProgress();

            // Start workers only when requested.
            if (!startWorkers)
                return;

            for (int i = 0; i < Workers.Count; i++)
            {
                int workerIndex = i;

                _ = RunWorkerAsync(
                    Workers[workerIndex],
                    _cancellationSources[workerIndex].Token,
                    workerIndex);
            }
        }

        private async Task RunWorkerAsync(
            ThreadWorker worker,
            CancellationToken cancellationToken,
            int workerIndex)
        {
            Console.WriteLine(
                $"STARTED: Worker [{workerIndex + 1}], Duration={worker.Duration}");

            while (worker.Elapsed < worker.Duration)
            {
                try
                {
                    await Task.Delay(
                        _updateIntervalMilliseconds,
                        cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine(
                        $"CANCELLED: Worker [{workerIndex + 1}]");

                    return;
                }

                if (cancellationToken.IsCancellationRequested)
                    return;

                worker.Elapsed++;

                Console.WriteLine(
                    $"Worker [{workerIndex + 1}] Progress: {worker.Progress}%");
            }

            Console.WriteLine(
                $"COMPLETED: Worker [{workerIndex + 1}]");
        }

        private void CancelWorker(object parameter)
        {
            ThreadWorker worker = parameter as ThreadWorker;

            if (worker == null || worker.IsCancelled)
                return;

            int index = Workers.IndexOf(worker);

            if (index < 0)
                return;

            // Mark worker as cancelled.
            worker.Cancel();

            // Stop its asynchronous execution.
            _cancellationSources[index].Cancel();

            Console.WriteLine(
                $"Cancel requested for Worker [{index + 1}]");
        }

        private void UpdateTotalProgress()
        {
            var activeWorkers = Workers
                .Where(worker => !worker.IsCancelled)
                .ToList();

            if (activeWorkers.Count == 0)
            {
                TotalProgress = 0;
                return;
            }

            TotalProgress = (int)activeWorkers.Average(
                worker => worker.Progress);
        }
    }
}
