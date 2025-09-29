using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Http.HttpResults;
namespace CURDOPERATIONSLEARNINGS.Models.Entities
{
    public class Employee
    {

        public int Id { get; set; }

        public required string Name { get; set; }

        public string DepartmentName { get; set; }

        public required string Email { get; set; }

        public string? Phone { get; set; }

        public decimal Salary { get; set; }


    }


public static class EmployeeEndpoints
{
	public static void MapEmployeeEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Employee").WithTags(nameof(Employee));

        group.MapGet("/", () =>
        {
            return new [] { new Employee() };
        })
        .WithName("GetAllEmployees")
        .WithOpenApi();

        group.MapGet("/{id}", (int id) =>
        {
            //return new Employee { ID = id };
        })
        .WithName("GetEmployeeById")
        .WithOpenApi();

        group.MapPut("/{id}", (int id, Employee input) =>
        {
            return TypedResults.NoContent();
        })
        .WithName("UpdateEmployee")
        .WithOpenApi();

        group.MapPost("/", (Employee model) =>
        {
            //return TypedResults.Created($"/api/Employees/{model.ID}", model);
        })
        .WithName("CreateEmployee")
        .WithOpenApi();

        group.MapDelete("/{id}", (int id) =>
        {
            //return TypedResults.Ok(new Employee { ID = id });
        })
        .WithName("DeleteEmployee")
        .WithOpenApi();
    }
}}
