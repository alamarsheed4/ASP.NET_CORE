using Microsoft.AspNetCore.Mvc;

namespace Step1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeV2Controller : ControllerBase
    {
        public EmployeeV2Controller()
        {
            
        }

        //Get with http param single value
        [HttpGet]
        [Route("GetEmployeeById")]
        //complete path is api/Employee/GetEmployeeById?id=1
        public Employee GetEmployeeById(int id)
        {
            var employee = new Employee
            {
                Id = id,
                Name = $"Employee{id}",
                Email = $"employee{id}@gmail.com"
            };
            return employee;
        }

        [HttpGet]
        [Route("GetEmployeeByIdQuery")]
        //complete path is api/Employee/GetEmployeeByIdQuery?id=1
        public Employee GetEmployeeByIdQuery([FromQuery] int id)
        {
            //Here you can implement logic to retrieve a specific employee by ID such as fetch
            //it from a database
            //For demonstration purpose we will return a sample employee
            var employee = new Employee
            {
                Id = id,
                Name = $"Employee{id}",
                Email = $"employee{id}@gmail.com"
            };

            return employee;
        }

        [HttpGet]
        [Route("GetEmployeeByIdHeader")]
        //complete path is api/Employee/GetEmployeeByIdHeader?id=1
        public dynamic GetEmployeeByIdHeader([FromHeader] string auth)
        {
            //Here you can implement logic to retrieve a specific employee by ID such as fetch
            //it from a database
            //For demonstration purpose we will return a sample employee
            var annoynomousUser = new 
            {
                Id = 1,
                Name = "Annoynomous",
                token = auth
            };

            return annoynomousUser;
        }

        [HttpGet]
        [Route("GetEmployeeByIdBody")]
        //complete path is api/Employee/GetEmployeeByIdHeader?id=1
        public dynamic GetEmployeeByIdBody([FromBody] string auth)
        {
            //Here you can implement logic to retrieve a specific employee by ID such as fetch
            //it from a database
            //For demonstration purpose we will return a sample employee
            var annoynomousUser = new
            {
                Id = 1,
                Name = "Annoynomous",
                token = auth
            };

            return annoynomousUser;
        }

        [HttpGet]
        [Route("GetEmployeeByBody")]
        //complete path is api/Employee/GetEmployeeByIdHeader?id=1
        public dynamic GetEmployeeByBody([FromBody] Employee auth)
        {
            //Here you can implement logic to retrieve a specific employee by ID such as fetch
            //it from a database
            //For demonstration purpose we will return a sample employee
            var annoynomousUser = new
            {
                Id = 1,
                Name = "Annoynomous",
                token = auth
            };

            return annoynomousUser;
        }






        public List<Employee> EmployeeData()
        {
            return new List<Employee>
            {
                 new Employee {Id = 1, Name = "Danish", Email = "danish@gmail.com", Location = "Bangalore", Salary = 3432323},
                 new Employee {Id = 2, Name = "Manpreet", Email = "manpreet@gmail.com", Location = "Hyderabad", Salary = 4533334},
                 new Employee {Id = 3, Name = "Rohan", Email = "rohan@gmail.com", Location = "Delhi", Salary = 5343564},
                // new Employee {Id = 4, Name = "John", Email = "john1@gmail.com", Location = "Mumbai", Salary = 5343564},
            };
        }

        



        
    }
}
