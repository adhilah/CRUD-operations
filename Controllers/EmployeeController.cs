
using EmployeeApi.Models;
using EmployeeApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {

        //Get All Employees

        [HttpGet]
        public IEnumerable<Employee> GetEmployees()
        {
            return EmployeeRepository.Employees;
        }

        //Get element by id
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployee(int id)
        {
            var emp = EmployeeRepository.Employees.FirstOrDefault(p => p.Id == id);
            if (emp == null)
                return NotFound();
            return emp;
        }

        //Add a new employee
        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            emp.Id = EmployeeRepository.Employees.Max(x => x.Id) + 1;
            EmployeeRepository.Employees.Add(emp);
            return Ok(emp);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee updatedEmp)
        {
            var emp = EmployeeRepository.Employees.FirstOrDefault(x => x.Id == id);
            if (emp == null)
                return NotFound();
            emp.Name = updatedEmp.Name;
            emp.Post = updatedEmp.Post;
            emp.Age = updatedEmp.Age;
            emp.Salary = updatedEmp.Salary;

            return Ok(emp);
        }

        //delete employee
        [HttpDelete]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = EmployeeRepository.Employees.FirstOrDefault(x => x.Id == id);
            if (emp == null)
                return NotFound();
            EmployeeRepository.Employees.Remove(emp);
            return Ok("Employee Deleted successfully");
        }
    }
}