using Domain.Abstracts;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.Commands.Employees;

public sealed record CreateEmployeeCommand(string Name) : IRequest<Guid>;

internal sealed class CreateEmployeeCommandHandler(IRepository<Employee> repository, IUnitOfWork unitOfWork) 
    : IRequestHandler<CreateEmployeeCommand, Guid>
{
    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        Employee employee = new()
        {
            Name = request.Name,    
        };

        await repository.AddAsync(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.Id;
    }
}
