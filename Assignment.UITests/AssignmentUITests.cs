
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using FlaUIApplication = FlaUI.Core.Application;

namespace Assignment.UITests
{
    [TestClass]
    [DoNotParallelize]

    public class AssignmentUITests
    {
        private FlaUIApplication _app;
        private UIA3Automation _automation;
        private Window _mainWindow;

        private readonly string _applicationPath =
            Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\..\..\Assignment\bin\Debug\Assignment.exe"));

        [TestInitialize]
        public void Setup()
        {
            Assert.IsTrue(
                File.Exists(_applicationPath),
                "Application executable was not found: " + _applicationPath +
                ". Build the Assignment project first and check the executable path.");

            _app = FlaUIApplication.Launch(_applicationPath);

            _automation = new UIA3Automation();

            _mainWindow = _app.GetMainWindow(
                _automation,
                TimeSpan.FromSeconds(10));

            Assert.IsNotNull(_mainWindow, "Application window was not found.");
        }

        [TestCleanup]
        public void Cleanup()
        {
            _app?.Close();
            _automation?.Dispose();
        }

        private AutomationElement FindById(string automationId)
        {
            var element = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId(automationId));

            Assert.IsNotNull(
                element,
                "Could not find control: " + automationId);

            return element;
        }

        private AutomationElement[] FindAllById(string automationId)
        {
            return _mainWindow.FindAllDescendants(
                cf => cf.ByAutomationId(automationId));
        }

        private void WaitUntil(
            Func<bool> condition,
            int timeoutMilliseconds = 60000)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            while (!condition())
            {
                if (stopwatch.ElapsedMilliseconds >= timeoutMilliseconds)
                {
                    Assert.Fail(
                        "Expected UI state was not reached within " +
                        timeoutMilliseconds + " ms.");
                }

                Task.Delay(100).Wait();
            }
        }

        // -------------------------------------------------
        // TEST 1: Application startup and navigation
        // -------------------------------------------------

        [TestMethod]
        [Timeout(120000)]
        public void Application_WhenStarted_DisplaysNavigationAndSwitchesViews()
        {
            var loadersButton = FindById("LoadersButton").AsButton();
            var todoButton = FindById("ToDoListButton").AsButton();

            Assert.IsTrue(loadersButton.IsEnabled);
            Assert.IsTrue(todoButton.IsEnabled);

            // Open Loaders
            loadersButton.Invoke();

            WaitUntil(() =>
                FindAllById("WorkerProgressBar").Length == 3);

            // Open To-Do List
            todoButton.Invoke();

            WaitUntil(() =>
                FindAllById("ToDoNameInput").Length > 0);

            Assert.IsTrue(
                FindById("ToDoSubmitButton").IsEnabled);
        }

        // -------------------------------------------------
        // TEST 2: Loaders progress and cancellation
        // -------------------------------------------------

        [TestMethod]
        [Timeout(120000)]
        public void Loaders_WhenOpened_DisplaysThreeWorkersAndCancelStopsProgress()
        {
            FindById("LoadersButton").AsButton().Invoke();

            WaitUntil(
                () => FindAllById("WorkerProgressBar").Length == 3,
                30000);

            var progressBars = FindAllById("WorkerProgressBar");
            var cancelButtons = FindAllById("CancelWorkerButton");

            Assert.AreEqual(3, progressBars.Length);
            Assert.AreEqual(3, cancelButtons.Length);

            // Wait for first worker progress
            double initialProgress =
                progressBars[0].AsProgressBar().Value;

            WaitUntil(
                () => FindAllById("WorkerProgressBar")[0]
                    .AsProgressBar().Value > initialProgress,
                90000);

            progressBars = FindAllById("WorkerProgressBar");

            double progressBeforeCancel =
                progressBars[0].AsProgressBar().Value;

            // Cancel first worker
            cancelButtons[0].AsButton().Invoke();

            // Wait for second worker progress
            double secondWorkerProgress =
                progressBars[1].AsProgressBar().Value;

            WaitUntil(
                () => FindAllById("WorkerProgressBar")[1]
                    .AsProgressBar().Value > secondWorkerProgress,
                90000);

            // Verify cancelled worker stopped
            double progressAfterCancel =
                FindAllById("WorkerProgressBar")[0]
                    .AsProgressBar().Value;

            Assert.AreEqual(
                progressBeforeCancel,
                progressAfterCancel,
                "Cancelled worker continued progressing.");

            // Verify total progress excludes cancelled worker
            var currentProgressBars = FindAllById("WorkerProgressBar");

            double expectedTotal = Math.Floor(
                (currentProgressBars[1].AsProgressBar().Value +
                 currentProgressBars[2].AsProgressBar().Value) / 2);

            double actualTotal =
                FindById("TotalProgressBar").AsProgressBar().Value;

            Assert.AreEqual(expectedTotal, actualTotal, 0.1);
        }

        // -------------------------------------------------
        // TEST 3: To-Do form and item ordering
        // -------------------------------------------------

        [TestMethod]
        [Timeout(120000)]
        public void ToDo_WhenItemsAreSubmitted_DisplaysThemInPriorityOrder()
        {
            FindById("ToDoListButton").AsButton().Invoke();

            WaitUntil(() =>
                FindAllById("ToDoNameInput").Length > 0);

            // Submit items
            SubmitTodoItem("Buy groceries", 3);
            SubmitTodoItem("Finish assignment", 1);
            SubmitTodoItem("Clean room", 2);
            SubmitTodoItem("Prepare presentation", 1);
            SubmitTodoItem("Wash car", 3);

            // Wait for all items to appear
            WaitUntil(() =>
                FindAllById("ToDoItemName").Length == 5);

            var actualNames = FindAllById("ToDoItemName")
                .Select(element => element.Name)
                .ToArray();

            CollectionAssert.AreEqual(
                new[]
                {
                    "Finish assignment",
                    "Prepare presentation",
                    "Clean room",
                    "Buy groceries",
                    "Wash car"
                },
                actualNames);
        }

        private void SubmitTodoItem(string name, int priority)
        {
            var nameInput = FindById("ToDoNameInput").AsTextBox();
            var prioritySelector =
                FindById("ToDoPrioritySelector").AsComboBox();

            var submitButton =
                FindById("ToDoSubmitButton").AsButton();

            nameInput.Enter(name);

            // Priority options are 1, 2 and 3.
            prioritySelector.Select(priority - 1);

            submitButton.Invoke();

            // Wait until the form is cleared
            WaitUntil(() => nameInput.Text == string.Empty);
        }
    }
}
