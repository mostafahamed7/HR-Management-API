using System.Linq.Expressions;

namespace Domain
{
    public class Specification<T> where T : class
    {
        public Expression<Func<T, bool>> Criteria { get; private set; } // .Where(P => P.Id)
        public List<Expression<Func<T, object>>> InCludes { get; private set; } = new();
        public Expression<Func<T, object>>? OrderBy { get; private set; } // .OrderBy(P => P.Id)
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagingted { get; set; }

        protected Specification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }
        protected Specification()
        {

        }


        protected void AddInclude(Expression<Func<T, object>> expression)
        {
            InCludes.Add(expression);
        }
        protected void SetOrderBy(Expression<Func<T, object>> orderExpression)
        {
            OrderBy = orderExpression;
        }
        protected void SetOrderByDescending(Expression<Func<T, object>> orderExpression)
        {
            OrderByDescending = orderExpression;
        }

        protected void ApplyPaginated(int pageSize, int pageIndex)
        {
            IsPagingted = true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }
    }
}
