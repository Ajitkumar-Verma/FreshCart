namespace FreshCart.Common.Constants;
public static class UnitOfWorkErrorMessages
{
    public const string TransactionAlreadyActive = "A unit-of-work transaction is already active.";
    public const string ConnectionNotInitialised = "The unit-of-work connection has not been opened.";
    public const string DifferentConnectionAlreadyInitialised = "This unit of work is already initialised for a different connection.";
}
