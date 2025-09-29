using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Repositories;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;
using CURDOPERATIONSLEARNINGS.Controllers;

//Configure in Program.cs

//Log.Logger=new LoggerConfiguration()
//    .MinimumLevel.Debug()
//    .Enrich.FromLogContext()
//    .WriteTo.Console()
//    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
//    .CreateLogger();



var builder = WebApplication.CreateBuilder(args);
//builder.Host.UseSerilog();  // routes ILogger<T> calls to Serilog



builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));


// Add services to the container.

builder.Services.AddControllers();

// dependency Injection

builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStudentRepo, StudentRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepo, UserRepository>();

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

//app.MapEmployeeEndpoints();


try
{
    app.Run();
}catch(Exception ex)
{
   // Log.Fatal(ex, "App terminated unexpectedly");
}
finally
{
   // Log.CloseAndFlush();
}

