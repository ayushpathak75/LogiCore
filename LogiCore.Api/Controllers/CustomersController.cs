using Microsoft.AspNetCore.Mvc;
using LogiCore.Api.Data;
using LogiCore.Api.Models;

namespace LogiCore.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly LogiCoreDbContext _context;

        public CustomersController(LogiCoreDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Customers.ToList());
        }
        [HttpGet]
        public IActionResult testAPI()
        {
            return Ok("API is working");
        }
    }
}
