using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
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
internal sealed class OrderServiceCheckoutLine
{
    public Guid ShopId { get; set; }

    public ShopCheckoutSelection Selection { get; set; } = new();

    public decimal DeliveryFee { get; set; }

    public IReadOnlyList<CartItem> Items { get; set; } = Array.Empty<CartItem>();
}
