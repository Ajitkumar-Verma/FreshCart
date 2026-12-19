using AutoMapper;
using FreshCart.Common.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreshCart.Service.Common;

/// <summary>Default <see cref="ICoreServices"/>: creates a new keyed unit of work for each service method.</summary>
/// <param name="serviceProvider">Resolves the keyed unit of work.</param>
/// <param name="configuration">The application configuration.</param>
/// <param name="mapper">The application mapper.</param>
/// <param name="clock">The application clock.</param>
public sealed class CoreServices(IServiceProvider serviceProvider, IConfiguration configuration, IMapper mapper, TimeProvider clock) : ICoreServices
{
    public IConfiguration Configuration { get; } = configuration;

    public IMapper Mapper { get; } = mapper;

    public TimeProvider Clock { get; } = clock;

    public IUnitOfWork CreateUnitOfWork()
    {
        return serviceProvider.GetRequiredKeyedService<IUnitOfWork>(UnitOfWorkKeys.Operation);
    }
}
