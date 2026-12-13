using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Assignment.UnitTests.Loaders
{
    [TestClass]
    public class LoadersViewModelTests
    {
        private LoadersViewModel CreateViewModel()
        {
            return new LoadersViewModel(
                1000,
                new[] { 10, 10, 10 },
                false);
        }

        [TestMethod]
        public void Workers_OnInitialization_ContainsExactlyThree()
        {
            // Arrange
            var vm = CreateViewModel();

            // Act
            int count = vm.Workers.Count;

            // Assert
            Assert.AreEqual(3, count);
        }

        [TestMethod]
        public void Workers_OnInitialization_HaveDurationsBetween10And50()
        {
            // Arrange
            var vm = new LoadersViewModel(
                1000,
                null,
                false);

            // Act
            var durations = vm.Workers.Select(worker => worker.Duration);

            // Assert
            Assert.AreEqual(3, durations.Count());

            foreach (int duration in durations)
            {
                Assert.IsTrue(
                    duration >= 10 && duration <= 50,
                    $"Invalid duration: {duration}");
            }
        }

        [TestMethod]
        public void TotalProgress_WhenOneWorkerIsCancelled_ExcludesCancelledWorker()
        {
            // Arrange
            var vm = CreateViewModel();

            vm.Workers[0].Elapsed = 4; // 40%
            vm.Workers[1].Elapsed = 6; // 60%
            vm.Workers[2].Elapsed = 8; // 80%

            // Cancel first worker
            vm.Workers[0].Cancel();

            // Act
            int result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(70, result);
        }

        [TestMethod]
        public void TotalProgress_WhenAllWorkersAreCancelled_ReturnsZero()
        {
            // Arrange
            var vm = CreateViewModel();

            vm.Workers[0].Cancel();
            vm.Workers[1].Cancel();
            vm.Workers[2].Cancel();

            // Act
            int result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void TotalProgress_WhenNoWorkersAreCancelled_ReturnsAverage()
        {
            // Arrange
            var vm = CreateViewModel();

            vm.Workers[0].Elapsed = 4; // 40%
            vm.Workers[1].Elapsed = 6; // 60%
            vm.Workers[2].Elapsed = 8; // 80%

            // Act
            int result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(60, result);
        }

        [TestMethod]
        public void TotalProgress_WhenWorkerProgressChanges_UpdatesAutomatically()
        {
            // Arrange
            var vm = CreateViewModel();

            vm.Workers[0].Elapsed = 5;
            vm.Workers[1].Elapsed = 5;
            vm.Workers[2].Elapsed = 5;

            // Act
            vm.Workers[0].Elapsed = 10;

            // Assert
            Assert.AreEqual(66, vm.TotalProgress);
        }
    }
}