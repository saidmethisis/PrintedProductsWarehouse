using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Service.Dto;

namespace PrintedProductsWarehouse.Tests.Controller;

[TestFixture]
public class RequestResponseTests
{
    [Test]
    public void Request_NullValues_BecomeEmpty()
    {
        var request = new Request(null, null);

        Assert.Multiple(() =>
        {
            Assert.That(request.Command, Is.Empty);
            Assert.That(request.Parameters, Is.Empty);
            Assert.That(request.IsEmpty, Is.True);
        });
    }

    [Test]
    public void Request_CopiesParameters()
    {
        var parameters = new List<string> { "a" };
        var request = new Request("find", parameters);

        parameters.Add("b");

        Assert.That(request.Parameters, Is.EqualTo(new[] { "a" }));
    }

    [Test]
    public void Response_Error_IsNotSuccessful()
    {
        var response = Response.Error("bad");

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Is.EqualTo("bad"));
            Assert.That(response.Kind, Is.EqualTo(ResponseKind.Message));
            Assert.That(response.IsExit, Is.False);
            Assert.That(response.Products, Is.Empty);
        });
    }

    [Test]
    public void Response_ProductDetails_HoldsOneProduct()
    {
        var product = new ProductDto("BK-1", "Book", "T", "Fiction", "P", 2000, 1m, 1, 1m, []);

        var response = Response.ProductDetails(product);

        Assert.That(response.Products, Is.EqualTo(new[] { product }));
    }

    [Test]
    public void Response_Factories_RejectNull()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => Response.ProductList("m", null!));
            Assert.Throws<ArgumentNullException>(() => Response.ProductDetails(null!));
            Assert.Throws<ArgumentNullException>(() => Response.SummaryOf(null!));
            Assert.Throws<ArgumentNullException>(() => Response.Help("m", null!));
        });
    }

    [Test]
    public void Response_Exit_SetsFlag()
    {
        Assert.That(Response.Exit("bye").IsExit, Is.True);
    }
}
