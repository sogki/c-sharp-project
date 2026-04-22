# Task Tracker WinForms Learning Guide

## What changed

This project now uses **Windows Forms (GUI)** instead of a text-only console loop.

- `Program.cs` starts the GUI app and opens `MainForm`
- `MainForm.cs` contains:
  - UI setup (labels, textbox, list, buttons)
  - Button click events
  - Task list rendering logic
  - JSON save/load logic (`tasks.json`)
  - Styling controls (theme color picker + list font size slider)
- `AppSettings.cs` stores UI preferences model (theme + list font size)
- `TodoItem.cs` remains your task model

## Beginner map of MainForm

1. **Fields**  
   Store state (`_tasks`) and controls (`_taskInput`, `_taskList`, etc.).

2. **Constructor**  
   Calls setup methods in order:
   - `InitializeWindow()`
   - `InitializeControls()`
   - `WireEvents()`
   - `RenderTaskList()`

3. **Event handlers**  
   User actions (button clicks and Enter key) call your app methods.

4. **Render method**  
   `RenderTaskList()` redraws what the user sees, based on `_tasks`.

5. **Persistence methods**
   - `SaveTasksToDisk()` writes tasks to JSON
   - `LoadTasksFromDisk()` reads tasks from JSON on startup

6. **Style methods**
   - `ApplyListFontSize()` updates list font in real time
   - `PickThemeColor()` opens the color picker dialog
   - `ApplyTheme()` applies selected theme to controls

## JSON persistence tutorial (important)

The app now creates a `tasks.json` file in the app output folder.

- Every add/mark/delete operation calls `SaveTasksToDisk()`
- On startup, the constructor calls `LoadTasksFromDisk()`
- Serialization/deserialization is done with `System.Text.Json`

Core idea: your UI state (`_tasks`) is now backed by a file so it survives app restarts.

## Styling tutorial (interactive)

Two new styling features were added:

1. **Theme Color button**
   - Opens a `ColorDialog`
   - Selected color is passed to `ApplyTheme()`
   - Form background and panel-like control colors update

2. **Font Size slider**
   - A `TrackBar` control lets user pick list font size from 9 to 18
   - `ApplyListFontSize()` is called on slider scroll
   - Label updates to show current size

## Settings persistence tutorial

UI preferences are now saved in `settings.json`:

- `ThemeArgb`: selected theme color
- `ListFontSize`: selected list font size

Flow:

1. Startup calls `LoadSettingsFromDisk()`
2. Theme and slider value are applied
3. Any theme/font change calls `SaveSettingsToDisk()`

This pattern is a common junior-dev step: separate **data model** (`AppSettings`) from **UI behavior** (`MainForm`).

## Styling knobs to experiment with

Open `MainForm.cs` and try changing:

- `BackColor` / `ForeColor` for app theme colors
- `Font` for readability and style
- `Size` and `Location` for layout
- `FlatStyle` and `FlatAppearance.BorderSize` for button look
- Per-button background colors in `ConfigureButton`
- Slider range (`Minimum` / `Maximum`) for font controls
- Theme derivation logic in `ApplyTheme()`

Tip: change one style setting at a time and run the app to see the result.

## How to run

From the `TaskTracker` folder:

```powershell
dotnet run
```

## Good next learning upgrades

1. Add "priority" using an enum (`Low`, `Medium`, `High`)
2. Add a search box to filter task list
3. Replace absolute positioning with layout containers (`TableLayoutPanel`)
4. Add due dates and "overdue" highlighting

## Junior developer path (project-based)

Use this app as your training ground. Build these in order:

1. **Refactor to services**
   - Create `TaskRepository` and `SettingsRepository`
   - Move file I/O out of `MainForm`
2. **Validation and error handling**
   - Add max task length and duplicate checks
   - Improve error messages and fallback behavior
3. **Architecture**
   - Split UI from logic (simple MVVM-style or presenter pattern)
4. **Testing**
   - Add unit tests for repositories and core task logic
5. **Source control workflow**
   - Use small feature branches and meaningful commit messages
6. **Portfolio quality**
   - Add README screenshots, setup steps, and feature list
   - Publish as a polished GitHub project

## Dependency Injection: register and fetch

This project now uses dependency injection (DI) in `Program.cs`.

1. **Register**
   - Add mappings in `ConfigureServices(...)`, for example:
   - `services.AddSingleton<ITaskRepository, TaskRepository>();`
   - `services.AddSingleton<ITaskService, TaskService>();`

2. **Build provider**
   - `using var serviceProvider = services.BuildServiceProvider();`

3. **Fetch**
   - `var mainForm = serviceProvider.GetRequiredService<MainForm>();`
   - DI automatically creates `MainForm` and injects constructor dependencies.

4. **Constructor injection**
   - `MainForm` now asks for abstractions:
   - `MainForm(ITaskService taskService, ISettingsService settingsService)`
   - This keeps UI decoupled from concrete file classes.
