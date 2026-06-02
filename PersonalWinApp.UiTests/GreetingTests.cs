using FlaUI.Core; // FlaUIでアプリを起動・操作するための基本機能を使います。
using FlaUI.Core.AutomationElements; // ウィンドウやボタンなどの画面部品を扱うために使います。
using FlaUI.UIA3; // Windows UI Automation 3を使って画面操作するために使います。
using Xunit; // xUnitのテスト機能を使います。

[assembly: CollectionBehavior(DisableTestParallelization = true)] // UIテストが同時実行されて画面操作が衝突しないようにします。

namespace PersonalWinApp.UiTests; // UIテスト用プロジェクトの名前空間です。

public sealed class GreetingTests // あいさつ機能のUIテストをまとめるクラスです。
{
    [Fact] // xUnitに「これはテストメソッドです」と伝える属性です。
    public void GreetButton_ShowsGreetingForEnteredName() // 名前を入力してボタンを押すと、あいさつ文が出ることを確認します。
    {
        var app = Application.Launch(GetApplicationPath()); // テスト対象のWindowsアプリを起動します。
        using var automation = new UIA3Automation(); // FlaUIが画面部品を操作するための自動化オブジェクトを作ります。
        try // テスト中に例外が起きても、最後にアプリを終了できるようにします。
        {
            var window = GetMainWindow(app, automation); // 起動したアプリのメインウィンドウを取得します。

            var nameTextBox = FindByAutomationId(window, "NameTextBox").AsTextBox(); // 名前入力欄を取得します。
            var greetButton = FindByAutomationId(window, "GreetButton").AsButton(); // Greetボタンを取得します。
            var resultLabel = FindByAutomationId(window, "ResultLabel").AsLabel(); // 結果表示ラベルを取得します。

            nameTextBox.Enter("Yamada"); // 名前入力欄に「Yamada」と入力します。
            greetButton.Click(); // Greetボタンをクリックします。

            Assert.Equal("Hello, Yamada!", resultLabel.Text); // 結果ラベルに期待通りの文字が表示されたか確認します。
        }
        finally // テスト成功・失敗に関係なく必ず実行されます。
        {
            app.Kill(); // 起動したアプリを終了し、次のテストに影響を残さないようにします。
        }
    }

    [Fact] // xUnitに「これはテストメソッドです」と伝える属性です。
    public void GreetButton_ShowsPromptWhenNameIsEmpty() // 名前が空のままボタンを押すと、入力を促す文が出ることを確認します。
    {
        var app = Application.Launch(GetApplicationPath()); // テスト対象のWindowsアプリを起動します。
        using var automation = new UIA3Automation(); // FlaUIが画面部品を操作するための自動化オブジェクトを作ります。
        try // テスト中に例外が起きても、最後にアプリを終了できるようにします。
        {
            var window = GetMainWindow(app, automation); // 起動したアプリのメインウィンドウを取得します。

            var greetButton = FindByAutomationId(window, "GreetButton").AsButton(); // Greetボタンを取得します。
            var resultLabel = FindByAutomationId(window, "ResultLabel").AsLabel(); // 結果表示ラベルを取得します。

            greetButton.Click(); // 名前を入力しない状態でGreetボタンをクリックします。

            Assert.Equal("Please enter your name.", resultLabel.Text); // 入力を促すメッセージが表示されたか確認します。
        }
        finally // テスト成功・失敗に関係なく必ず実行されます。
        {
            app.Kill(); // 起動したアプリを終了し、次のテストに影響を残さないようにします。
        }
    }

    private static AutomationElement FindByAutomationId(Window window, string automationId) // AutomationIdを使って画面部品を探す共通処理です。
    {
        return window.FindFirstDescendant(cf => cf.ByAutomationId(automationId)) // 指定されたAutomationIdを持つ画面部品を探します。
            ?? throw new InvalidOperationException($"Could not find element: {automationId}"); // 見つからなければ分かりやすいエラーを出します。
    }

    private static Window GetMainWindow(Application app, UIA3Automation automation) // アプリのメインウィンドウを取得する共通処理です。
    {
        return app.GetMainWindow(automation, TimeSpan.FromSeconds(5)) // 最大5秒待ってメインウィンドウを取得します。
            ?? throw new InvalidOperationException("Application main window was not found."); // 見つからなければ分かりやすいエラーを出します。
    }

    private static string GetApplicationPath() // テスト対象アプリのexeファイルパスを取得する共通処理です。
    {
        var applicationPath = Path.Combine(AppContext.BaseDirectory, "PersonalWinApp.exe"); // テスト出力フォルダ内のアプリexeを指します。

        if (!File.Exists(applicationPath)) // exeファイルが存在するか確認します。
        {
            throw new FileNotFoundException("Application executable was not copied to the test output directory.", applicationPath); // 存在しない場合は原因が分かるエラーを出します。
        }

        return applicationPath; // 見つかったexeファイルのパスを返します。
    }
}
