using System.Reflection;

namespace Application;

public static class ApplicationReference
{
    public static Assembly GetAssembly() => Assembly.GetExecutingAssembly();
}
