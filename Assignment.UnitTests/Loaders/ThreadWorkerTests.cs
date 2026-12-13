using Assignment.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.UnitTests.Loaders
{
    [TestClass]
    public class ThreadWorkerTests
    {
        [TestMethod]
        public void Progress_WhenElapsedIsHalfOfDuration_Returns50()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 50,
                Elapsed = 25
            };

            // Act
            int result = worker.Progress;

            // Assert
            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void Progress_WhenCompleted_Returns100()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 30,
                Elapsed = 30
            };

            // Act
            int result = worker.Progress;

            // Assert
            Assert.AreEqual(100, result);
        }

        [TestMethod]
        public void Progress_WhenElapsedExceedsDuration_Returns100()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 10,
                Elapsed = 15
            };

            // Act
            int result = worker.Progress;

            // Assert
            Assert.AreEqual(100, result);
        }

        [TestMethod]
        public void Progress_WhenDurationIsZero_ReturnsZero()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 0,
                Elapsed = 0
            };

            // Act
            int result = worker.Progress;

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Progress_WhenElapsedIsZero_ReturnsZero()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 50,
                Elapsed = 0
            };

            // Act
            int result = worker.Progress;

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Cancel_WhenCalled_SetsIsCancelledToTrue()
        {
            // Arrange
            var worker = new ThreadWorker
            {
                Duration = 30,
                Elapsed = 10
            };

            // Act
            worker.Cancel();

            // Assert
            Assert.IsTrue(worker.IsCancelled);
        }
    }
}