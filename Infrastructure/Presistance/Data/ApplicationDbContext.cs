using System.Reflection;
using Domain.Entities;
using Domain.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace Presistance.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Employee>().HasData(

                #region Employee Seed
                new Employee { Id = 1, FirstName = "Mostafa", LastName = "Hamed", Email = "mostafa.hamed@example.com", Department = "IT", JobTitle = "Software Developer", Salary = 15000m, HireDate = new DateTime(2023, 01, 01), CreatedAt = new DateTime(2023, 01, 01) },
                new Employee { Id = 2, FirstName = "Omar", LastName = "Ali", Email = "omar.ali@example.com", Department = "HR", JobTitle = "HR Specialist", Salary = 9000m, HireDate = new DateTime(2023, 02, 15), CreatedAt = new DateTime(2023, 02, 15) },
                new Employee { Id = 3, FirstName = "Sara", LastName = "Hussein", Email = "sara.hussein@example.com", Department = "Finance", JobTitle = "Accountant", Salary = 12000m, HireDate = new DateTime(2023, 03, 10), CreatedAt = new DateTime(2023, 03, 10) },
                new Employee { Id = 4, FirstName = "Ahmed", LastName = "Khaled", Email = "ahmed.khaled@example.com", Department = "IT", JobTitle = "System Admin", Salary = 11000m, HireDate = new DateTime(2023, 04, 05), CreatedAt = new DateTime(2023, 04, 05) },
                new Employee { Id = 5, FirstName = "Nour", LastName = "Samir", Email = "nour.samir@example.com", Department = "Marketing", JobTitle = "Marketing Specialist", Salary = 10000m, HireDate = new DateTime(2023, 05, 12), CreatedAt = new DateTime(2023, 05, 12) },
                new Employee { Id = 6, FirstName = "Youssef", LastName = "Mahmoud", Email = "youssef.mahmoud@example.com", Department = "Sales", JobTitle = "Sales Executive", Salary = 9500m, HireDate = new DateTime(2023, 06, 18), CreatedAt = new DateTime(2023, 06, 18) },
                new Employee { Id = 7, FirstName = "Mona", LastName = "Ibrahim", Email = "mona.ibrahim@example.com", Department = "HR", JobTitle = "Recruiter", Salary = 8500m, HireDate = new DateTime(2023, 07, 01), CreatedAt = new DateTime(2023, 07, 01) },
                new Employee { Id = 8, FirstName = "Karim", LastName = "Fathy", Email = "karim.fathy@example.com", Department = "IT", JobTitle = "Backend Developer", Salary = 14000m, HireDate = new DateTime(2023, 08, 20), CreatedAt = new DateTime(2023, 08, 20) },
                new Employee { Id = 9, FirstName = "Hala", LastName = "Adel", Email = "hala.adel@example.com", Department = "Finance", JobTitle = "Financial Analyst", Salary = 12500m, HireDate = new DateTime(2023, 09, 25), CreatedAt = new DateTime(2023, 09, 25) },
                new Employee { Id = 10, FirstName = "Tarek", LastName = "Gamal", Email = "tarek.gamal@example.com", Department = "Sales", JobTitle = "Account Manager", Salary = 10500m, HireDate = new DateTime(2023, 10, 15), CreatedAt = new DateTime(2023, 10, 15) },
                new Employee { Id = 11, FirstName = "Laila", LastName = "Mostafa", Email = "laila.mostafa@example.com", Department = "Marketing", JobTitle = "Content Creator", Salary = 8000m, HireDate = new DateTime(2023, 11, 05), CreatedAt = new DateTime(2023, 11, 05) },
                new Employee { Id = 12, FirstName = "Hossam", LastName = "Amin", Email = "hossam.amin@example.com", Department = "IT", JobTitle = "Frontend Developer", Salary = 13500m, HireDate = new DateTime(2023, 12, 10), CreatedAt = new DateTime(2023, 12, 10) }
            #endregion

            );
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
    }
}
