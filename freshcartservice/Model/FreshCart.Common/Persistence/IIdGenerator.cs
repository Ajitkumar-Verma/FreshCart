namespace FreshCart.Common.Persistence;
/// <summary>Creates fresh persisted row identifiers.</summary>
public interface IIdGenerator
{
    /// <summary>Generates a new primary key without accessing the database.</summary>
    /// <returns>A new GUID for a persisted row.</returns>
    Guid GeneratePrimaryKey();
}
