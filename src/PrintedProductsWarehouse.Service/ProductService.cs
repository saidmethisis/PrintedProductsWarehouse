using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.DAL.Factory;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;
using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Service.Mapping;
using PrintedProductsWarehouse.Service.Models;
using PrintedProductsWarehouse.Service.Sorting;

namespace PrintedProductsWarehouse.Service;

public sealed class ProductService : IProductService
{
    public const int DefaultLowStockThreshold = 5;

    private readonly IDaoFactory daoFactory;
    private readonly int lowStockThreshold;

    public ProductService(IDaoFactory daoFactory, int lowStockThreshold = DefaultLowStockThreshold)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(lowStockThreshold);

        this.daoFactory = daoFactory ?? throw new ArgumentNullException(nameof(daoFactory));
        this.lowStockThreshold = lowStockThreshold;
    }

    public IReadOnlyList<ProductDto> GetAll(SortOptions sort)
    {
        ArgumentNullException.ThrowIfNull(sort);
        return ToDtos(LoadAll(), sort);
    }

    public IReadOnlyList<ProductDto> Search(SearchCriteria criteria, SortOptions sort)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(sort);

        Validate(criteria);
        var predicate = BuildPredicate(criteria);

        var found = Query(daos => daos.SelectMany(dao => dao.Find(predicate)));
        return ToDtos(found, sort);
    }

    public ProductDto? GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ValidationException("Product ID must not be empty.");
        }

        var predicate = new IdPredicate(id);
        var found = Query(daos => daos.SelectMany(dao => dao.Find(predicate)));

        return found.Count == 0 ? null : ProductMapper.ToDto(found[0]);
    }

    public InventorySummaryDto GetSummary()
    {
        var products = LoadAll();

        var byType = products
            .GroupBy(p => p.Type)
            .OrderBy(g => g.Key)
            .Select(g => new TypeSummaryDto(g.Key.ToString(), g.Count(), g.Sum(p => p.Quantity), g.Sum(p => p.StockValue)))
            .ToList();

        return new InventorySummaryDto(
            TotalTitles: products.Count,
            TotalUnits: products.Sum(p => p.Quantity),
            TotalValue: products.Sum(p => p.StockValue),
            OutOfStockCount: products.Count(p => !p.IsInStock),
            LowStockCount: products.Count(p => p.IsInStock && p.Quantity <= lowStockThreshold),
            LowStockThreshold: lowStockThreshold,
            ByType: byType);
    }

    public int Reload()
    {
        daoFactory.InvalidateCaches();
        return LoadAll().Count;
    }

    private static void Validate(SearchCriteria criteria)
    {
        RequireNotBlankIfSet(criteria.Id, "ID");
        RequireNotBlankIfSet(criteria.Title, "Title");
        RequireNotBlankIfSet(criteria.Author, "Author");
        RequireNotBlankIfSet(criteria.Publisher, "Publisher");

        if (criteria.Price is { Min: < 0 })
        {
            throw new ValidationException("Price cannot be negative.");
        }

        if (criteria.Quantity is { Min: < 0 })
        {
            throw new ValidationException("Quantity cannot be negative.");
        }

        if (criteria.Author is not null && criteria.Type is { } type && type != ProductType.Book)
        {
            throw new ValidationException($"Only books have an author, but the search is limited to {type}.");
        }
    }

    private static void RequireNotBlankIfSet(string? value, string name)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{name} filter must not be empty.");
        }
    }

    private static IPredicate<PrintedProduct> BuildPredicate(SearchCriteria criteria)
    {
        var predicates = new List<IPredicate<PrintedProduct>>();

        if (criteria.Id is not null)
        {
            predicates.Add(new IdPredicate(criteria.Id));
        }

        if (criteria.Title is not null)
        {
            predicates.Add(new TitleContainsPredicate(criteria.Title));
        }

        if (criteria.Author is not null)
        {
            predicates.Add(new AuthorContainsPredicate(criteria.Author));
        }

        if (criteria.Publisher is not null)
        {
            predicates.Add(new PublisherContainsPredicate(criteria.Publisher));
        }

        if (criteria.Type is { } type)
        {
            predicates.Add(new TypePredicate(type));
        }

        if (criteria.Category is { } category)
        {
            predicates.Add(new CategoryPredicate(category));
        }

        if (criteria.Price is not null)
        {
            predicates.Add(new PriceRangePredicate(criteria.Price));
        }

        if (criteria.Quantity is not null)
        {
            predicates.Add(new QuantityRangePredicate(criteria.Quantity));
        }

        if (criteria.Year is not null)
        {
            predicates.Add(new YearRangePredicate(criteria.Year));
        }

        if (criteria.InStock is { } inStock)
        {
            IPredicate<PrintedProduct> stock = new InStockPredicate();
            predicates.Add(inStock ? stock : stock.Not());
        }

        return new AndPredicate<PrintedProduct>(predicates);
    }

    private static IReadOnlyList<ProductDto> ToDtos(IEnumerable<PrintedProduct> products, SortOptions sort) =>
        ProductSorter.Sort(products, sort).Select(ProductMapper.ToDto).ToList();

    private IReadOnlyList<PrintedProduct> LoadAll() =>
        Query(daos => daos.SelectMany(dao => dao.FindAll()));

    private IReadOnlyList<PrintedProduct> Query(
        Func<IReadOnlyList<IProductDao<PrintedProduct>>, IEnumerable<PrintedProduct>> query)
    {
        try
        {
            var products = query(daoFactory.GetAllDaos()).ToList();
            EnsureUniqueIds(products);
            return products;
        }
        catch (DaoException ex)
        {
            throw new ServiceException($"Cannot read the inventory: {ex.Message}", ex);
        }
    }

    private static void EnsureUniqueIds(IEnumerable<PrintedProduct> products)
    {
        var duplicate = products
            .GroupBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicate is not null)
        {
            throw new ServiceException($"Product ID '{duplicate.Key}' is used by more than one product.");
        }
    }
}
