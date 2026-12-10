using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Responses.Get.Tax;

/// <summary>Dedicated response contract for ProductTaxRequest.</summary>
public sealed class ProductTaxRequestResponse
{
    [Range(typeof(decimal), "0", "100", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.RegularExpression)]
    public string? HsnCode { get; set; }
}
