namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// A user command (command pattern). Each command parses its own parameters,
/// calls the service layer and builds the response.
/// </summary>
public interface ICommand
{
    /// <summary>Name, usage and description shown in the help.</summary>
    CommandInfo Info { get; }

    /// <summary>
    /// Executes the command.
    /// </summary>
    /// <returns>The result; failures are returned as error responses.</returns>
    Response Execute(Request request);
}
