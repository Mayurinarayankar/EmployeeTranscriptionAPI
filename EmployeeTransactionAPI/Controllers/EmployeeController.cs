using EmployeeTransactionAPI.Interfaces;
using EmployeeTransactionAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTransactionAPI.Controllers
{

        [Route("api/[controller]")]
        [ApiController]
        public class EmployeesController : ControllerBase
        {
            private readonly IEmployeeRepository _repo;

            public EmployeesController(IEmployeeRepository repo)
            {
                _repo = repo;
            }

            [HttpPost]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Add(Employee employee)
            {
                var result = await _repo.AddAsync(employee);
                return Ok(result);
            }

            [HttpGet]
            [Authorize]
            public async Task<IActionResult> GetAll(
                int pageNumber = 1,
                int pageSize = 10,
                string search = "")
            {
                var result = await _repo.GetAllAsync(pageNumber, pageSize, search);
                return Ok(result);
            }

            [HttpGet("{id}")]
            [Authorize]
            public async Task<IActionResult> Get(Guid id)
            {
                var result = await _repo.GetByIdAsync(id);
                return Ok(result);
            }

            [HttpPut("{id}")]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Update(Guid id, Employee employee)
            {
                employee.Id = id;
                var result = await _repo.UpdateAsync(employee);

                return Ok(result);
            }

            [HttpDelete("{id}")]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Delete(Guid id)
            {
                var result = await _repo.DeleteAsync(id);

                return Ok(result);
            }
        }
    
}
