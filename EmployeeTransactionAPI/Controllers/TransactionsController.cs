using EmployeeTransactionAPI.Interfaces;
using EmployeeTransactionAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTransactionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _repo;

        public TransactionsController(ITransactionRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Transaction transaction)
        {
            var result = await _repo.AddAsync(transaction);
            return Ok(result);
        }

        [HttpGet("{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUser(
            Guid userId,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var result = await _repo.GetByUserId(
                userId,
                pageNumber,
                pageSize);

            return Ok(result);
        }

        [HttpGet("net-balance")]
        [Authorize]
        public async Task<IActionResult> NetBalance()
        {
            var result = await _repo.GetNetBalance();
            return Ok(result);
        }
    }
}