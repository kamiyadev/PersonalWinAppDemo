using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace PersonalWinApp.UiTests;

public sealed class GreetingTests
{
    [Fact]
    public void GreetButton_ShowsGreetingForEnteredName()
    {
        var app = Application.Launch(GetApplicationPath());
        using var automation = new UIA3Automation();
        try
        {
            var window = GetMainWindow(app, automation);

            var nameTextBox = FindByAutomationId(window, "NameTextBox").AsTextBox();
            var greetButton = FindByAutomationId(window, "GreetButton").AsButton();
            var resultLabel = FindByAutomationId(window, "ResultLabel").AsLabel();

            nameTextBox.Enter("Yamada");
            greetButton.Click();

            Assert.Equal("Hello, Yamada!", resultLabel.Text);
        }
        finally
        {
            app.Kill();
        }
    }

    [Fact]
    public void GreetButton_ShowsPromptWhenNameIsEmpty()
    {
        var app = Application.Launch(GetApplicationPath());
        using var automation = new UIA3Automation();
        try
        {
            var window = GetMainWindow(app, automation);

            var greetButton = FindByAutomationId(window, "GreetButton").AsButton();
            var resultLabel = FindByAutomationId(window, "ResultLabel").AsLabel();

            greetButton.Click();

            Assert.Equal("Please enter your name.", resultLabel.Text);
        }
        finally
        {
            app.Kill();
        }
    }

    private static AutomationElement FindByAutomationId(Window window, string automationId)
    {
        return window.FindFirstDescendant(cf => cf.ByAutomationId(automationId))
            ?? throw new InvalidOperationException($"Could not find element: {automationId}");
    }

    private static Window GetMainWindow(Application app, UIA3Automation automation)
    {
        return app.GetMainWindow(automation, TimeSpan.FromSeconds(5))
            ?? throw new InvalidOperationException("Application main window was not found.");
    }

    private static string GetApplicationPath()
    {
        var applicationPath = Path.Combine(AppContext.BaseDirectory, "PersonalWinApp.exe");

        if (!File.Exists(applicationPath))
        {
            throw new FileNotFoundException("Application executable was not copied to the test output directory.", applicationPath);
        }

        return applicationPath;
    }
}
