using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Inventory;
using FreshCart.IRepository.Shopping;
using FreshCart.Service.Shopping;
using FreshCart.IService.Orders;
using FreshCart.IService.Shopping;
using FreshCart.IService.Notifications;
using System.Data;
using FreshCart.Common.Notifications;

namespace FreshCart.Service.Orders;
internal sealed class OrderServicePreparedCheckout
{
    public Entities.Shopping.Cart? Cart { get; set; }

    public string? DeliveryInstructions { get; set; }

    public List<OrderServiceCheckoutLine> Lines { get; set; } = new();

    public Dictionary<Guid, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput> SubstitutionPreferences { get; set; } = new();

    public Entities.Shopping.Coupon? Coupon { get; set; }

    public Entities.Orders.CheckoutQuote Quote { get; set; } = new();
}
