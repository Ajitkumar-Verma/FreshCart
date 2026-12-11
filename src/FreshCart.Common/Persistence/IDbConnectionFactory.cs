using System.Data.Common;

namespace FreshCart.Common.Persistence;
public interface IDbConnectionFactory
{
    /// <summary>Creates a provider-specific database connection without opening it.</summary>
    /// <returns>A new unopened connection configured for this application.</returns>
    DbConnection CreateConnection();
}
