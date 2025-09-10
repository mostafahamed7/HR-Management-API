using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specifications
{
    public class PayrollWithEmployeeSpecification : Specification<Payroll>
    {
        public PayrollWithEmployeeSpecification(int id) : base(lr => lr.EmployeeId == id)
        {
            AddInclude(l => l.Employee);
        }

        public PayrollWithEmployeeSpecification(SpceParams parameters) : base(
            E => string.IsNullOrEmpty(parameters.Search) || E.Employee.FirstName.ToLower().Contains(parameters.Search)
            )
        {
            AddInclude(l => l.Employee);

            if (parameters.Sort is not null)
            {
                switch (parameters.Sort)
                {
                    case SortingTypes.SalaryAsc:
                        SetOrderBy(p => p.NetSalary);
                        break;
                    case SortingTypes.SalaryDesc:
                        SetOrderByDescending(p => p.NetSalary);
                        break;
                    case SortingTypes.NameAsc:
                        SetOrderBy(p => p.Employee.FirstName);
                        break;
                    case SortingTypes.NameDesc:
                        SetOrderByDescending(p => p.Employee.FirstName);
                        break;
                    default:
                        SetOrderBy(p => p.Id); // Default sorting by Id
                        break;
                }
            }
        }
    }
}
