namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Description of a command for the help screen.
/// </summary>
/// <param name="Name">Name the user types.</param>
/// <param name="Usage">Syntax with parameters.</param>
/// <param name="Description">What the command does.</param>
public sealed record CommandInfo(string Name, string Usage, string Description);
