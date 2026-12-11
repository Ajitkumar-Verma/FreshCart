using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FreshCart.Service.Mapping;

/// <summary>Owns mapping registration and validates explicit mappings during application setup.</summary>
public static class MappingRegistration
{
    /// <summary>Registers isolated configuration and a request-scoped mapper.</summary>
    /// <param name="services">Application service collection.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddFreshCartMappings(this IServiceCollection services)
    {
        services.AddSingleton<IConfigurationProvider>(provider =>
        {
            var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
            var configuration = new MapperConfiguration(options => options.AddProfile<ProfileMapper>(), loggerFactory);
            configuration.AssertConfigurationIsValid();
            configuration.CompileMappings();

            return configuration;
        });
        services.AddScoped<IMapper>(provider => new Mapper(provider.GetRequiredService<IConfigurationProvider>(), provider.GetService));

        return services;
    }
}
