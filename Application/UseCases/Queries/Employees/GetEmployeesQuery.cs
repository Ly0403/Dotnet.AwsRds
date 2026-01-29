using Domain.Abstracts;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.Queries.Employees;

public sealed record GetEmployeesQuery : IRequest<IEnumerable<EmployeeResponse>>;


internal sealed class GetEmployeesQueryHandler(IRepository<Employee> repository)
    : IRequestHandler<GetEmployeesQuery, IEnumerable<EmployeeResponse>>
{
    public async Task<IEnumerable<EmployeeResponse>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Employee> employees = await repository.GetAllAsync(cancellationToken:cancellationToken);
        return employees.Select(x => new EmployeeResponse(x.Id, x.Name, x.CreatedAt));
    }
}