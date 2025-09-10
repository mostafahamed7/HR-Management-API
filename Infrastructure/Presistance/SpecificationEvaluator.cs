using Domain;
using Microsoft.EntityFrameworkCore;

namespace Presistance
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<T> GetQuery<T>(IQueryable<T> inputQuery, Specification<T> specification) where T : class
        {
            var query = inputQuery;
            if (specification.Criteria != null)

                query = query.Where(specification.Criteria);
            query = specification.InCludes
                            .Aggregate(query, (current, include) => current.Include(include));

            if (specification.OrderBy != null)
                query = query.OrderBy(specification.OrderBy);
            else if (specification.OrderByDescending != null)
                query = query.OrderByDescending(specification.OrderByDescending);

            if (specification.IsPagingted)
            {
                query = query.Skip(specification.Skip).Take(specification.Take);
            }

            return query;


        }
    }
}
