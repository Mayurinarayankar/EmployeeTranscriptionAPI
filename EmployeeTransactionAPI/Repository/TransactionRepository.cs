using EmployeeTransactionAPI.Data;
using EmployeeTransactionAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using EmployeeTransactionAPI.Models;
using EmployeeTransactionAPI.Models;

namespace EmployeeTransactionAPI.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Transaction> AddAsync(Transaction transaction)
        {
            var employee = await _context.Employees
                .FindAsync(transaction.UserId);

            if (employee == null)
                throw new Exception("Employee not found");

            if (transaction.Amount <= 0)
                throw new Exception("Amount must be > 0");

            if (transaction.Type == "Debit")
            {
                var balance = await GetBalance(transaction.UserId);

                if (transaction.Amount > balance)
                    throw new Exception("Insufficient balance");
            }

            transaction.Id = Guid.NewGuid();

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        private async Task<decimal> GetBalance(Guid userId)
        {
            var credit = await _context.Transactions
                .Where(x => x.UserId == userId && x.Type == "Credit")
                .SumAsync(x => (decimal?)x.Amount) ?? 0;

            var debit = await _context.Transactions
                .Where(x => x.UserId == userId && x.Type == "Debit")
                .SumAsync(x => (decimal?)x.Amount) ?? 0;

            return credit - debit;
        }

        public async Task<IEnumerable<Transaction>> GetByUserId(
            Guid userId,
            int pageNumber,
            int pageSize)
        {
            return await _context.Transactions
                .Where(x => x.UserId == userId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetNetBalance()
        {
            var result = await _context.Transactions
                .GroupBy(t => t.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    Balance =
                        g.Where(x => x.Type == "Credit").Sum(x => x.Amount)
                        -
                        g.Where(x => x.Type == "Debit").Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Balance)
                .ToListAsync();

            return result;
        }

     
    }
}