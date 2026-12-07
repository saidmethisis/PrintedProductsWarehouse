namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// A user command (command pattern). Each command parses its own parameters,
/// calls the service layer and builds the response.
/// </summary>
public interface ICommand
{
    CommandInfo Info { get; }

    Response Execute(Request request);
}
