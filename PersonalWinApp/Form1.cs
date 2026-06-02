namespace PersonalWinApp;

public partial class Form1 : Form
{
    private readonly TextBox _nameTextBox;
    private readonly Button _greetButton;
    private readonly Label _resultLabel;

    public Form1()
    {
        InitializeComponent();

        Text = "Personal Win App";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 420;
        Height = 220;

        var titleLabel = new Label
        {
            Text = "Greeting Tool",
            AutoSize = true,
            Font = new Font(Font.FontFamily, 16, FontStyle.Bold),
            Location = new Point(24, 20)
        };

        var nameLabel = new Label
        {
            Text = "Name",
            AutoSize = true,
            Location = new Point(28, 72)
        };

        _nameTextBox = new TextBox
        {
            Name = "NameTextBox",
            AccessibleName = "NameTextBox",
            Location = new Point(88, 68),
            Width = 220
        };

        _greetButton = new Button
        {
            Name = "GreetButton",
            AccessibleName = "GreetButton",
            Text = "Greet",
            Location = new Point(316, 66),
            Width = 72
        };
        _greetButton.Click += GreetButton_Click;

        _resultLabel = new Label
        {
            Name = "ResultLabel",
            Text = "Please enter your name.",
            AutoSize = true,
            Location = new Point(28, 116)
        };

        Controls.Add(titleLabel);
        Controls.Add(nameLabel);
        Controls.Add(_nameTextBox);
        Controls.Add(_greetButton);
        Controls.Add(_resultLabel);
    }

    private void GreetButton_Click(object? sender, EventArgs e)
    {
        var name = _nameTextBox.Text.Trim();
        _resultLabel.Text = string.IsNullOrWhiteSpace(name)
            ? "Please enter your name."
            : $"Hello, {name}!";
    }
}
