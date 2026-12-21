using System.Linq.Expressions;

namespace Application.Dukkan.Specifications;

public abstract class BaseSpecification<T>
    : ISpecification<T> where T : class
{
    private readonly List<Expression<Func<T, object>>> _includes = new();

    public Expression<Func<T, bool>>? Criteria { get; protected set; }

    public IReadOnlyList<Expression<Func<T, object>>> Includes => _includes;

    public Func<IQueryable<T>, IOrderedQueryable<T>>? OrderBy { get; private set; }

    public int Skip { get; private set; }

    public int? Take { get; private set; }

    protected void AddInclude(
        Expression<Func<T, object>> include)
    {
        _includes.Add(include);
    }

    protected void ApplyOrderBy(
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy)
    {
        OrderBy = orderBy;
    }

    protected void ApplyPaging(int skip, int take)
    {
        if (skip < 0 || take <= 0)
            throw new ArgumentOutOfRangeException();

        Skip = skip;
        Take = take;
    }
}