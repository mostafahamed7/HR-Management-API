# 🏢 HR Management System API

A Human Resource Management System (HRMS) built with **ASP.NET Core** using **Onion Architecture**, **Specification Pattern**, and **Unit of Work**.  
This project provides modular services for **Employees, Leave Requests, Attendance, Payroll**, and **Authentication with Roles (Admin, HR, Employee)**.

---

## 🚀 Features
- 👤 **Employee Management** (CRUD, Search, Sort, Pagination)
- 📝 **Leave Requests** (Submit, Approve, Reject with Role-based Access)
- ⏰ **Attendance Tracking** (Clock-In, Clock-Out)
- 💵 **Payroll** (Base Salary, Bonuses, Deductions, Net Salary Calculation)
- 🔑 **Authentication & Authorization** (JWT, ASP.NET Identity, Role-based)
- 🧩 **Specification Pattern** for flexible filtering, sorting, and includes
- 🗄️ **Unit of Work + Generic Repository**
- 🌐 **Swagger UI** for API documentation
- ⚡ **Global Error Handling & Unified API Responses**

---

## 🏗️ Architecture
The solution follows **Onion Architecture**:

- **Core Layer** → Domain, Services, Services.Abstraction, Base Classes, Entities, Contracts
- **Application Layer**
- **Infrastructure Layer** → EF Core DbContexts, Repositories, Identity, Unit of Work
- **Shared Layer** → DTOs

---

## 🛠️ Technologies
- **.NET 8 / ASP.NET Core Web API**
- **Entity Framework Core**
- **ASP.NET Identity + JWT**
- **AutoMapper**
- **Specification Pattern**
- **SQL Server**
- **Swagger / OpenAPI**

---


## 📖 API Endpoints (Examples)

### Authentication
- `POST /api/auth/register` → Register new user  
- `POST /api/auth/login` → Login and receive JWT  
- `GET /api/auth/check-email` → Check if email exists  

### Employees
- `GET /api/employees` → Get all employees (with search, sort, pagination)  
- `POST /api/employees` → Add employee (HR/Admin only)  
- `PUT /api/employees/{id}` → Update employee (HR/Admin only)  
- `DELETE /api/employees/{id}` → Delete employee (HR/Admin only)  

### Leave Requests
- `POST /api/leaverequests` → Submit leave request (Employee only)  
- `PUT /api/leaverequests/{id}/approve` → Approve request (HR/Admin only)  
- `PUT /api/leaverequests/{id}/reject` → Reject request (HR/Admin only)  

### Attendance
- `POST /api/attendance/{employeeId}/clockin` → Clock-In (Employee only)  
- `POST /api/attendance/{employeeId}/clockout` → Clock-Out (Employee only)  

### Payroll
- `GET /api/payrolls` → Get all payrolls (HR/Admin only)  
- `POST /api/payrolls` → Generate payroll (HR/Admin only)  

---

## ⚡ Fun Fact
_"Great HR systems are not just about managing data — they are about empowering people and enabling organizations to grow."_ 🚀

---