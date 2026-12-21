using Application.Dukkan.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Specifications;

public static class SpecificationEvaluator<T>
    where T : class
{
    public static IQueryable<T> GetQuery(
        IQueryable<T> query,
        ISpecification<T> specification,
        bool forCount = false)
    {
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        if (forCount)
        {
            return query;
        }

        foreach (var include in specification.Includes)
        {
            query = query.Include(include);
        }

        if (specification.OrderBy != null)
        {
            query = specification.OrderBy(query);
        }

        if (specification.Take.HasValue)
        {
            query = query
                .Skip(specification.Skip)
                .Take(specification.Take.Value);
        }

        return query;
    }
}