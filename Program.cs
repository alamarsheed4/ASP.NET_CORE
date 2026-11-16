//webApplication.CreateBuilder(args).Build().Run(); you can also do that..
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();  // create document

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
   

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

app.Run();