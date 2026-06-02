# PersonalWinAppDemo

C# WinForms application with FlaUI UI automation tests.

## Projects

- `PersonalWinApp`: Windows Forms desktop application.
- `PersonalWinApp.UiTests`: xUnit + FlaUI UI automation tests.

## Requirements

- Windows
- Visual Studio or .NET SDK

## Build

```powershell
dotnet build PersonalWinAppDemo.slnx
```

## Run UI Tests

```powershell
dotnet test PersonalWinAppDemo.slnx
```

The UI tests launch `PersonalWinApp.exe`, operate the screen with FlaUI, and verify the displayed greeting text.
