namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// Entry point of the controller layer for the view.
/// </summary>
public interface IController
{
    Request GetRequest(string? input);

    Response Execute(Request request);

    Response Execute(string? input);
}
