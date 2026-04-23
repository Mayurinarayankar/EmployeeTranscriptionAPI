
using EmployeeTransactionAPI.Models;

namespace EmployeeTransactionAPI.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Transaction> AddAsync(Transaction transaction);
        Task<IEnumerable<Transaction>> GetByUserId(Guid userId, int pageNumber, int pageSize);
        Task<IEnumerable<object>> GetNetBalance();
    }
}
