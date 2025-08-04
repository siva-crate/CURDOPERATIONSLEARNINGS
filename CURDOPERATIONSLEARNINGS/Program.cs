using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Repositories;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// dependency Injection

builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepository>();

builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
    }));


 
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(); // configurations


var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();
