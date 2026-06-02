namespace PersonalWinApp; // このアプリケーション用の名前空間です。

public partial class Form1 : Form // Windows Formsの画面を表すクラスです。
{
    private readonly TextBox _nameTextBox; // 名前を入力するテキストボックスです。
    private readonly Button _greetButton; // あいさつ文を作るためのボタンです。
    private readonly Label _resultLabel; // 結果メッセージを表示するラベルです。

    public Form1() // Form1画面が作られるときに実行されるコンストラクターです。
    {
        InitializeComponent(); // Visual Studioが自動生成した画面初期化処理を呼び出します。

        Text = "Personal Win App"; // ウィンドウ上部のタイトルを設定します。
        StartPosition = FormStartPosition.CenterScreen; // 起動時に画面中央へ表示します。
        Width = 420; // ウィンドウの横幅を設定します。
        Height = 220; // ウィンドウの高さを設定します。

        var titleLabel = new Label // 画面タイトル用のラベルを作成します。
        {
            Text = "Greeting Tool", // ラベルに表示する文字を設定します。
            AutoSize = true, // 文字の長さに合わせてラベルサイズを自動調整します。
            Font = new Font(Font.FontFamily, 16, FontStyle.Bold), // タイトルを太字で少し大きくします。
            Location = new Point(24, 20) // 画面左上から見た表示位置を指定します。
        };

        var nameLabel = new Label // 入力欄の説明用ラベルを作成します。
        {
            Text = "Name", // ラベルに表示する文字を設定します。
            AutoSize = true, // 文字の長さに合わせてラベルサイズを自動調整します。
            Location = new Point(28, 72) // 画面左上から見た表示位置を指定します。
        };

        _nameTextBox = new TextBox // ユーザーが名前を入力するテキストボックスを作成します。
        {
            Name = "NameTextBox", // C#コードやFlaUIから探しやすい名前を設定します。
            AccessibleName = "NameTextBox", // FlaUIが画面部品を見つけるための名前を設定します。
            Location = new Point(88, 68), // 画面左上から見た表示位置を指定します。
            Width = 220 // テキストボックスの横幅を設定します。
        };

        _greetButton = new Button // あいさつ処理を実行するボタンを作成します。
        {
            Name = "GreetButton", // C#コードやFlaUIから探しやすい名前を設定します。
            AccessibleName = "GreetButton", // FlaUIがボタンを見つけるための名前を設定します。
            Text = "Greet", // ボタン上に表示する文字を設定します。
            Location = new Point(316, 66), // 画面左上から見た表示位置を指定します。
            Width = 72 // ボタンの横幅を設定します。
        };
        _greetButton.Click += GreetButton_Click; // ボタンがクリックされたときに実行する処理を登録します。

        _resultLabel = new Label // あいさつ結果を表示するラベルを作成します。
        {
            Name = "ResultLabel", // FlaUIから探しやすい名前を設定します。
            Text = "Please enter your name.", // 初期表示のメッセージを設定します。
            AutoSize = true, // 文字の長さに合わせてラベルサイズを自動調整します。
            Location = new Point(28, 116) // 画面左上から見た表示位置を指定します。
        };

        Controls.Add(titleLabel); // タイトルラベルを画面に追加します。
        Controls.Add(nameLabel); // 入力欄の説明ラベルを画面に追加します。
        Controls.Add(_nameTextBox); // 名前入力テキストボックスを画面に追加します。
        Controls.Add(_greetButton); // あいさつボタンを画面に追加します。
        Controls.Add(_resultLabel); // 結果表示ラベルを画面に追加します。
    }

    private void GreetButton_Click(object? sender, EventArgs e) // Greetボタンがクリックされたときに実行される処理です。
    {
        var name = _nameTextBox.Text.Trim(); // 入力された名前の前後の空白を取り除きます。
        _resultLabel.Text = string.IsNullOrWhiteSpace(name) // 名前が空かどうかを判定して表示内容を切り替えます。
            ? "Please enter your name." // 名前が空なら入力を促すメッセージを表示します。
            : $"Hello, {name}!"; // 名前が入力されていれば、あいさつ文を表示します。
    }
}
