using System.Reflection;
using BlueTech.Application.Common.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace BlueTech.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddAutoMapper(cfg => cfg.AddProfile<ApplicationProfile>());
        return services;
    }
}
