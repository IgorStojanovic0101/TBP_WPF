
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Assignment.Models
{
    public class ThreadWorker : INotifyPropertyChanged
    {
        private int _duration;
        private int _elapsed;
        private bool _isCancelled;

        public int Duration
        {
            get => _duration;
            set
            {
                if (_duration == value) return;

                _duration = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Progress));
            }
        }

        public int Elapsed
        {
            get => _elapsed;
            set
            {
                if (_elapsed == value) return;

                _elapsed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Progress));
            }
        }

        public bool IsCancelled
        {
            get => _isCancelled;
            set
            {
                if (_isCancelled == value) return;

                _isCancelled = value;
                OnPropertyChanged();
            }
        }

        // Progress calculation is independent of timers or threads.
        public int Progress
        {
            get
            {
                if (Duration <= 0)
                    return 0;

                int progress = Elapsed * 100 / Duration;

                return Math.Min(progress, 100);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public void Cancel()
        {
            IsCancelled = true;
        }
    }
}
