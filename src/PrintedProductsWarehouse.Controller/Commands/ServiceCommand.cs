using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Exceptions;

namespace PrintedProductsWarehouse.Controller.Commands;

public abstract class ServiceCommand : ICommand
{
    protected ServiceCommand(IProductService service)
    {
        Service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public abstract CommandInfo Info { get; }

    protected IProductService Service { get; }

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

    protected static void RequireNoParameters(Request request)
    {
        if (request.Parameters.Count != 0)
        {
            throw new InvalidRequestException("This command takes no parameters.");
        }
    }

    protected abstract Response ExecuteCore(Request request);
}
