using PIM.Models.Catalog.Products;
using Regira.Entities.EFcore.Extensions;
using Regira.Entities.QueryBuilders.Abstractions;

namespace PIM.Services.Entities.Catalog.Products;

public class ProductSortingQueryBuilder : ISortedQueryBuilder<Product, int, ProductSortBy>
{
    public IQueryable<Product> SortBy(IQueryable<Product> query, ProductSortBy? sortBy = null)
    {
        return sortBy switch
        {
            ProductSortBy.Id => query.OrderOrThenBy(x => x.Id),
            ProductSortBy.IdDesc => query.OrderOrThenByDescending(x => x.Id),
            ProductSortBy.Title => query.OrderOrThenBy(x => x.Title),
            ProductSortBy.TitleDesc => query.OrderOrThenByDescending(x => x.Title),
            _ => query.OrderOrThenBy(x => x.Title)
        };
    }
}
