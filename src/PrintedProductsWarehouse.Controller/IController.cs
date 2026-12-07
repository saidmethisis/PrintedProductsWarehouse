namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// Entry point of the controller layer for the view.
/// </summary>
public interface IController
{
    /// <summary>
    /// Parses a line of user input into a request.
    /// </summary>
    /// <exception cref="InvalidRequestException">When the input cannot be parsed, for example an unclosed quote.</exception>
    Request GetRequest(string? input);

    /// <summary>
    /// Executes a request. Never throws: every failure is returned as an error response.
    /// </summary>
    Response Execute(Request request);

    /// <summary>
    /// Parses and executes a line of user input. Never throws.
    /// </summary>
    Response Execute(string? input);
}
