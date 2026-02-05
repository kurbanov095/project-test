using TestProject.Models;

namespace TestProject.Services;

public interface IEmployeeService
{
    Task<Employee> CreateEmployeeAsync(Employee employee, int userId);
    Task<Employee> UpdateEmployeeAsync(Employee employee, int userId);
    Task DeleteEmployeeAsync(int employeeId, int userId);
    Task<List<Employee>> GetAllEmployeesAsync(int userId);
}