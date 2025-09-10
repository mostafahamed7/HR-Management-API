using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Presistance.Migrations
{
    /// <inheritdoc />
    public partial class SeedEmployeesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "Department", "Email", "FirstName", "HireDate", "JobTitle", "LastName", "Salary", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", "mostafa.hamed@example.com", "Mostafa", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Software Developer", "Hamed", 15000m, null },
                    { 2, new DateTime(2023, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", "omar.ali@example.com", "Omar", new DateTime(2023, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR Specialist", "Ali", 9000m, null },
                    { 3, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finance", "sara.hussein@example.com", "Sara", new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Accountant", "Hussein", 12000m, null },
                    { 4, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", "ahmed.khaled@example.com", "Ahmed", new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "System Admin", "Khaled", 11000m, null },
                    { 5, new DateTime(2023, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marketing", "nour.samir@example.com", "Nour", new DateTime(2023, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marketing Specialist", "Samir", 10000m, null },
                    { 6, new DateTime(2023, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sales", "youssef.mahmoud@example.com", "Youssef", new DateTime(2023, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sales Executive", "Mahmoud", 9500m, null },
                    { 7, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", "mona.ibrahim@example.com", "Mona", new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Recruiter", "Ibrahim", 8500m, null },
                    { 8, new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", "karim.fathy@example.com", "Karim", new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Backend Developer", "Fathy", 14000m, null },
                    { 9, new DateTime(2023, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finance", "hala.adel@example.com", "Hala", new DateTime(2023, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Financial Analyst", "Adel", 12500m, null },
                    { 10, new DateTime(2023, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sales", "tarek.gamal@example.com", "Tarek", new DateTime(2023, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Account Manager", "Gamal", 10500m, null },
                    { 11, new DateTime(2023, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marketing", "laila.mostafa@example.com", "Laila", new DateTime(2023, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Content Creator", "Mostafa", 8000m, null },
                    { 12, new DateTime(2023, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", "hossam.amin@example.com", "Hossam", new DateTime(2023, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Frontend Developer", "Amin", 13500m, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
