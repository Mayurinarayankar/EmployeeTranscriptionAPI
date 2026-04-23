using EmployeeTransactionAPI.Data;
using EmployeeTransactionAPI.Models;
using EmployeeTransactionAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTransactionAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwt;

        public AuthController(AppDbContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            var user = _context.Users
                .FirstOrDefault(x =>
                    x.Username == login.Username &&
                    x.Password == login.Password);

            if (user == null)
              return Unauthorized();

            var token = _jwt.GenerateToken(user);

            return Ok(token);
        }
    }
}