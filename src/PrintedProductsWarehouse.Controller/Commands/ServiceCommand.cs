using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Exceptions;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Base class for commands that use the product service. Turns expected failures
/// (bad parameters, broken business rules, unreadable data) into error responses,
/// so concrete commands only describe the successful path.
/// </summary>
public abstract class ServiceCommand : ICommand
{
    /// <summary>Creates the command over the service.</summary>
    protected ServiceCommand(IProductService service)
    {
        Service = service ?? throw new ArgumentNullException(nameof(service));
    }

    /// <inheritdoc />
    public abstract CommandInfo Info { get; }

    /// <summary>Product service used by the command.</summary>
    protected IProductService Service { get; }

    /// <inheritdoc />
    public Response Execute(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            return ExecuteCore(request);
        }
        catch (InvalidRequestException ex)
        {
            return Response.Error($"{ex.Message} Usage: {Info.Usage}");
        }
        catch (ValidationException ex)
        {
            return Response.Error($"Invalid request: {ex.Message}");
        }
        catch (ServiceException ex)
        {
            return Response.Error($"Operation failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Checks that the request has no parameters, for commands that take none.
    /// </summary>
    /// <exception cref="InvalidRequestException">When parameters were given.</exception>
    protected static void RequireNoParameters(Request request)
    {
        if (request.Parameters.Count != 0)
        {
            throw new InvalidRequestException("This command takes no parameters.");
        }
    }

    /// <summary>
    /// Executes the command. May throw <see cref="InvalidRequestException"/> or <see cref="ServiceException"/>.
    /// </summary>
    protected abstract Response ExecuteCore(Request request);
}
