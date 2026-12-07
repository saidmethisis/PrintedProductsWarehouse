using System.Globalization;
using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.View.Console;
using PrintedProductsWarehouse.View.Rendering;

namespace PrintedProductsWarehouse.View;

/// <summary>
/// Console user interface: shows the start screen, reads commands, passes them to the
/// controller and prints the responses. Knows nothing about services or data.
/// </summary>
public sealed class ConsoleView : IView
{
    private const string Prompt = "warehouse> ";
    private const string HelpCommand = "help";

    private readonly IController controller;
    private readonly IConsole console;
    private readonly ApplicationInfo info;
    private readonly ResponseRenderer renderer;

    /// <summary>
    /// Creates the view.
    /// </summary>
    public ConsoleView(IController controller, IConsole console, ApplicationInfo info)
    {
        this.controller = controller ?? throw new ArgumentNullException(nameof(controller));
        this.console = console ?? throw new ArgumentNullException(nameof(console));
        this.info = info ?? throw new ArgumentNullException(nameof(info));
        renderer = new ResponseRenderer(console);
    }

    /// <inheritdoc />
    public void Start()
    {
        ShowBanner();
        renderer.Render(controller.Execute(HelpCommand));

        while (true)
        {
            console.WriteLine();
            console.Write(Prompt, OutputStyle.Accent);

            var input = console.ReadLine();
            if (input is null)
            {
                // The input stream has ended (for example Ctrl+Z or a redirected file).
                console.WriteLine();
                console.WriteLine("Input ended. Goodbye!");
                return;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            var response = controller.Execute(input);
            renderer.Render(response);

            if (response.IsExit)
            {
                return;
            }
        }
    }

    private void ShowBanner()
    {
        var title = $"{info.Name} v{info.Version}";
        var line = new string('=', Math.Max(title.Length, 48));

        console.WriteLine(line, OutputStyle.Heading);
        console.WriteLine(title, OutputStyle.Heading);
        console.WriteLine($"Created:   {info.CreatedOn.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture)}");
        console.WriteLine($"Developer: {info.DeveloperName} <{info.DeveloperEmail}>");
        console.WriteLine(line, OutputStyle.Heading);
        console.WriteLine();
    }
}
