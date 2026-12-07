using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.DAL.Factory;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// DAO factory over in-memory sources; records cache invalidations.
/// </summary>
internal sealed class InMemoryDaoFactory : IDaoFactory
{
    private readonly Dictionary<Type, IProductDao<PrintedProduct>> daos = [];

    public InMemoryDaoFactory(
        IEnumerable<Book>? books = null,
        IEnumerable<Magazine>? magazines = null,
        IEnumerable<Newspaper>? newspapers = null)
    {
        Books = new InMemorySource<Book>(books ?? TestProducts.Books());
        Magazines = new InMemorySource<Magazine>(magazines ?? TestProducts.Magazines());
        Newspapers = new InMemorySource<Newspaper>(newspapers ?? TestProducts.Newspapers());

        daos[typeof(Book)] = new ProductDao<Book>(Books);
        daos[typeof(Magazine)] = new ProductDao<Magazine>(Magazines);
        daos[typeof(Newspaper)] = new ProductDao<Newspaper>(Newspapers);
    }

    public InMemorySource<Book> Books { get; }

    public InMemorySource<Magazine> Magazines { get; }

    public InMemorySource<Newspaper> Newspapers { get; }

    public int InvalidationCount { get; private set; }

    public IProductDao<T> GetDao<T>()
        where T : PrintedProduct =>
        daos.TryGetValue(typeof(T), out var dao)
            ? (IProductDao<T>)dao
            : throw new DaoException($"No DAO for {typeof(T).Name}.");

    public IReadOnlyList<IProductDao<PrintedProduct>> GetAllDaos() => daos.Values.ToList();

    public void InvalidateCaches() => InvalidationCount++;
}
