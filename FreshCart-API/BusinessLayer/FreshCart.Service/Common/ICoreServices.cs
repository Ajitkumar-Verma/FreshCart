using AutoMapper;
using FreshCart.Common.Persistence;
using Microsoft.Extensions.Configuration;

namespace FreshCart.Service.Common;

/// <summary>
/// What every service needs, handed to <see cref="ServiceBase"/> in one parameter. Never add a member for one
/// feature: a feature asks for its own collaborators in its constructor.
/// </summary>
public interface ICoreServices
{
    /// <summary>A new, not yet initialised unit of work on every call, so each service method opens its own.</summary>
    /// <returns>The unit of work.</returns>
    IUnitOfWork CreateUnitOfWork();

    /// <summary>The application configuration, including the database connection string.</summary>
    IConfiguration Configuration { get; }

    /// <summary>AutoMapper with every map of the mapping profile.</summary>
    IMapper Mapper { get; }

    /// <summary>The clock. Services read the time through it once per operation; tests replace it.</summary>
    TimeProvider Clock { get; }
}
