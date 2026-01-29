using Domain.Abstracts;
using Infrastructure;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Presentation.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        string writeConnectionString = configuration.GetSection("WriteDbConnectionString").Value!;
        string readConnectionString = configuration.GetSection("ReadDbConnectionString").Value!;
        Assembly assembly = InfrastructureReference.GetAssembly();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>),typeof(Repository<>));
        services.AddDbContext<WriteDbContext>(cfg => cfg.UseNpgsql(writeConnectionString));
        services.AddDbContext<ReadDbContext>(cfg => cfg.UseNpgsql(readConnectionString));
        return services;
    }
}
