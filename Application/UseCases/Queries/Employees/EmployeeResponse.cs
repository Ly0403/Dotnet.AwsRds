namespace Application.UseCases.Queries.Employees;

public sealed record EmployeeResponse(Guid Id, string Name, DateTime CreatedAt);