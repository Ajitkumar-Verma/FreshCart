namespace FreshCart.Common.Persistence;

/// <summary>Creates primary-key GUIDs using the framework generator.</summary>
public sealed class GuidIdGenerator : IIdGenerator
{
    /// <summary>Generates a fresh primary key without accessing the database.</summary>
    /// <returns>A new GUID.</returns>
    public Guid GeneratePrimaryKey()
    {
        return Guid.NewGuid();
    }
}
