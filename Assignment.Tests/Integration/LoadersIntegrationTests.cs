
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment.Tests.Integration
{
    [TestClass]
    public class LoadersIntegrationTests
    {
        private async Task WaitUntilAsync(
            Func<bool> condition,
            int timeoutMilliseconds = 3000)
        {
            var stopwatch = Stopwatch.StartNew();

            while (!condition())
            {
                if (stopwatch.ElapsedMilliseconds >= timeoutMilliseconds)
                {
                    Assert.Fail("The expected condition was not reached in time.");
                }

                await Task.Delay(10);
            }
        }

        [TestMethod]
        public async Task Workers_WhenStarted_ProgressIncreases()
        {
            // Arrange
            var vm = new LoadersViewModel(
                50,
                new[] { 10, 10, 10 });

            // Act
            await WaitUntilAsync(() =>
                vm.Workers.All(worker => worker.Elapsed > 0));

            // Assert
            foreach (var worker in vm.Workers)
            {
                Assert.IsTrue(worker.Elapsed > 0);
                Assert.IsTrue(worker.Progress > 0);
            }
        }

        [TestMethod]
        public async Task Worker_WhenCancelled_StopsProgressAndTotalProgressUpdates()
        {
            // Arrange
            var vm = new LoadersViewModel(
                50,
                new[] { 8, 8, 8 });

            var cancelledWorker = vm.Workers[0];
            var firstActiveWorker = vm.Workers[1];
            var secondActiveWorker = vm.Workers[2];

            // Wait until the worker has actually started progressing.
            await WaitUntilAsync(() => cancelledWorker.Elapsed > 0);

            // Act
            vm.CancelWorkerCommand.Execute(cancelledWorker);

            int elapsedAtCancellation = cancelledWorker.Elapsed;

            // Wait for the other two workers to finish.
            await WaitUntilAsync(() =>
                firstActiveWorker.Elapsed == firstActiveWorker.Duration &&
                secondActiveWorker.Elapsed == secondActiveWorker.Duration);

            // Assert
            Assert.IsTrue(cancelledWorker.IsCancelled);

            Assert.AreEqual(
                elapsedAtCancellation,
                cancelledWorker.Elapsed,
                "The cancelled worker should not continue progressing.");

            Assert.AreEqual(100, firstActiveWorker.Progress);
            Assert.AreEqual(100, secondActiveWorker.Progress);

            // Cancelled worker is excluded from TotalProgress.
            Assert.AreEqual(100, vm.TotalProgress);
        }
    }
}
