using Microsoft.EntityFrameworkCore;
using StudentHobbyApi.Data;
using System.Runtime.Intrinsics.X86;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite(
    builder.Configuration.GetConnectionString(
        "DefaultConnection")));
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Student and Hobby Web API";
    config.Version = "v1";
    config.Description =
           "ASP.NET Core Web API using .NET 10 and Entity Framework Core";
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
