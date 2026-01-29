using Application;
using System.Reflection;

namespace Presentation.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        Assembly assembly = ApplicationReference.GetAssembly();

        services.AddMediatR(x => x.RegisterServicesFromAssembly(assembly));
        return services;
    }
}
