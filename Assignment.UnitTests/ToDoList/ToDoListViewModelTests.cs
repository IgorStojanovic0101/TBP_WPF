using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Assignment.UnitTests.ToDoList
{
    [TestClass]
    public class ToDoListViewModelTests
    {
        private ToDoListViewModel CreateViewModel()
        {
            return new ToDoListViewModel();
        }

        private void SubmitItem(
            ToDoListViewModel vm,
            string name,
            int priority)
        {
            vm.ToDoSubmitViewModel.ItemName = name;
            vm.ToDoSubmitViewModel.SelectedPriority = priority;
            vm.ToDoSubmitViewModel.SubmitCommand.Execute(null);
        }

        [TestMethod]
        public void Items_WhenDifferentPrioritiesAreSubmitted_AreSortedByPriority()
        {
            // Arrange
            var vm = CreateViewModel();

            // Act
            SubmitItem(vm, "Low priority", 3);
            SubmitItem(vm, "High priority", 1);
            SubmitItem(vm, "Medium priority", 2);

            // Assert
            Assert.AreEqual(1, vm.Items[0].Priority);
            Assert.AreEqual(2, vm.Items[1].Priority);
            Assert.AreEqual(3, vm.Items[2].Priority);
        }

        [TestMethod]
        public void Items_WhenSamePriorityIsSubmitted_RetainsInsertionOrder()
        {
            // Arrange
            var vm = CreateViewModel();

            // Act
            SubmitItem(vm, "First", 2);
            SubmitItem(vm, "Second", 2);
            SubmitItem(vm, "Third", 2);

            // Assert
            Assert.AreEqual("First", vm.Items[0].Name);
            Assert.AreEqual("Second", vm.Items[1].Name);
            Assert.AreEqual("Third", vm.Items[2].Name);
        }

        [TestMethod]
        public void Items_WhenNewItemHasHighestPriority_InsertsAtBeginning()
        {
            // Arrange
            var vm = CreateViewModel();
            SubmitItem(vm, "Existing", 2);

            // Act
            SubmitItem(vm, "Highest", 1);

            // Assert
            Assert.AreEqual("Highest", vm.Items[0].Name);
            Assert.AreEqual("Existing", vm.Items[1].Name);
        }

        [TestMethod]
        public void Items_WhenNewItemHasLowestPriority_InsertsAtEnd()
        {
            // Arrange
            var vm = CreateViewModel();
            SubmitItem(vm, "First", 1);
            SubmitItem(vm, "Second", 2);

            // Act
            SubmitItem(vm, "Lowest", 3);

            // Assert
            Assert.AreEqual("Lowest", vm.Items[2].Name);
        }
    }
}
