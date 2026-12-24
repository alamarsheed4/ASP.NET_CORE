//webApplication.CreateBuilder(args).Build().Run(); you can also do that..
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();  // create document

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

//temp


//

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();  //see the Api document
   

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API V1");
    });

    app.MapScalarApiReference();
  
  }


// Map OpenAPI endpoint
//app.MapOpenApi("/openapi/{documentName}.json");


//https://localhost:5040;
app.MapGet("/", () => "Api is Running at Port 5040!!");


//https://localhost:5040/FirstRecord/
app.MapGet("/FirstRecord", () => "My First Record is - Arsheed Alam!!");


// //https://localhost:5040/FirstRecord/Arsheed
// app.MapGet("FirstRecord/{customername}", (string customername)=>
// {
//   return $"My First Customer Name is : {customername}";
// });

//Addition
app.MapGet("/add/{a:int}/{b:int}", (int a, int b)=>
{
  int Total = a + b;
  return $"Total Sum is => {Total}";
}
);
//Multiplication
app.MapGet("/multiply/{a:int}/{b:int}", (int a, int b) =>
{
  int result = a*b;
  return $"The product of {a} and {b} is {result}";
});


//Return html content
app.MapGet("/html", ()=>
{
  var htmlContent = "<html><body><h1>Hello, world</h1></body></html>";
  return Results.Content(htmlContent, "text/html");
});

//Return Record
app.MapPost("/createRecord", () =>
{
  return "Record Created Successfully";
} );

//Return html content with CSS

//https://localhost:5040/htmlWithCSS
app.MapGet("/htmlWithCSS", () =>
{
  var htmlContent = "<html><head><style>h1 { color: blue;}</style></head><body><h1 >Hello, world</h1></body></html>";
  return Results.Content(htmlContent, "text/html");
});

//Return html content With JS

app.MapGet("/htmlWithJS", () =>
{
  var htmlContent = "<html><body><h1>Hello, Arsheed</h1><script>alert('Hello From Javascript!!');</script></body></html>";
  return Results.Content(htmlContent, "text/html");
});

//return sql
app.MapGet("/sql", () =>
{
  var sqlContent = "SELECT * FROM User WHERE IsActive = 1;";
  return Results.Content(sqlContent, "text/plain");
});

//return XML Content
app.MapGet("xml", () =>
{
  var xmlContent = "<note><to>User</to><from>Server</from><message>Hello, Arsheed</message></note>";

  return Results.Content(xmlContent, "application/xml");
});

//Return Images

app.MapGet("/image", () =>
{
  var imagepath = "wwwroot/images/image.jpeg"; // Ensure this path is correct and the image exists
  
  //bytes
  var imageBytes = File.ReadAllBytes(imagepath);
  return Results.File(imageBytes, "image/jpeg");
});

app.MapPost("/createEmployee", (Employee employee) =>
{
  return $"you have successfully created Employee Record with Id: {employee.Id} && Name: {employee.Name}";
});
//assuming i am updating the employee id whose is 1
app.MapPut("UpdateEmployee/{id}", (Employee employee)=>
{
  return $"You have updated Employee Successfully . so employee details are now {employee.Name} ,{employee.Email} , {employee.Salary} , {employee.Location}";

});

//Arsheed , arsheed.muz@gmail.com
app.MapPatch("PatchEmployee/{id}/{name}/{mail}", (int id, string name, string mail )=>
{
  //datbase data
  List<Employee> employees = new List<Employee>
  {
    new Employee {Id = 1, Name = "Robert", Email = "robert@gmail.com", Location = "Bangalore", Salary = 3432323},
    new Employee {Id = 2, Name = "Sammy", Email = "sammy@gmail.com", Location = "Hyderabad", Salary = 4533334},
  };

  Employee firstEmployee = employees.First(x => x.Id == id); //Robert
  firstEmployee.Name = name;
  firstEmployee.Email = mail;

  return $"You have updated Employee Successfully . so employee details are now {firstEmployee.Name}, {firstEmployee.Email}";
});

//Arsheed . arsheed.muz@gmail.com
app.MapDelete("deleteEmployee/{location}", (string location )=>
{
  //  Default database data
  List<Employee> employees = new List<Employee>
  {
    new Employee {Id = 1, Name = "Robert", Email = "robert@gmail.com", Location = "Bangalore", Salary = 3432323},
    new Employee {Id = 2, Name = "Sammy", Email = "sammy@gmail.com", Location = "Hyderabad", Salary = 4533334},
    new Employee {Id = 3, Name = "John", Email = "john@gmail.com", Location = "Delhi", Salary = 54356435},
  };

    // Learn IEnumerable 

    List<Employee> employees1 = employees.Where(x => x.Location == location).ToList(); //"JOHN

  // here DB operations will be here.
  return employees1;

});

app.MapControllers();

app.Run();

public class Employee
{
  public int? Id{get; set;}

  public string? Name {get; set;}

  public string? Email{get; set;}

  public string? Location{get; set;}

  public int? Salary{get; set;}

}
