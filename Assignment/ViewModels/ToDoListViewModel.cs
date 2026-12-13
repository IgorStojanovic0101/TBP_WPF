using Assignment.model;
using System.Collections.ObjectModel;

namespace Assignment.ViewModels
{
    public class ToDoListViewModel
    {
        public ToDoSubmitViewModel ToDoSubmitViewModel { get; set; }

        public ObservableCollection<ToDoItem> Items { get; set; }

        public ToDoListViewModel()
        {
            Items = new ObservableCollection<ToDoItem>();

            ToDoSubmitViewModel = new ToDoSubmitViewModel(AddItem);
        }

        private void AddItem(ToDoItem item)
        {
            int index = 0;

            while (index < Items.Count &&
                   Items[index].Priority <= item.Priority)
            {
                index++;
            }

            Items.Insert(index, item);
        }
    }
}