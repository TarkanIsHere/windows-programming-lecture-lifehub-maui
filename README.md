# LifeHub

**Windows desktop** · .NET 9 · .NET MAUI · C# · XAML

[Türkçe](docs/README.tr.md) · [Open the solution](LifeHub.sln) · [Browse the source](src/LifeHub/)

LifeHub brings a habit checklist, a mood journal and a task planner into one desktop app. The dashboard shows your latest mood, the number of habits you have checked off and the next task due.

> **Session only.** LifeHub keeps entries in memory. Closing the app clears all habits, journal entries and tasks.

## Try it on Windows

1. Install the .NET 9 SDK and the **.NET Multi-platform App UI development** workload in Visual Studio 2022.
2. Open [LifeHub.sln](LifeHub.sln) and let Visual Studio restore the NuGet packages.
3. Select **Windows Machine** and press **F5**.

The [project](src/LifeHub/LifeHub.csproj) targets `net9.0-windows10.0.19041.0`. To build from a terminal with the Windows MAUI workload installed, run `dotnet build LifeHub.sln` at the repository root.

## A quick walkthrough

| Screen | Try this |
| --- | --- |
| **Habit Tracker** | Add “Read for 20 minutes”, set the frequency to “Daily” and check it off. |
| **Mood Journal** | Record how you feel and add an optional note. You can edit or delete the entry later. |
| **Planner** | Choose **Upcoming → Add Task**, enter a title and a due date, then select **Save**. |
| **Dashboard** | Review the completed habit count, latest mood and earliest pending task. |

Check a task in **Upcoming** to move it to **Completed**. Uncheck it to move it back. The dashboard updates when you return.

The daily and weekly habit cards currently count the same checked items. LifeHub does not yet store a dated completion history.

## How the app fits together

[AppShell.xaml](src/LifeHub/AppShell.xaml) defines the navigation menu and planner tabs. [MauiProgram.cs](src/LifeHub/MauiProgram.cs) registers the pages, view models and shared data services with the .NET dependency injection container.

| Directory | Responsibility |
| --- | --- |
| [Views](src/LifeHub/Views/) | XAML screens and UI events |
| [ViewModels](src/LifeHub/ViewModels/) | Bindable state and commands for each screen |
| [Services/Data](src/LifeHub/Services/Data/) | In-memory collections shared across screens |
| [Models](src/LifeHub/Models/) | Habits, mood entries and planner tasks |
| [Resources](src/LifeHub/Resources/) | Fonts, colors, styles and app artwork |

For an example of the MVVM pattern, follow a new task from [PlannerAddViewModel](src/LifeHub/ViewModels/Planner/PlannerAddViewModel.cs) to [PlannerService](src/LifeHub/Services/Data/PlannerService.cs). [DashboardViewModel](src/LifeHub/ViewModels/Dashboard/DashboardViewModel.cs) listens for changes and selects the next task by due date.

## Local files

Keep reports and other private documents in `local-only/`. Use `local-only/previous/` for archived files. Git ignores both directories.

After cloning, run `git config --local core.hooksPath .githooks` once to enable the pre-commit check. It checks the index for ignored files and scans staged text for sequences of 10 or more digits that may be student IDs.

## Contributors

Kerem Durmush · Tarkan Mecit Yıldız · Ulaş Arslan · Deniz Kabakçılı
