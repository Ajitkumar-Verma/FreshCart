using System.Globalization;
using System.Resources;

namespace FreshCart.Common.Resources;
/// <summary>Public localized resources for request validation attributes.</summary>
public static class ValidationMessages
{
    private static readonly ResourceManager Manager = new("FreshCart.Common.Resources.ValidationMessages", typeof(ValidationMessages).Assembly);
    public static string Required
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Required, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string MinLength
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.MinLength, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string MaxLength
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.MaxLength, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string StringLength
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.StringLength, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string Range
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Range, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string RegularExpression
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.RegularExpression, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string EmailAddress
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.EmailAddress, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string Phone
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Phone, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string Url
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Url, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string Base64
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Base64, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }

    public static string Compare
    {
        get
        {
            return Manager.GetString(FreshCart.Common.Constants.ValidationKeys.Compare, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException();
        }
    }
}
