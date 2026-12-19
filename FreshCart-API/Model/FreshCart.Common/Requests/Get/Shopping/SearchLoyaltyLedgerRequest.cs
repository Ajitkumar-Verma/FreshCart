using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Shopping;

/// <summary>Query string of the reward points history: page (from 1), pageSize (1 to 100), query (order number), sort (createdOn, points, order), direction (asc or desc) and type (earned or used).</summary>
public sealed class SearchLoyaltyLedgerRequest : SortablePageRequest
{
    [RegularExpression(ValidationPatterns.LoyaltyEntryTypePattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? Type { get; set; }
}
