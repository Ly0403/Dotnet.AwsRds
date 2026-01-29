using System.Reflection;

namespace Infrastructure;

public static class InfrastructureReference
{
    public static Assembly GetAssembly() => Assembly.GetExecutingAssembly();
}
