using Microsoft.AspNetCore.Mvc;

namespace Step1.StatusCodes
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeV4Controller : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Danish", Email = "danish@gmail.com", Location = "Bangalore", Salary = 3432323 },
            new Employee { Id = 2, Name = "Manpreet", Email = "manpreet@gmail.com", Location = "Hyderabad", Salary = 4533334 },
            new Employee { Id = 3, Name = "Rohan", Email = "rohan@gmail.com", Location = "Delhi", Salary = 5343564 },
            new Employee { Id = 4, Name = "John", Email = "john1@gmail.com", Location = "Mumbai", Salary = 5343564 },
        };
        public EmployeeV4Controller()
        {

        }

        [HttpGet("GetAllEmployees")]
        public IActionResult getAllDetails()
        {
            return Ok(employees);
        }

        [HttpGet("GetEmployeesById/{id}")]
        public IActionResult getEmployeeById([FromQuery] int id)
        {
            if (id == 1 || id == 2)
            {
                return Ok("Employee Found");

            }

            return NotFound("Employee Not Found");
        }

        [HttpPost("CreateEmployee")]
        public IActionResult CreateEmployee([FromBody] Employee employee)
        {
            if(employee.Name == "")
            {
                return BadRequest("Name field is required!!"); //400 Bad Request
            }
            else if(employee.Id == 1 || employee.Id == 2)
            {
                return Conflict("Employee Already Exist with this Id"); // 409 Conflict
            }

            employees.Add(employee);

            return Created("", employee);    //201 Created
        }

        [HttpPut]
        [Route("UpdateEmployee/{id}")]
        public IActionResult UpdateEmployee(
          int id, [FromBody] Employee employee)
        {
            if (employee.Name == "")
            {
                return BadRequest("Name is required"); // 400 Bad Request
            }

            if (id != 1 && id != 2)
            {
                return NotFound("Employee not found"); // 404 Not Found
            }

            return Ok("Employee updated successfully"); // 200 OK
        }

        [HttpPatch]
        [Route("PatchEmployee/{id}")]
        public IActionResult PatchEmployee(
        int id, [FromBody] Employee employee)
        {
            if (employee.Name == "")
            {
                return BadRequest("Name is required"); // 400 Bad Request
            }

            if (id != 1 && id != 2)
            {
                return NotFound("Employee not found"); // 404 Not Found
            }

            return Ok("Employee partially updated"); // 200 OK
        }







        [HttpDelete]
        [Route("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            if (id != 1 && id != 2)
            {
                return NotFound("Employee not found"); // 404 Not Found
            }

            //================================

            return NoContent(); // 204 No Content
        }




        [HttpGet]
        [Route("TemporaryEmployeeURL")]
        public IActionResult TemporaryEmployeeURL()
        {
            return Redirect(
                "/api/EmployeeV4/GetAllEmployees"); // 302
        }






        [HttpGet]
        [Route("CheckLogin")]
        public IActionResult CheckLogin(bool isLoggedIn)
        {
            if (isLoggedIn == false)
            {
                return Unauthorized("Please login"); // 401 Unauthorized
            }

            return Ok("Login successful"); // 200 OK
        }















        // redbus     --  Sleeper nonSleeper    -   Driver

        // Sleeper   - creds to get in the bus    -    L1   - seating 

        //                                           -  U1   - sleeping (access denied)
        //                                           



        //creds - cinema hall



        //- cinema   - 150 ruppes


        //   -- 500 rupees 

























        //correct creds - but its 403

        // At which situation i can give deined access ??

        // Give any example real time...



        // Role     -  Admin , Viewer , SuperAdmin , EndUser 

        //   sandipan123
        //   1234567


        // ==========================================
        // 403 Forbidden
        // User does not have permission
        // ==========================================

        [HttpGet]
        [Route("CheckPermission")]
        public IActionResult CheckPermission(bool isAdmin)
        {
            if (isAdmin == false)
            {
                return StatusCode(403, "Access denied"); // 403 Forbidden
            }

            return StatusCode(200, "Access Granted"); // 200 OK
            //return Ok("Access granted"); // 200 OK
        }




        [HttpGet]
        [Route("ServerError")]
        public IActionResult ServerError()
        {
            return StatusCode(500, "Internal Server Error"); // 500
        }



        [HttpGet]
        [Route("ServiceUnavailable")]
        public IActionResult ServiceUnavailable()
        {
            return StatusCode(503, "Service Unavailable"); // 503
        }






    }
}