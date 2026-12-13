# Testing Guide

## 1. Overview

This solution uses **MSTest** for automated tests and **FlaUI (UIA3)** for Windows UI automation. Tests are organized into three levels:

- **Unit tests** verify individual classes and business logic in isolation.
- **Integration tests** verify that application components work together, including asynchronous worker progress and cancellation.
- **UI tests** launch the WPF application and interact with its controls through the Windows UI Automation framework.

The application targets **.NET Framework 4.8**.

## 2. Prerequisites

Before running the tests, make sure you have:

- Windows, because the application is a WPF desktop application and the UI tests use Windows UI Automation.
- Visual Studio with the **.NET desktop development** workload.
- The **.NET Framework 4.8 Developer Pack**.
- NuGet packages restored for the solution.
- The solution built successfully in the **Debug** configuration.

The UI test project uses MSTest and **FlaUI.UIA3**. The FlaUI package provides the UI Automation support used to locate controls by their `AutomationProperties.AutomationId` and interact with them.

## 3. Test organization

The solution contains the following test areas:

| Test area | Purpose |
|---|---|
| Unit tests | Verify worker calculations, total progress, cancellation state, To-Do submission, priority ordering, and priority-to-color mapping. |
| Integration tests | Verify asynchronous worker progress and cancellation, total-progress updates, and the To-Do submission/list flow. |
| `Assignment.UITests` | Verify navigation, the three worker progress bars, cancellation behavior, total progress, and To-Do item ordering through the real WPF interface. |

Unit tests are designed to be fast and deterministic. They do not depend on real-time worker delays. Integration tests exercise asynchronous behavior with configurable, shorter update intervals. UI tests launch the actual application and therefore take longer to execute.

## 4. Build the solution

Open the solution in Visual Studio, restore NuGet packages, and build the solution using **Debug** configuration.

You can also build from a Visual Studio Developer Command Prompt, from the directory containing the solution file:

```powershell
msbuild Assignment.sln /t:Build /p:Configuration=Debug
```

Build the WPF `Assignment` project before running UI tests. The UI tests launch the executable from:

```text
Assignment\bin\Debug\Assignment.exe
```

The UI test project calculates this path relative to its own test output directory. If the executable is missing, build the `Assignment` project and check that the output path matches the location above.

## 5. Run the tests

### Visual Studio Test Explorer

1. Build the solution in Debug configuration.
2. Open **Test > Test Explorer**.
3. Select the tests or test group you want to run.
4. Choose **Run** or **Run All**.

The UI tests launch desktop windows and should run sequentially. The UI test class is marked with `DoNotParallelize` to avoid multiple UI tests interfering with each other. Unit tests can be run independently of the UI tests.

### Command line

From a Visual Studio Developer Command Prompt, build the solution first, then run the compiled test assemblies with `vstest.console.exe`.

For example, if the test assemblies are in the usual Debug output folders:

```powershell
vstest.console.exe Assignment.Tests\bin\Debug\Assignment.Tests.dll
vstest.console.exe Assignment.UITests\bin\Debug\Assignment.UITests.dll
```

Run the two commands separately. If your test project uses a different output folder or assembly name, update the paths to match the generated `.dll` files. If unit and integration tests are in the same test project, running that test assembly executes both groups.

## 6. UI test notes

UI tests require an interactive Windows desktop session. Do not run them in parallel with other UI tests that launch the same application. They use AutomationIds defined in the WPF views, including navigation buttons, worker progress bars, cancellation buttons, and To-Do form controls.

The UI tests use condition-based waiting rather than relying on a fixed delay for each UI state. Worker tests have longer timeouts because workers update asynchronously and the machine may be under load.

Close any manually opened copy of the application before investigating a UI automation failure. If a UI test cannot find a control, verify that its `AutomationProperties.AutomationId` in XAML matches the ID used by the test.

## 7. Expected test coverage

The automated tests cover the main requirements:

- Exactly three workers are created, and generated durations are within the required 10–50 second range.
- Worker progress is calculated correctly, including completion and boundary cases.
- Total progress is calculated from non-cancelled workers and becomes zero when all workers are cancelled.
- Cancelling a worker stops its progress.
- To-Do items are sorted by priority (1, then 2, then 3), while items with equal priority retain their submission order.
- Priority values map to the required colors: priority 1 is red, priority 2 is yellow, and priority 3 is green.
- Empty or whitespace-only To-Do names are not submitted, and valid names are trimmed.
- UI navigation, worker controls, and To-Do submission/order are checked through the real application interface.

Run the complete test suite after making changes to worker behavior, To-Do logic, view models, or XAML AutomationIds.
