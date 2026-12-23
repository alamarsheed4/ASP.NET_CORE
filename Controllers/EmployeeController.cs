using Microsoft.AspNetCore.Mvc;

namespace Step1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        public EmployeeController()
        {
            
        }

        //app.MapGet("/FirstRecord", () => "My First Record is - Arsheed Alam!!");
        //https://localhost:5646/api/Employee/FirstRecord
        [HttpGet]
        [Route("EmployeeTestData")]
        public string GetEmployee()
        {
            return "My First Test Record is - Arsheed Alam!!";
        }

        [HttpGet]
        [Route("EmployeeFirstRecord/{customername}")]
        public string GetEmployeeFirstName(string customername)
        {
            return $"My First Test Record customer name is - {customername}!!";
        }

        [HttpGet]
        [Route("GetEmployeeList")]
        public List<Employee> GetEmployeesList()
        {
            return new List<Employee>
            {
                 new Employee {Id = 1, Name = "Robert", Email = "robert@gmail.com", Location = "Bangalore", Salary = 3432323},
                 new Employee {Id = 2, Name = "Sammy", Email = "sammy@gmail.com", Location = "Hyderabad", Salary = 4533334},
 
            };
        }

        //route  - parameter - name - Arsheed
        [HttpGet]
        [Route("GetEmployeeByName/{name}")]
        public List<Employee> GetEmployeeByName( string name)
        {
            var employees = EmployeeData();

           return employees.Where(x => x.Name == name).ToList();
        }

    
        public List<Employee> EmployeeData()
        {
            return new List<Employee>
            {
                 new Employee {Id = 1, Name = "Robert", Email = "robert@gmail.com", Location = "Bangalore", Salary = 3432323},
                 new Employee {Id = 2, Name = "Sammy", Email = "sammy@gmail.com", Location = "Hyderabad", Salary = 4533334},
 
            };
        }

        



        
    }
}
