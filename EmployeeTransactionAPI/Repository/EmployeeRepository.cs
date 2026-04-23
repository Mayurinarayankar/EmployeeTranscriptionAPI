using EmployeeTransactionAPI.Data;
using EmployeeTransactionAPI.Interfaces;
using EmployeeTransactionAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTransactionAPI.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
            employee.Id = Guid.NewGuid();

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var emp = await _context.Employees.FindAsync(id);

            if (emp == null) return false;

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync(int pageNumber, int pageSize, string search)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.Department.Contains(search));
            }

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(Guid id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return employee;
        }
    }
}