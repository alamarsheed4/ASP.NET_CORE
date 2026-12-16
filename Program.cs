//webApplication.CreateBuilder(args).Build().Run(); you can also do that..
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();  // create document

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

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


//https://localhost:5040/FirstRecord/Arsheed
app.MapGet("FirstRecord/{customername}", (string customername)=>
{
  return $"My First Customer Name is : {customername}";
});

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


app.Run();