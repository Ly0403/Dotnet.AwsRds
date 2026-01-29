using Application.UseCases.Commands.Employees;
using Application.UseCases.Queries.Employees;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Endpoints;

public sealed class EmployeeEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/employees", async (ISender sender) =>
        {
            return await sender.Send(new GetEmployeesQuery());
        });

        app.MapGet("/employees/{id}", async (Guid Id, [FromServices] ISender sender) =>
        {
            return await sender.Send(new GetEmployeeByIdQuery(Id));
        });

        app.MapPost("/employees", async (CreateEmployeeCommand command, 
            [FromServices] ISender sender) =>
        {
            return await sender.Send(command);
        });
    }
}
