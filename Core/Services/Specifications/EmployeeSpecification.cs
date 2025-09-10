using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specifications
{
    public class EmployeeSpecification : Specification<Employee>
    {
        public EmployeeSpecification(SpceParams parameters) : base(
            E => string.IsNullOrEmpty(parameters.Search) || E.FirstName.ToLower().Contains(parameters.Search)
            )
        {

            if (parameters.Sort is not null)
            {
                switch (parameters.Sort)
                {
                    case SortingTypes.SalaryAsc:
                        SetOrderBy(e => e.Salary);
                        break;
                    case SortingTypes.SalaryDesc:
                        SetOrderByDescending(e => e.Salary);
                        break;
                    case SortingTypes.NameAsc:
                        SetOrderBy(e => e.FirstName);
                        break;
                    case SortingTypes.NameDesc:
                        SetOrderByDescending(e => e.FirstName);
                        break;
                    default:
                        SetOrderBy(e => e.Id);
                        break;
                }
            }
        }
    }
}
