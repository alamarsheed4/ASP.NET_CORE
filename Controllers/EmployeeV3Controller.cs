using Microsoft.AspNetCore.Mvc;

namespace Step1.ControllerHTTPVerbs
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeV3Controller : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Danish", Email = "danish@gmail.com", Location = "Bangalore", Salary = 3432323 },
            new Employee { Id = 2, Name = "Manpreet", Email = "manpreet@gmail.com", Location = "Hyderabad", Salary = 4533334 },
            new Employee { Id = 3, Name = "Rohan", Email = "rohan@gmail.com", Location = "Delhi", Salary = 5343564 },
            new Employee { Id = 4, Name = "John", Email = "john1@gmail.com", Location = "Mumbai", Salary = 5343564 },
        };
        public EmployeeV3Controller()
        {

        }

        [HttpGet]
        [Route("GetEmployeeDetails")]
        public List<Employee> getAllDetails()
        {
            return employees;
        }

        [HttpGet]
        [Route("GetEmployeeById/{id}")]
        public Employee? GetEmployeeById([FromRoute] int id)
        {
            // just assuming in case of employee data Not Data

            var x = employees.First(e => e.Id == id); //data not found give invalid exceptions
            var y = employees.FirstOrDefault(e => e.Id == id); //return null if no data

            return employees.FirstOrDefault(e=>e.Id == id);

        }
     
        [HttpGet("GetEmployeesFromHeader")]
        public List<Employee> GetEmployeesFromHeader([FromHeader] int id)
        {
            var x = employees.Where(e => e.Id == id);
            return x.ToList();
        }

        [HttpGet("SearchEmployees")]
        public List<Employee> SearchEmployeeByName([FromQuery] string name)
        {
            var x = employees.Where(e => e.Name == name);
            return x.ToList();
        }

        [HttpPost("CreateEmployee")]
        public Employee CreateEmployee([FromBody] Employee employee)
        {
            employee.Id = employees.Count == 0 ? 1 : employees.Max(e => e.Id )+ 1;

            employees.Add(employee);

            return employee;
        }

        [HttpPut("UpdateEmployee/{id}")]
        public Employee? UpdateEmployee([FromQuery] int id, [FromBody] Employee employee)
        {
            Employee? existingEmployee = employees.FirstOrDefault(e => employee.Id == id);

            if(existingEmployee == null)
            {
                return null;
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            return existingEmployee;
        }

        [HttpPatch("PatchEmployee/{id}")]
        public Employee? PatchEmployee([FromBody] EmployeePatch changes, [FromRoute] int id)
        {
            Employee? existingEmployee = employees.FirstOrDefault(e => e.Id == id);

            if (existingEmployee == null)
            {
                return null;
            }

            if(changes.Name != null)
            {
                existingEmployee.Name = changes.Name;

            }
            if (changes.Email != null)
            {
                existingEmployee.Email = changes.Email;

            }
            return existingEmployee;
        }


        public class Employee
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? Email { get; set; }
            public int? Salary { get; set; }
            public string? Location { get; set; }


        }

        [HttpDelete("DeleteEmployee/{id}")]
        public bool DeleteEmployee([FromRoute] int id)
        {
            Employee? existionEmployee = employees.FirstOrDefault(e => e.Id == id);

            if(existionEmployee == null)
            {
                return false;
            }

            employees.Remove(existionEmployee);
            return true;

        }


        public class EmployeePatch
        {
            public string? Name { get; set; }
            public string? Email { get; set; }
        }

    }
}
