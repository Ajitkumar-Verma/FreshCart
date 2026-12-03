using System.Data.Common;

namespace FreshCart.Common.Persistence;

public interface IDbConnectionFactory
{

    /// <summary>Creates a provider-specific database connection without opening it.</summary>
    DbConnection CreateConnection();
}
