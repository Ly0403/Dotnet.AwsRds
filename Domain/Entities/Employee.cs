using Domain.Abstracts;

namespace Domain.Entities;

public sealed class Employee : Entity
{
    public string Name { get; init; } = string.Empty;
}
