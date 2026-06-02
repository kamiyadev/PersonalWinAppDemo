namespace PersonalWinApp; // このアプリケーション用の名前空間です。

static class Program // アプリケーションの起動処理をまとめるクラスです。
{
    /// <summary>
    ///  アプリケーションの最初に実行される入口です。
    /// </summary>
    [STAThread] // Windows Formsでは、画面部品を安全に扱うためにこの指定が必要です。
    static void Main() // アプリケーション開始時に呼び出されるメソッドです。
    {
        ApplicationConfiguration.Initialize(); // フォントや高DPIなど、WinFormsの基本設定を初期化します。
        Application.Run(new Form1()); // Form1画面を表示し、アプリケーションを開始します。
    }    
}
