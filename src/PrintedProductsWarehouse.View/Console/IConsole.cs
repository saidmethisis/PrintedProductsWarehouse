namespace PrintedProductsWarehouse.View.Console;

/// <summary>
/// Visual style of a line of output.
/// </summary>
public enum OutputStyle
{
    Normal,
    Heading,
    Accent,
    Success,
    Error,
    Muted,
}

/// <summary>
/// Text input and output. Lets the view be tested without a real console.
/// </summary>
public interface IConsole
{
    /// <summary>Reads a line; returns <c>null</c> when the input has ended.</summary>
    string? ReadLine();

    /// <summary>Writes text without a line break.</summary>
    void Write(string text, OutputStyle style = OutputStyle.Normal);

    /// <summary>Writes text followed by a line break.</summary>
    void WriteLine(string text = "", OutputStyle style = OutputStyle.Normal);
}
