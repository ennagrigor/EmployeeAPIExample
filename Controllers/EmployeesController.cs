using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.Models;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        // GET: api/employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return employee;
        }

        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        // POST: api/employees/import
        [HttpPost("import")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = new StreamReader(file.OpenReadStream());
            var employees = new List<Employee>();

            // Very simple CSV parser: FirstName,LastName,Email,Department,Salary
            string? line;
            while ((line = await stream.ReadLineAsync()) != null)
            {
                var parts = line.Split(',');
                if (parts.Length < 5) continue;

                employees.Add(new Employee
                {
                    FirstName = parts[0],
                    LastName = parts[1],
                    Email = parts[2],
                    Department = parts[3],
                    Salary = decimal.TryParse(parts[4], out var salary) ? salary : 0
                });
            }

            _context.Employees.AddRange(employees);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{employees.Count} employees imported." });
        }

        // GET: api/employees/export
        [HttpGet("export")]
        public async Task<IActionResult> Export()
        {
            var employees = await _context.Employees.ToListAsync();

            var csv = "FirstName,LastName,Email,Department,Salary\n" +
                      string.Join("\n", employees.Select(e =>
                          $"{e.FirstName},{e.LastName},{e.Email},{e.Department},{e.Salary}"));

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", "employees.csv");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing is null) return NotFound();

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;
            existing.HireDate = employee.HireDate;
            existing.IsActive = employee.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing is null) return NotFound();

            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
