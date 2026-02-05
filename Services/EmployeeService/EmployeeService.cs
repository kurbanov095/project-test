using Microsoft.EntityFrameworkCore;
using TestProject.DBContext;
using TestProject.Models;

namespace TestProject.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext db;

    public EmployeeService(AppDbContext db)
    {
        this.db = db;
    }

    private async Task<bool> UserHasRoleAsync(int userId, string roleName)
    {
        var user = await db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        return user != null && user.Role.Name == roleName;
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee, int userId)
    {
        if (!await UserHasRoleAsync(userId, "Creator"))
            throw new UnauthorizedAccessException("User cannot create employees");

        db.Employees.Add(employee);
        await db.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee> UpdateEmployeeAsync(Employee employee, int userId)
    {
        if (!await UserHasRoleAsync(userId, "Editor"))
            throw new UnauthorizedAccessException("User cannot edit employees");

        var existing = await db.Employees.FindAsync(employee.Id);
        if (existing == null)
            throw new KeyNotFoundException("Employee not found");

        existing.Name = employee.Name;
        await db.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteEmployeeAsync(int employeeId, int userId)
    {
        if (!await UserHasRoleAsync(userId, "Deleter"))
            throw new UnauthorizedAccessException("User cannot delete employees");

        var employee = await db.Employees.FindAsync(employeeId);
        if (employee == null)
            throw new KeyNotFoundException("Employee not found");

        db.Employees.Remove(employee);
        await db.SaveChangesAsync();
    }

    public async Task<List<Employee>> GetAllEmployeesAsync(int userId)
    {
        if (!await UserHasRoleAsync(userId, "Editor") &&
            !await UserHasRoleAsync(userId, "Creator"))
            throw new UnauthorizedAccessException("User cannot view employees");

        return await db.Employees.ToListAsync();
    }
}