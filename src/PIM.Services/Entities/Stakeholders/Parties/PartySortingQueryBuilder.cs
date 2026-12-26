using PIM.Models.Stakeholders.Parties;
using Regira.Entities.EFcore.Extensions;
using Regira.Entities.QueryBuilders.Abstractions;

namespace PIM.Services.Entities.Stakeholders.Parties;

public class PartySortingQueryBuilder : ISortedQueryBuilder<Party, int, PartySortBy>
{
    public IQueryable<Party> SortBy(IQueryable<Party> query, PartySortBy? sortBy = null)
    {
        return sortBy switch
        {
            PartySortBy.Id => query.OrderOrThenBy(x => x.Id),
            PartySortBy.IdDesc => query.OrderOrThenByDescending(x => x.Id),
            PartySortBy.Title => query.OrderOrThenBy(x => x.NormalizedTitle),
            PartySortBy.TitleDesc => query.OrderOrThenByDescending(x => x.NormalizedTitle),
            PartySortBy.Created => query.OrderOrThenBy(x => x.Created),
            PartySortBy.CreatedDesc => query.OrderOrThenByDescending(x => x.Created),
            PartySortBy.LastModified => query.OrderOrThenBy(x => x.LastModified),
            PartySortBy.LastModifiedDesc => query.OrderOrThenByDescending(x => x.LastModified),
            _ => query.OrderOrThenBy(x => x.NormalizedTitle)
        };
    }
}
