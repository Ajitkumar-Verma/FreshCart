namespace FreshCart.Common.Persistence;

/// <summary>Keys of the keyed unit-of-work registration.</summary>
public static class UnitOfWorkKeys
{
    /// <summary>The unit of work a service method opens for one operation (transient).</summary>
    public const string Operation = "FreshCart.UnitOfWork.Operation";
}
