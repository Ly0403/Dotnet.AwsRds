using Domain.Abstracts;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.Queries.Employees;

public sealed record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeResponse>;

internal sealed class GetEmployeeByIdQueryHandler(IRepository<Employee> repository) : IRequestHandler<GetEmployeeByIdQuery, EmployeeResponse>
{
    public Task<EmployeeResponse> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = repository.Get(x => x.Id == request.Id);

        return Task.FromResult(new EmployeeResponse(employee.Id, employee.Name, employee.CreatedAt));
    }
}
