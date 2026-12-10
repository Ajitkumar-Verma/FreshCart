using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace FreshCart.Service.Mapping;

/// <summary>Owns mapping registration and validates explicit mappings during application setup.</summary>
public static class MappingRegistration
{
    /// <summary>Registers isolated configuration and a request-scoped mapper.</summary>
    /// <param name="services">Application service collection.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddFreshCartMappings(this IServiceCollection services)
    {
        var config = new TypeAdapterConfig
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true
        };

        config.Scan(typeof(MappingRegistration).Assembly);
        config.Compile();
        services.AddSingleton(config);
        services.AddScoped<IMapper, Mapper>();

        return services;
    }
}
