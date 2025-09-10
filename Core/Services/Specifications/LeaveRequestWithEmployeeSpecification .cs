using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specifications
{
    public class LeaveRWithEmployeeNameSpecification : Specification<Employee>
    {
        public LeaveRWithEmployeeNameSpecification(int id) : base(e => e.Id == id)
        {
            AddInclude(e => e.FirstName);
            AddInclude(e => e.LastName);
        }

        public LeaveRWithEmployeeNameSpecification(SpceParams parameters) : base(
            e => string.IsNullOrEmpty(parameters.EmployeeName) || (e.FirstName + " " + e.LastName).Contains(parameters.EmployeeName)
            &&
            (string.IsNullOrWhiteSpace(parameters.Search) || e.FirstName.ToLower().Contains(parameters.Search.ToLower().Trim()))
            &&
            (string.IsNullOrWhiteSpace(parameters.Search) || e.LastName.ToLower().Contains(parameters.Search.ToLower().Trim()))
            )
        {
            AddInclude(e => e.FirstName);
            AddInclude(e => e.LastName);

            if (parameters.Sort is not null)
            {
                switch (parameters.Sort)
                {
                    case SortingTypes.SalaryAsc:
                        SetOrderBy(p => p.Salary);
                        break;
                    case SortingTypes.SalaryDesc:
                        SetOrderByDescending(p => p.Salary);
                        break;
                    case SortingTypes.NameAsc:
                        SetOrderBy(p => p.FirstName);
                        break;
                    case SortingTypes.NameDesc:
                        SetOrderByDescending(p => p.FirstName);
                        break;
                    default:
                        SetOrderBy(p => p.Id); // Default sorting by Id
                        break;
                }
            }
        }
    }
}
