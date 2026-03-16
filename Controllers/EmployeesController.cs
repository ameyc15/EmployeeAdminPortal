using EmployeeAdminPortal.Data;
using Microsoft.AspNetCore.Mvc;
using EmployeeAdminPortal.DTO;
using EmployeeAdminPortal.Models;


namespace EmployeeAdminPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _dbcontext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            _dbcontext = dbContext;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees = _dbcontext.Employees.ToList();
            return Ok(allEmployees);
        }
        [HttpPost]
        public IActionResult AddEmployee([FromForm] AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employee()
            {
                EmployeeName = addEmployeeDto.EmployeeName,
                EmployeeEmail = addEmployeeDto.EmployeeEmail,
                EmployeePhone = addEmployeeDto.EmployeePhone,
                EmployeeSalary = addEmployeeDto.EmployeeSalary

            };
            _dbcontext.Employees.Add(employeeEntity);
            _dbcontext.SaveChanges();
            return Ok(employeeEntity);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = _dbcontext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }
    }
}


