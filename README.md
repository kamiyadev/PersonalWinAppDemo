# PersonalWinAppDemo

C# WinForms アプリケーションと、FlaUI を使った UI 自動テストのサンプルです。

## プロジェクト構成

- `PersonalWinApp`: Windows Forms のデスクトップアプリケーションです。
- `PersonalWinApp.UiTests`: xUnit と FlaUI を使った UI 自動テストです。

## 必要環境

- Windows
- Visual Studio または .NET SDK

## ビルド方法

```powershell
dotnet build PersonalWinAppDemo.slnx
```

## UI テストの実行

```powershell
dotnet test PersonalWinAppDemo.slnx
```

UI テストでは `PersonalWinApp.exe` を起動し、FlaUI で画面操作を行い、表示されるあいさつ文が正しいことを確認します。
