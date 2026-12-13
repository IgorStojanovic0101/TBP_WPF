using Assignment.Commands;
using Assignment.model;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace Assignment.ViewModels
{
    public class ToDoSubmitViewModel : ViewModelBase
    {
        private readonly Action<ToDoItem> _onItemSubmitted;

        private string _itemName;
        private int _selectedPriority = 1;

        public string ItemName
        {
            get => _itemName;
            set
            {
                _itemName = value;
                OnPropertyChanged(nameof(ItemName));
            }
        }

        public int SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged(nameof(SelectedPriority));
            }
        }

        public List<int> Priorities { get; private set; }

        public ICommand SubmitCommand { get; private set; }

        public ToDoSubmitViewModel(Action<ToDoItem> onItemSubmitted)
        {
            _onItemSubmitted = onItemSubmitted;

            Priorities = new List<int> { 1, 2, 3 };

            SubmitCommand = new RelayCommand(SubmitItem);
        }

        private void SubmitItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(ItemName))
                return;

            var item = new ToDoItem
            {
                Name = ItemName.Trim(),
                Priority = SelectedPriority
            };

            _onItemSubmitted?.Invoke(item);

            ItemName = string.Empty;
            SelectedPriority = 1;
        }
    }
}