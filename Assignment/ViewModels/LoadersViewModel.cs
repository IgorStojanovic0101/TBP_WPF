
using Assignment.Commands;
using Assignment.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Diagnostics;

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
            set
            {
                if (_totalProgress == value) return;

                _totalProgress = value;
                OnPropertyChanged(nameof(TotalProgress));
            }
        }

        // Default constructor used by the application.
        public LoadersViewModel()
            : this(1000, null)
        {
        }

        // Configurable constructor for integration tests.
        public LoadersViewModel(
            int updateIntervalMilliseconds,
            int[] durations)
        {
            _updateIntervalMilliseconds = updateIntervalMilliseconds;

            Workers = new ObservableCollection<ThreadWorker>();
            _cancellationSources = new CancellationTokenSource[3];

            CancelWorkerCommand = new RelayCommand(CancelWorker);

            InitializeWorkers(durations);

            Console.WriteLine($"Workers created: {Workers.Count}");

            foreach (var worker in Workers)
            {
                Console.WriteLine(
                    $"Worker: Duration={worker.Duration}, Elapsed={worker.Elapsed}");
            }
        }

        private void InitializeWorkers(int[] durations)
        {
            Random random = new Random();

            // Create three independent workers.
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

                Workers.Add(worker);

                _cancellationSources[i] = new CancellationTokenSource();
            }

            UpdateTotalProgress();

            // Start all three workers independently.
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

                UpdateTotalProgress();
            }

            Console.WriteLine(
                $"COMPLETED: Worker [{workerIndex + 1}]");

            UpdateTotalProgress();
        }

        private void CancelWorker(object parameter)
        {
            ThreadWorker worker = parameter as ThreadWorker;

            if (worker == null || worker.IsCancelled)
                return;

            int index = Workers.IndexOf(worker);

            if (index < 0)
                return;

            worker.IsCancelled = true;

            _cancellationSources[index].Cancel();

            Console.WriteLine($"Cancel requested for Worker [{index + 1}]");

            UpdateTotalProgress();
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
