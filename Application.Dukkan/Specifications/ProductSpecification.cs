using Application.Dukkan.Common;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Specifications;

public class ProductSpecification
    : BaseSpecification<Products>
{
    public ProductSpecification(PaginationParams p)
    {
        var search = p.Search;

        if (!string.IsNullOrWhiteSpace(search))
        {
            Criteria = product =>
                product.Name.Contains(search);
        }

        AddInclude(product => product.Category!);

        ApplyOrderBy(query => query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id));

        var offset = ((long)p.PageNumber - 1) * p.PageSize;

        ApplyPaging(
            (int)Math.Min(offset, int.MaxValue),
            p.PageSize);
    }
}