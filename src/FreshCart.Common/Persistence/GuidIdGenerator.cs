namespace FreshCart.Common.Persistence;
public sealed class GuidIdGenerator : IIdGenerator
{
    public Guid NewId()
    {
        return Guid.NewGuid();
    }
}
