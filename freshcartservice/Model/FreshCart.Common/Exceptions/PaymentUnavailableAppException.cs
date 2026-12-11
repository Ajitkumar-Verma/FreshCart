using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a payment provider that cannot currently accept checkout requests.</summary>
public sealed class PaymentUnavailableAppException(string errorCode = AppErrorCodes.PaymentUnavailable, bool outcomeUncertain = false) : AppException(errorCode, 503)
{
    public bool OutcomeUncertain { get; } = outcomeUncertain;
}
