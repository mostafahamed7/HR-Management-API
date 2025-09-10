using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specifications
{
    public class AttendanceWithEmployeeNameSpecification : Specification<Attendance>
    {
        public AttendanceWithEmployeeNameSpecification(int id) : base(a => a.EmployeeId == id)
        {
            AddInclude(l => l.Employee);
        }

        public AttendanceWithEmployeeNameSpecification(SpceParams parameters) : base(

            )
        {
            AddInclude(l => l.Employee);

            //if (parameters.Sort is not null)
            //{
            //    switch (parameters.Sort)
            //    {
            //        case SortingTypes.SalaryAsc:
            //            SetOrderBy(p => p.);
            //            break;
            //        case SortingTypes.SalaryDesc:
            //            SetOrderByDescending(p => p.Salary);
            //            break;
            //        case SortingTypes.NameAsc:
            //            SetOrderBy(p => p.FirstName);
            //            break;
            //        case SortingTypes.NameDesc:
            //            SetOrderByDescending(p => p.FirstName);
            //            break;
            //        default:
            //            SetOrderBy(p => p.Id); // Default sorting by Id
            //            break;
            //    }
            //}
        }
    }
}
