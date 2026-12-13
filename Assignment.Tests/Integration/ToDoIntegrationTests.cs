
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Assignment.Tests.Integration
{
    [TestClass]
    public class ToDoIntegrationTests
    {
        [TestMethod]
        public void SubmitForm_WhenMultipleItemsAreSubmitted_AddsThemToListInCorrectOrder()
        {
            // Arrange
            var vm = new ToDoListViewModel();

            // Act
            SubmitItem(vm, "Buy groceries", 3);
            SubmitItem(vm, "Finish assignment", 1);
            SubmitItem(vm, "Clean room", 2);
            SubmitItem(vm, "Prepare presentation", 1);
            SubmitItem(vm, "Wash car", 3);

            // Assert
            Assert.AreEqual(5, vm.Items.Count);

            Assert.AreEqual(
                "Finish assignment",
                vm.Items[0].Name);

            Assert.AreEqual(
                "Prepare presentation",
                vm.Items[1].Name);

            Assert.AreEqual(
                "Clean room",
                vm.Items[2].Name);

            Assert.AreEqual(
                "Buy groceries",
                vm.Items[3].Name);

            Assert.AreEqual(
                "Wash car",
                vm.Items[4].Name);

            // Check that the priorities are sorted.
            CollectionAssert.AreEqual(
                new[] { 1, 1, 2, 3, 3 },
                vm.Items.Select(item => item.Priority).ToArray());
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
    }
}
