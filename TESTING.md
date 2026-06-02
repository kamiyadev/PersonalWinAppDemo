# テスト実行手順書

この手順書では、`PersonalWinAppDemo` のFlaUI自動テストを実行する方法を説明します。

## 1. 前提条件

- Windows PCで作業していること。
- Visual Studioがインストールされていること。
- .NET SDKがインストールされていること。
- このリポジトリをローカルPCに取得済みであること。

## 2. テスト内容

このプロジェクトには、以下のUI自動テストがあります。

- 名前を入力して `Greet` ボタンを押すと、あいさつ文が表示されること。
- 名前を入力せずに `Greet` ボタンを押すと、入力を促すメッセージが表示されること。

テストは `PersonalWinApp.UiTests` プロジェクトにあります。

## 3. コマンドでテストを実行する方法

### 3.1 PowerShellを開く

Windowsのスタートメニューから `PowerShell` を起動します。

### 3.2 プロジェクトフォルダへ移動する

リポジトリを保存したフォルダへ移動します。

例:

```powershell
cd C:\Users\ユーザー名\source\repos\PersonalWinAppDemo
```

### 3.3 ソリューションをビルドする

```powershell
dotnet build PersonalWinAppDemo.slnx
```

`ビルドに成功しました。` と表示されれば成功です。

### 3.4 テストを実行する

```powershell
dotnet test PersonalWinAppDemo.slnx
```

テスト実行中にWindowsアプリが自動で起動し、FlaUIが画面を操作します。

### 3.5 成功時の表示例

以下のように表示されれば成功です。

```text
テストの実行に成功しました。
テストの合計数: 2
     成功: 2
```

## 4. Visual Studioでテストを実行する方法

### 4.1 ソリューションを開く

Visual Studioで `PersonalWinAppDemo.slnx` を開きます。

### 4.2 ソリューションをビルドする

メニューから以下を選択します。

```text
ビルド > ソリューションのビルド
```

### 4.3 テスト エクスプローラーを開く

メニューから以下を選択します。

```text
テスト > テスト エクスプローラー
```

### 4.4 テストを実行する

テスト エクスプローラーの `すべて実行` をクリックします。

テスト実行中にWindowsアプリが自動で起動し、入力やボタンクリックが自動で行われます。

## 5. よくあるエラーと対応

### 5.1 アプリのexeが使用中というエラーが出る

以下のようなエラーが出ることがあります。

```text
PersonalWinApp.exe が別のプロセスで使用されています
```

この場合は、起動したまま残っている `PersonalWinApp` を終了してください。

PowerShellで終了する場合:

```powershell
Get-Process PersonalWinApp -ErrorAction SilentlyContinue | Stop-Process -Force
```

その後、もう一度テストを実行します。

### 5.2 画面部品が見つからないエラーが出る

FlaUIは `NameTextBox`、`GreetButton`、`ResultLabel` という名前で画面部品を探しています。

アプリ側の画面部品名を変更した場合は、テストコード側の名前も合わせて変更してください。

### 5.3 テスト実行中にPCを操作して失敗する

FlaUIのUIテストは実際の画面を操作します。

テスト実行中は、マウスやキーボードで別の操作をしないようにしてください。

## 6. テスト対象ファイル

- アプリ本体: `PersonalWinApp\Form1.cs`
- UIテスト: `PersonalWinApp.UiTests\GreetingTests.cs`

## 7. 補足

FlaUIのテストは、通常の単体テストよりも実行環境の影響を受けやすいです。

そのため、まずは以下の順番で確認すると原因を切り分けやすくなります。

```text
1. dotnet build が成功するか
2. アプリ単体で起動できるか
3. dotnet test が成功するか
```
