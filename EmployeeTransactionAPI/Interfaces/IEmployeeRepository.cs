using EmployeeTransactionAPI.Models;

namespace EmployeeTransactionAPI.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddAsync(Employee employee);
        Task<IEnumerable<Employee>> GetAllAsync(int pageNumber, int pageSize, string search);
        Task<Employee> GetByIdAsync(Guid id);
        Task<Employee> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(Guid id);
    }
}
