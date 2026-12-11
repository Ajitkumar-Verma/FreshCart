using FreshCart.Common.Configuration;
using FreshCart.Common.Persistence;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace FreshCart.Repository.Persistence;
public sealed class SqlServerConnectionFactory(DatabaseOptions options) : IDbConnectionFactory
{
    public DbConnection CreateConnection()
    {
        return new SqlConnection(options.FreshCart);
    }
}
