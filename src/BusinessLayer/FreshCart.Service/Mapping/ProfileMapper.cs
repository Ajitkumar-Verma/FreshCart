using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Contracts;
using FreshCart.Common.Auth;
using Mapster;

namespace FreshCart.Service.Mapping;

/// <summary>Central mapping rules, grouped by domain and restricted to explicit public fields.</summary>
public sealed class ProfileMapper : IRegister
{
    /// <summary>Registers every supported entity/read-model, DTO and response mapping.</summary>
    /// <param name="config">Application-owned Mapster configuration.</param>
    public void Register(TypeAdapterConfig config)
    {
        // Loyalty: ledger entity, DTO and customer response

        config.NewConfig<Entities.Shopping.LoyaltyLedger, DTOs.Shopping.LoyaltyEntry>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.Kind, source => source.Kind)
            .Map(destination => destination.Points, source => source.Points)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Ignore(destination => destination.Description);

        config.NewConfig<DTOs.Shopping.LoyaltyEntry, Responses.Get.Shopping.LoyaltyEntryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.Kind, source => source.Kind)
            .Map(destination => destination.Points, source => source.Points)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Users: managed read model, DTO and public response

        config.NewConfig<Entities.Auth.ManagedUserRecord, DTOs.Auth.ManagedUser>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.HasProfilePicture, source => source.HasProfilePicture)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn)
            .Ignore(destination => destination.Roles);

        config.NewConfig<DTOs.Auth.ManagedUser, Responses.Get.Auth.ManagedUserResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.HasProfilePicture, source => source.HasProfilePicture)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn)
            .Map(destination => destination.Roles, source => source.Roles);

        // Auth mappings
        config.NewConfig<Entities.Auth.EmailVerificationStatus, DTOs.Auth.EmailVerificationStatus>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Verified, source => source.Verified)
            .Map(destination => destination.CanSend, source => source.CanSend);

        // Auth mappings
        config.NewConfig<DTOs.Auth.EmailVerificationStatus, Responses.Get.Auth.EmailVerificationStatusResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Verified, source => source.Verified)
            .Map(destination => destination.CanSend, source => source.CanSend);

        // Auth mappings
        config.NewConfig<Entities.Auth.VerificationSendResult, DTOs.Auth.VerificationSendResult>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Sent, source => source.Sent);

        // Auth mappings
        config.NewConfig<DTOs.Auth.VerificationSendResult, Responses.Get.Auth.VerificationSendResultResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Sent, source => source.Sent);

        // Auth mappings
        config.NewConfig<Entities.Auth.VerificationResult, DTOs.Auth.VerificationResult>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Verified, source => source.Verified);

        // Auth mappings
        config.NewConfig<DTOs.Auth.VerificationResult, Responses.Get.Auth.VerificationResultResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Verified, source => source.Verified);

        // Auth mappings
        config.NewConfig<Entities.Auth.AccountSession, DTOs.Auth.AccountSession>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.LastRenewedOn, source => source.LastRenewedOn)
            .Map(destination => destination.ExpiresAt, source => source.ExpiresAt)
            .Map(destination => destination.IsCurrent, source => source.IsCurrent);

        // Auth mappings
        config.NewConfig<DTOs.Auth.AccountSession, Responses.Get.Auth.AccountSessionResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.LastRenewedOn, source => source.LastRenewedOn)
            .Map(destination => destination.ExpiresAt, source => source.ExpiresAt)
            .Map(destination => destination.IsCurrent, source => source.IsCurrent);

        // Auth mappings
        config.NewConfig<Entities.Auth.SessionRevocationResult, DTOs.Auth.SessionRevocationResult>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Revoked, source => source.Revoked);

        // Auth mappings
        config.NewConfig<DTOs.Auth.SessionRevocationResult, Responses.Get.Auth.SessionRevocationResultResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Revoked, source => source.Revoked);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.Address, DTOs.Shopping.Address>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Label, source => source.Label)
            .Map(destination => destination.RecipientName, source => source.RecipientName)
            .Map(destination => destination.Phone, source => source.Phone)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.StateCode, source => source.StateCode)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.IsDefault, source => source.IsDefault);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.Address, Responses.Get.Shopping.AddressResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Label, source => source.Label)
            .Map(destination => destination.RecipientName, source => source.RecipientName)
            .Map(destination => destination.Phone, source => source.Phone)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.StateCode, source => source.StateCode)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.IsDefault, source => source.IsDefault);

        // Auditing mappings
        config.NewConfig<Entities.Auditing.AuditLogEntry, DTOs.Auditing.AuditLogEntry>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ActorUserId, source => source.ActorUserId)
            .Map(destination => destination.ActorName, source => source.ActorName)
            .Map(destination => destination.EntityDisplayName, source => source.EntityDisplayName)
            .Map(destination => destination.Action, source => source.Action)
            .Map(destination => destination.EntityName, source => source.EntityName)
            .Map(destination => destination.EntityId, source => source.EntityId)
            .Map(destination => destination.Details, source => source.Details)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Auditing mappings
        config.NewConfig<DTOs.Auditing.AuditLogEntry, Responses.Get.Auditing.AuditLogEntryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ActorUserId, source => source.ActorUserId)
            .Map(destination => destination.ActorName, source => source.ActorName)
            .Map(destination => destination.EntityDisplayName, source => source.EntityDisplayName)
            .Map(destination => destination.Action, source => source.Action)
            .Map(destination => destination.EntityName, source => source.EntityName)
            .Map(destination => destination.EntityId, source => source.EntityId)
            .Map(destination => destination.Details, source => source.Details)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Tax mappings
        config.NewConfig<Entities.Tax.BranchTaxSettings, DTOs.Tax.BranchTaxSettings>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<DTOs.Tax.BranchTaxSettings, Responses.Get.Tax.BranchTaxSettingsResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<Entities.Tax.BranchTaxRequest, DTOs.Tax.BranchTaxRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst);

        // Tax mappings
        config.NewConfig<DTOs.Tax.BranchTaxRequest, Responses.Get.Tax.BranchTaxRequestResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst);

        // Catalog mappings
        config.NewConfig<Entities.Catalog.Product, DTOs.Catalog.Product>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.TaxConfigured, source => source.TaxConfigured)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.CategoryId, source => source.CategoryId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.CategoryName, source => source.CategoryName)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.Price, source => source.Price)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable);

        // Catalog mappings
        config.NewConfig<DTOs.Catalog.Product, Responses.Get.Catalog.ProductResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.TaxConfigured, source => source.TaxConfigured)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.CategoryId, source => source.CategoryId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.CategoryName, source => source.CategoryName)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.Price, source => source.Price)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderSummary, Responses.Get.Orders.OrderSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderLookupResult, DTOs.Orders.OrderLookupResult>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId)
            .Map(destination => destination.CustomerName, source => source.CustomerName)
            .Map(destination => destination.CustomerEmail, source => source.CustomerEmail)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.ItemCount, source => source.ItemCount);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderLookupResult, Responses.Get.Orders.OrderLookupResultResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId)
            .Map(destination => destination.CustomerName, source => source.CustomerName)
            .Map(destination => destination.CustomerEmail, source => source.CustomerEmail)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.ItemCount, source => source.ItemCount);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.ShopMemberCandidate, DTOs.Marketplace.ShopMemberCandidate>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ApplicationRoles, source => source.ApplicationRoles)
            .Map(destination => destination.CanUseShopDesk, source => source.CanUseShopDesk)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.Email, source => source.Email);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.ShopMemberCandidate, Responses.Get.Marketplace.ShopMemberCandidateResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ApplicationRoles, source => source.ApplicationRoles)
            .Map(destination => destination.CanUseShopDesk, source => source.CanUseShopDesk)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.Email, source => source.Email);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.Cart, DTOs.Shopping.Cart>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Subtotal, source => source.Subtotal);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.Cart, Responses.Get.Shopping.CartResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Subtotal, source => source.Subtotal);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.CartItem, DTOs.Shopping.CartItem>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.LineTotal, source => source.LineTotal)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.IsDeleted, source => source.IsDeleted);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.CartItem, Responses.Get.Shopping.CartItemResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.LineTotal, source => source.LineTotal)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.IsDeleted, source => source.IsDeleted);

        // Catalog mappings
        config.NewConfig<Entities.Catalog.Category, DTOs.Catalog.Category>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ParentCategoryId, source => source.ParentCategoryId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.SortOrder, source => source.SortOrder)
            .Map(destination => destination.IsDeleted, source => source.IsDeleted);

        // Catalog mappings
        config.NewConfig<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ParentCategoryId, source => source.ParentCategoryId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.SortOrder, source => source.SortOrder)
            .Map(destination => destination.IsDeleted, source => source.IsDeleted);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.CouponOffer, DTOs.Shopping.CouponOffer>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.EligibleSubtotal, source => source.EligibleSubtotal)
            .Map(destination => destination.EstimatedDiscount, source => source.EstimatedDiscount)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.CouponOffer, Responses.Get.Shopping.CouponOfferResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.EligibleSubtotal, source => source.EligibleSubtotal)
            .Map(destination => destination.EstimatedDiscount, source => source.EstimatedDiscount)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.UsageLimit, source => source.UsageLimit)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.Coupon, Responses.Get.Shopping.CouponResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.UsageLimit, source => source.UsageLimit)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.DeliveryZone, DTOs.Marketplace.DeliveryZone>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.DeliveryZone, Responses.Get.Marketplace.DeliveryZoneResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.DeliverySlot, DTOs.Marketplace.DeliverySlot>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.DeliverySlot, Responses.Get.Marketplace.DeliverySlotResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderDispute, DTOs.Orders.OrderDispute>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.RaisedByUserId, source => source.RaisedByUserId)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ResolvedOn, source => source.ResolvedOn);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderDispute, Responses.Get.Orders.OrderDisputeResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.RaisedByUserId, source => source.RaisedByUserId)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ResolvedOn, source => source.ResolvedOn);

        // Inventory mappings
        config.NewConfig<Entities.Inventory.InventoryItem, DTOs.Inventory.InventoryItem>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.VariantName, source => source.VariantName)
            .Map(destination => destination.QuantityOnHand, source => source.QuantityOnHand)
            .Map(destination => destination.ReorderLevel, source => source.ReorderLevel)
            .Map(destination => destination.IsLowStock, source => source.IsLowStock);

        // Inventory mappings
        config.NewConfig<DTOs.Inventory.InventoryItem, Responses.Get.Inventory.InventoryItemResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.VariantName, source => source.VariantName)
            .Map(destination => destination.QuantityOnHand, source => source.QuantityOnHand)
            .Map(destination => destination.ReorderLevel, source => source.ReorderLevel)
            .Map(destination => destination.IsLowStock, source => source.IsLowStock);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.LoyaltyWallet, DTOs.Shopping.LoyaltyWallet>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Balance, source => source.Balance)
            .Map(destination => destination.AvailablePoints, source => source.AvailablePoints)
            .Map(destination => destination.SpendPerPoint, source => source.SpendPerPoint)
            .Map(destination => destination.RedemptionPercent, source => source.RedemptionPercent)
            .Map(destination => destination.PointsExpire, source => source.PointsExpire)
            .Map(destination => destination.Entries, source => source.Entries);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.LoyaltyWallet, Responses.Get.Shopping.LoyaltyWalletResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Balance, source => source.Balance)
            .Map(destination => destination.AvailablePoints, source => source.AvailablePoints)
            .Map(destination => destination.SpendPerPoint, source => source.SpendPerPoint)
            .Map(destination => destination.RedemptionPercent, source => source.RedemptionPercent)
            .Map(destination => destination.PointsExpire, source => source.PointsExpire)
            .Map(destination => destination.Entries, source => source.Entries);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.LoyaltyShopSettings, DTOs.Shopping.LoyaltyShopSettings>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.CanEdit, source => source.CanEdit);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.LoyaltyShopSettings, Responses.Get.Shopping.LoyaltyShopSettingsResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.CanEdit, source => source.CanEdit);

        // Notifications mappings
        config.NewConfig<Entities.Notifications.UserNotification, DTOs.Notifications.UserNotification>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Title, source => source.Title)
            .Map(destination => destination.Message, source => source.Message)
            .Map(destination => destination.ReadAt, source => source.ReadAt)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Notifications mappings
        config.NewConfig<DTOs.Notifications.UserNotification, Responses.Get.Notifications.UserNotificationResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Title, source => source.Title)
            .Map(destination => destination.Message, source => source.Message)
            .Map(destination => destination.ReadAt, source => source.ReadAt)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderDocument, DTOs.Orders.OrderDocument>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RevisionNumber, source => source.RevisionNumber)
            .Map(destination => destination.RevisionReason, source => source.RevisionReason)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.DocumentNumber, source => source.DocumentNumber)
            .Map(destination => destination.IssuedAtUtc, source => source.IssuedAtUtc)
            .Map(destination => destination.HistoricalDetailsAvailable, source => source.HistoricalDetailsAvailable)
            .Map(destination => destination.CustomerName, source => source.CustomerName)
            .Map(destination => destination.CustomerEmail, source => source.CustomerEmail)
            .Map(destination => destination.DeliveryAddress, source => source.DeliveryAddress)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.Totals, source => source.Totals)
            .Map(destination => destination.Shipments, source => source.Shipments)
            .Map(destination => destination.Payment, source => source.Payment)
            .Map(destination => destination.AmountPaid, source => source.AmountPaid)
            .Map(destination => destination.AmountRefunded, source => source.AmountRefunded)
            .Map(destination => destination.AmountDue, source => source.AmountDue)
            .Map(destination => destination.Timeline, source => source.Timeline);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderDocument, Responses.Get.Orders.OrderDocumentResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RevisionNumber, source => source.RevisionNumber)
            .Map(destination => destination.RevisionReason, source => source.RevisionReason)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.DocumentNumber, source => source.DocumentNumber)
            .Map(destination => destination.IssuedAtUtc, source => source.IssuedAtUtc)
            .Map(destination => destination.HistoricalDetailsAvailable, source => source.HistoricalDetailsAvailable)
            .Map(destination => destination.CustomerName, source => source.CustomerName)
            .Map(destination => destination.CustomerEmail, source => source.CustomerEmail)
            .Map(destination => destination.DeliveryAddress, source => source.DeliveryAddress)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.Totals, source => source.Totals)
            .Map(destination => destination.Shipments, source => source.Shipments)
            .Map(destination => destination.Payment, source => source.Payment)
            .Map(destination => destination.AmountPaid, source => source.AmountPaid)
            .Map(destination => destination.AmountRefunded, source => source.AmountRefunded)
            .Map(destination => destination.AmountDue, source => source.AmountDue)
            .Map(destination => destination.Timeline, source => source.Timeline);

        // Tax mappings
        config.NewConfig<Entities.Tax.CheckoutTaxSummary, DTOs.Tax.CheckoutTaxSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured)
            .Map(destination => destination.PricesIncludeTax, source => source.PricesIncludeTax)
            .Map(destination => destination.Shipments, source => source.Shipments);

        // Tax mappings
        config.NewConfig<DTOs.Tax.CheckoutTaxSummary, Responses.Get.Tax.CheckoutTaxSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured)
            .Map(destination => destination.PricesIncludeTax, source => source.PricesIncludeTax)
            .Map(destination => destination.Shipments, source => source.Shipments);

        // Tax mappings
        config.NewConfig<Entities.Tax.ShipmentTaxSummary, DTOs.Tax.ShipmentTaxSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.SellerStateCode, source => source.SellerStateCode)
            .Map(destination => destination.SupplyStateCode, source => source.SupplyStateCode)
            .Map(destination => destination.SellerStateName, source => source.SellerStateName)
            .Map(destination => destination.SupplyStateName, source => source.SupplyStateName)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Delivery, source => source.Delivery);

        // Tax mappings
        config.NewConfig<DTOs.Tax.ShipmentTaxSummary, Responses.Get.Tax.ShipmentTaxSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.SellerStateCode, source => source.SellerStateCode)
            .Map(destination => destination.SupplyStateCode, source => source.SupplyStateCode)
            .Map(destination => destination.SellerStateName, source => source.SellerStateName)
            .Map(destination => destination.SupplyStateName, source => source.SupplyStateName)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Delivery, source => source.Delivery);

        // Tax mappings
        config.NewConfig<Entities.Tax.OrderTaxLine, DTOs.Tax.OrderTaxLine>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<DTOs.Tax.OrderTaxLine, Responses.Get.Tax.OrderTaxLineResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<Entities.Tax.TaxAmounts, DTOs.Tax.TaxAmounts>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount);

        // Tax mappings
        config.NewConfig<DTOs.Tax.TaxAmounts, Responses.Get.Tax.TaxAmountsResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.TaxableAmount, source => source.TaxableAmount)
            .Map(destination => destination.CgstAmount, source => source.CgstAmount)
            .Map(destination => destination.SgstAmount, source => source.SgstAmount)
            .Map(destination => destination.UtgstAmount, source => source.UtgstAmount)
            .Map(destination => destination.IgstAmount, source => source.IgstAmount)
            .Map(destination => destination.TaxAmount, source => source.TaxAmount)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrossAmount, source => source.GrossAmount);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderShipmentDocument, DTOs.Orders.OrderShipmentDocument>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Tracking, source => source.Tracking)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.BranchName, source => source.BranchName)
            .Map(destination => destination.DispatchAddress, source => source.DispatchAddress)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.Items, source => source.Items);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderShipmentDocument, Responses.Get.Orders.OrderShipmentDocumentResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Tracking, source => source.Tracking)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.BranchName, source => source.BranchName)
            .Map(destination => destination.DispatchAddress, source => source.DispatchAddress)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.Items, source => source.Items);

        // Orders mappings
        config.NewConfig<Entities.Orders.ShipmentTracking, DTOs.Orders.ShipmentTracking>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ShipmentTracking, Responses.Get.Orders.ShipmentTrackingResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn);

        // Orders mappings
        config.NewConfig<Entities.Orders.ShipmentTrackingRequest, DTOs.Orders.ShipmentTrackingRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ShipmentTrackingRequest, Responses.Get.Orders.ShipmentTrackingRequestResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderItemSummary, DTOs.Orders.OrderItemSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.LineTotal, source => source.LineTotal)
            .Map(destination => destination.SubstitutionPreference, source => source.SubstitutionPreference)
            .Map(destination => destination.MaximumSubstituteUnitPrice, source => source.MaximumSubstituteUnitPrice);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderItemSummary, Responses.Get.Orders.OrderItemSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.LineTotal, source => source.LineTotal)
            .Map(destination => destination.SubstitutionPreference, source => source.SubstitutionPreference)
            .Map(destination => destination.MaximumSubstituteUnitPrice, source => source.MaximumSubstituteUnitPrice);

        // Orders mappings
        config.NewConfig<Entities.Orders.PaymentRecord, DTOs.Orders.PaymentRecord>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.Method, source => source.Method)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Amount, source => source.Amount)
            .Map(destination => destination.GatewayReference, source => source.GatewayReference)
            .Map(destination => destination.GatewayOrderId, source => source.GatewayOrderId)
            .Map(destination => destination.PaidAt, source => source.PaidAt);

        // Orders mappings
        config.NewConfig<DTOs.Orders.PaymentRecord, Responses.Get.Orders.PaymentRecordResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.Method, source => source.Method)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Amount, source => source.Amount)
            .Map(destination => destination.GatewayReference, source => source.GatewayReference)
            .Map(destination => destination.GatewayOrderId, source => source.GatewayOrderId)
            .Map(destination => destination.PaidAt, source => source.PaidAt);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderTimelineEntry, DTOs.Orders.OrderTimelineEntry>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ChangedByDisplayName, source => source.ChangedByDisplayName)
            .Map(destination => destination.CustomerNote, source => source.CustomerNote);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderTimelineEntry, Responses.Get.Orders.OrderTimelineEntryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ChangedByDisplayName, source => source.ChangedByDisplayName)
            .Map(destination => destination.CustomerNote, source => source.CustomerNote);

        // Notifications mappings
        config.NewConfig<Entities.Notifications.OrderEmail, DTOs.Notifications.OrderEmail>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.Recipient, source => source.Recipient)
            .Map(destination => destination.Title, source => source.Title)
            .Map(destination => destination.Message, source => source.Message)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Attempts, source => source.Attempts)
            .Map(destination => destination.ManualRetryCount, source => source.ManualRetryCount)
            .Map(destination => destination.LastManualRetryByDisplayName, source => source.LastManualRetryByDisplayName)
            .Map(destination => destination.LastManualRetryOn, source => source.LastManualRetryOn)
            .Map(destination => destination.LeaseToken, source => source.LeaseToken)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.SentAt, source => source.SentAt);

        // Notifications mappings
        config.NewConfig<DTOs.Notifications.OrderEmail, Responses.Get.Notifications.OrderEmailResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.Recipient, source => source.Recipient)
            .Map(destination => destination.Title, source => source.Title)
            .Map(destination => destination.Message, source => source.Message)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Attempts, source => source.Attempts)
            .Map(destination => destination.ManualRetryCount, source => source.ManualRetryCount)
            .Map(destination => destination.LastManualRetryByDisplayName, source => source.LastManualRetryByDisplayName)
            .Map(destination => destination.LastManualRetryOn, source => source.LastManualRetryOn)
            .Map(destination => destination.LeaseToken, source => source.LeaseToken)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.SentAt, source => source.SentAt);

        // Orders mappings
        config.NewConfig<Entities.Orders.OrderDetail, DTOs.Orders.OrderDetail>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId)
            .Map(destination => destination.IsShopScoped, source => source.IsShopScoped)
            .Map(destination => destination.Document, source => source.Document)
            .Map(destination => destination.ShopOrders, source => source.ShopOrders);

        // Orders mappings
        config.NewConfig<DTOs.Orders.OrderDetail, Responses.Get.Orders.OrderDetailResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardsRedeemed, source => source.RewardsRedeemed)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.IncludedGstAmount, source => source.IncludedGstAmount)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.CheckoutRequestId, source => source.CheckoutRequestId)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.OrderStatus, source => source.OrderStatus)
            .Map(destination => destination.PaymentStatus, source => source.PaymentStatus)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayKeyId, source => source.RazorpayKeyId)
            .Map(destination => destination.IsShopScoped, source => source.IsShopScoped)
            .Map(destination => destination.Document, source => source.Document)
            .Map(destination => destination.ShopOrders, source => source.ShopOrders);

        // Orders mappings
        config.NewConfig<Entities.Orders.ShopOrderDetail, DTOs.Orders.ShopOrderDetail>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopOrderTotal, source => source.ShopOrderTotal)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.Tracking, source => source.Tracking)
            .Map(destination => destination.Items, source => source.Items);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ShopOrderDetail, Responses.Get.Orders.ShopOrderDetailResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopOrderTotal, source => source.ShopOrderTotal)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.Tracking, source => source.Tracking)
            .Map(destination => destination.Items, source => source.Items);

        // Orders mappings
        config.NewConfig<Entities.Orders.ShopOrderSummary, DTOs.Orders.ShopOrderSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopOrderTotal, source => source.ShopOrderTotal)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ShopOrderSummary, Responses.Get.Orders.ShopOrderSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopOrderTotal, source => source.ShopOrderTotal)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReorderResult, DTOs.Orders.ReorderResult>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Cart, source => source.Cart)
            .Map(destination => destination.UnavailableProducts, source => source.UnavailableProducts);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReorderResult, Responses.Get.Orders.ReorderResultResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Cart, source => source.Cart)
            .Map(destination => destination.UnavailableProducts, source => source.UnavailableProducts);

        // Orders mappings
        config.NewConfig<Entities.Orders.CheckoutQuote, DTOs.Orders.CheckoutQuote>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.RewardsAvailable, source => source.RewardsAvailable)
            .Map(destination => destination.MaximumRewardPoints, source => source.MaximumRewardPoints)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.EstimatedPointsEarned, source => source.EstimatedPointsEarned)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Orders mappings
        config.NewConfig<DTOs.Orders.CheckoutQuote, Responses.Get.Orders.CheckoutQuoteResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardsEligible, source => source.RewardsEligible)
            .Map(destination => destination.RewardsAvailable, source => source.RewardsAvailable)
            .Map(destination => destination.MaximumRewardPoints, source => source.MaximumRewardPoints)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.EstimatedPointsEarned, source => source.EstimatedPointsEarned)
            .Map(destination => destination.Tax, source => source.Tax)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.DiscountAmount, source => source.DiscountAmount)
            .Map(destination => destination.GrandTotal, source => source.GrandTotal)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Orders mappings
        config.NewConfig<Entities.Orders.PaymentAvailability, DTOs.Orders.PaymentAvailability>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CashOnDeliveryAvailable, source => source.CashOnDeliveryAvailable)
            .Map(destination => destination.RazorpayAvailable, source => source.RazorpayAvailable);

        // Orders mappings
        config.NewConfig<DTOs.Orders.PaymentAvailability, Responses.Get.Orders.PaymentAvailabilityResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CashOnDeliveryAvailable, source => source.CashOnDeliveryAvailable)
            .Map(destination => destination.RazorpayAvailable, source => source.RazorpayAvailable);

        // Orders mappings
        config.NewConfig<Entities.Orders.CheckoutRequestStatus, DTOs.Orders.CheckoutRequestStatus>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.Completed, source => source.Completed)
            .Map(destination => destination.InProgress, source => source.InProgress)
            .Map(destination => destination.NeedsReconciliation, source => source.NeedsReconciliation)
            .Map(destination => destination.Order, source => source.Order);

        // Orders mappings
        config.NewConfig<DTOs.Orders.CheckoutRequestStatus, Responses.Get.Orders.CheckoutRequestStatusResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.Completed, source => source.Completed)
            .Map(destination => destination.InProgress, source => source.InProgress)
            .Map(destination => destination.NeedsReconciliation, source => source.NeedsReconciliation)
            .Map(destination => destination.Order, source => source.Order);

        // Reports mappings
        config.NewConfig<Entities.Reports.SalesSummary, DTOs.Reports.SalesSummary>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.OrderCount, source => source.OrderCount)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFees, source => source.DeliveryFees)
            .Map(destination => destination.Discounts, source => source.Discounts)
            .Map(destination => destination.GrossTotal, source => source.GrossTotal);

        // Reports mappings
        config.NewConfig<DTOs.Reports.SalesSummary, Responses.Get.Reports.SalesSummaryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.OrderCount, source => source.OrderCount)
            .Map(destination => destination.Subtotal, source => source.Subtotal)
            .Map(destination => destination.DeliveryFees, source => source.DeliveryFees)
            .Map(destination => destination.Discounts, source => source.Discounts)
            .Map(destination => destination.GrossTotal, source => source.GrossTotal);

        // Reports mappings
        config.NewConfig<Entities.Reports.OperationsReport, DTOs.Reports.OperationsReport>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.FromDate, source => source.FromDate)
            .Map(destination => destination.ToDate, source => source.ToDate)
            .Map(destination => destination.GeneratedAtUtc, source => source.GeneratedAtUtc)
            .Map(destination => destination.PlatformScope, source => source.PlatformScope)
            .Map(destination => destination.SlotsTruncated, source => source.SlotsTruncated)
            .Map(destination => destination.Metrics, source => source.Metrics)
            .Map(destination => destination.Money, source => source.Money)
            .Map(destination => destination.Slots, source => source.Slots);

        // Reports mappings
        config.NewConfig<DTOs.Reports.OperationsReport, Responses.Get.Reports.OperationsReportResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.FromDate, source => source.FromDate)
            .Map(destination => destination.ToDate, source => source.ToDate)
            .Map(destination => destination.GeneratedAtUtc, source => source.GeneratedAtUtc)
            .Map(destination => destination.PlatformScope, source => source.PlatformScope)
            .Map(destination => destination.SlotsTruncated, source => source.SlotsTruncated)
            .Map(destination => destination.Metrics, source => source.Metrics)
            .Map(destination => destination.Money, source => source.Money)
            .Map(destination => destination.Slots, source => source.Slots);

        // Reports mappings
        config.NewConfig<Entities.Reports.OperationalMetrics, DTOs.Reports.OperationalMetrics>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Shipments, source => source.Shipments)
            .Map(destination => destination.Cancelled, source => source.Cancelled)
            .Map(destination => destination.Delivered, source => source.Delivered)
            .Map(destination => destination.TimedDeliveries, source => source.TimedDeliveries)
            .Map(destination => destination.AverageFulfilmentMinutes, source => source.AverageFulfilmentMinutes)
            .Map(destination => destination.Substitutions, source => source.Substitutions)
            .Map(destination => destination.ApprovedSubstitutions, source => source.ApprovedSubstitutions)
            .Map(destination => destination.SupportCases, source => source.SupportCases)
            .Map(destination => destination.AnsweredCases, source => source.AnsweredCases)
            .Map(destination => destination.AverageFirstResponseMinutes, source => source.AverageFirstResponseMinutes)
            .Map(destination => destination.CurrentStockouts, source => source.CurrentStockouts);

        // Reports mappings
        config.NewConfig<DTOs.Reports.OperationalMetrics, Responses.Get.Reports.OperationalMetricsResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Shipments, source => source.Shipments)
            .Map(destination => destination.Cancelled, source => source.Cancelled)
            .Map(destination => destination.Delivered, source => source.Delivered)
            .Map(destination => destination.TimedDeliveries, source => source.TimedDeliveries)
            .Map(destination => destination.AverageFulfilmentMinutes, source => source.AverageFulfilmentMinutes)
            .Map(destination => destination.Substitutions, source => source.Substitutions)
            .Map(destination => destination.ApprovedSubstitutions, source => source.ApprovedSubstitutions)
            .Map(destination => destination.SupportCases, source => source.SupportCases)
            .Map(destination => destination.AnsweredCases, source => source.AnsweredCases)
            .Map(destination => destination.AverageFirstResponseMinutes, source => source.AverageFirstResponseMinutes)
            .Map(destination => destination.CurrentStockouts, source => source.CurrentStockouts);

        // Reports mappings
        config.NewConfig<Entities.Reports.OperationalMoney, DTOs.Reports.OperationalMoney>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.Collected, source => source.Collected)
            .Map(destination => destination.CompletedRefunds, source => source.CompletedRefunds)
            .Map(destination => destination.RefundCount, source => source.RefundCount);

        // Reports mappings
        config.NewConfig<DTOs.Reports.OperationalMoney, Responses.Get.Reports.OperationalMoneyResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.Collected, source => source.Collected)
            .Map(destination => destination.CompletedRefunds, source => source.CompletedRefunds)
            .Map(destination => destination.RefundCount, source => source.RefundCount);

        // Reports mappings
        config.NewConfig<Entities.Reports.SlotUtilization, DTOs.Reports.SlotUtilization>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.BranchName, source => source.BranchName)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.CurrentDailyCapacity, source => source.CurrentDailyCapacity)
            .Map(destination => destination.ReferenceCapacity, source => source.ReferenceCapacity)
            .Map(destination => destination.Bookings, source => source.Bookings)
            .Map(destination => destination.PeakDailyBookings, source => source.PeakDailyBookings)
            .Map(destination => destination.ReferenceUsagePercent, source => source.ReferenceUsagePercent);

        // Reports mappings
        config.NewConfig<DTOs.Reports.SlotUtilization, Responses.Get.Reports.SlotUtilizationResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.BranchName, source => source.BranchName)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.CurrentDailyCapacity, source => source.CurrentDailyCapacity)
            .Map(destination => destination.ReferenceCapacity, source => source.ReferenceCapacity)
            .Map(destination => destination.Bookings, source => source.Bookings)
            .Map(destination => destination.PeakDailyBookings, source => source.PeakDailyBookings)
            .Map(destination => destination.ReferenceUsagePercent, source => source.ReferenceUsagePercent);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.ProductAlert, DTOs.Shopping.ProductAlert>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CurrentPrice, source => source.CurrentPrice)
            .Map(destination => destination.IsPublic, source => source.IsPublic)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.StockAlert, source => source.StockAlert)
            .Map(destination => destination.PriceAlert, source => source.PriceAlert)
            .Map(destination => destination.TargetPrice, source => source.TargetPrice)
            .Map(destination => destination.PriceCurrencyCode, source => source.PriceCurrencyCode)
            .Map(destination => destination.PricePaused, source => source.PricePaused)
            .Map(destination => destination.LastPrice, source => source.LastPrice)
            .Map(destination => destination.LastCurrencyCode, source => source.LastCurrencyCode)
            .Map(destination => destination.LastAvailable, source => source.LastAvailable)
            .Map(destination => destination.LastNotifiedOn, source => source.LastNotifiedOn);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.ProductAlert, Responses.Get.Shopping.ProductAlertResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.CurrentPrice, source => source.CurrentPrice)
            .Map(destination => destination.IsPublic, source => source.IsPublic)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.StockAlert, source => source.StockAlert)
            .Map(destination => destination.PriceAlert, source => source.PriceAlert)
            .Map(destination => destination.TargetPrice, source => source.TargetPrice)
            .Map(destination => destination.PriceCurrencyCode, source => source.PriceCurrencyCode)
            .Map(destination => destination.PricePaused, source => source.PricePaused)
            .Map(destination => destination.LastNotifiedOn, source => source.LastNotifiedOn);

        // Catalog mappings
        config.NewConfig<Entities.Catalog.ProductImage, DTOs.Catalog.ProductImage>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.AltText, source => source.AltText)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Catalog mappings
        config.NewConfig<DTOs.Catalog.ProductImage, Responses.Get.Catalog.ProductImageResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.AltText, source => source.AltText)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Tax mappings
        config.NewConfig<Entities.Tax.ProductTaxSettings, DTOs.Tax.ProductTaxSettings>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<DTOs.Tax.ProductTaxSettings, Responses.Get.Tax.ProductTaxSettingsResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.IsConfigured, source => source.IsConfigured);

        // Tax mappings
        config.NewConfig<Entities.Tax.ProductTaxRequest, DTOs.Tax.ProductTaxRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode);

        // Tax mappings
        config.NewConfig<DTOs.Tax.ProductTaxRequest, Responses.Get.Tax.ProductTaxRequestResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode);

        // Catalog mappings
        config.NewConfig<Entities.Catalog.ProductVariant, DTOs.Catalog.ProductVariant>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsDefault, source => source.IsDefault)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Catalog mappings
        config.NewConfig<DTOs.Catalog.ProductVariant, Responses.Get.Catalog.ProductVariantResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsDefault, source => source.IsDefault)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.DeliverySlotAvailability, DTOs.Marketplace.DeliverySlotAvailability>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.ReservedCount, source => source.ReservedCount);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.DeliverySlotAvailability, Responses.Get.Marketplace.DeliverySlotAvailabilityResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopBranchId, source => source.ShopBranchId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.ReservedCount, source => source.ReservedCount);

        // Support mappings
        config.NewConfig<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Case, source => source.Case)
            .Map(destination => destination.Messages, source => source.Messages)
            .Map(destination => destination.Attachments, source => source.Attachments);

        // Support mappings
        config.NewConfig<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Case, source => source.Case)
            .Map(destination => destination.Messages, source => source.Messages)
            .Map(destination => destination.Attachments, source => source.Attachments);

        // Support mappings
        config.NewConfig<Entities.Support.SupportCase, DTOs.Support.SupportCase>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.IssueType, source => source.IssueType)
            .Map(destination => destination.AffectedQuantity, source => source.AffectedQuantity)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.ResolutionNote, source => source.ResolutionNote)
            .Map(destination => destination.ResolvedOn, source => source.ResolvedOn)
            .Map(destination => destination.CanResolve, source => source.CanResolve)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.CustomerUserId, source => source.CustomerUserId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.Subject, source => source.Subject)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn);

        // Support mappings
        config.NewConfig<DTOs.Support.SupportCase, Responses.Get.Support.SupportCaseResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.IssueType, source => source.IssueType)
            .Map(destination => destination.AffectedQuantity, source => source.AffectedQuantity)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.ResolutionNote, source => source.ResolutionNote)
            .Map(destination => destination.ResolvedOn, source => source.ResolvedOn)
            .Map(destination => destination.CanResolve, source => source.CanResolve)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.Subject, source => source.Subject)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn);

        // Support mappings
        config.NewConfig<Entities.Support.SupportMessage, DTOs.Support.SupportMessage>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CaseId, source => source.CaseId)
            .Map(destination => destination.AuthorUserId, source => source.AuthorUserId)
            .Map(destination => destination.AuthorName, source => source.AuthorName)
            .Map(destination => destination.AuthorRole, source => source.AuthorRole)
            .Map(destination => destination.Body, source => source.Body)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Support mappings
        config.NewConfig<DTOs.Support.SupportMessage, Responses.Get.Support.SupportMessageResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CaseId, source => source.CaseId)
            .Map(destination => destination.AuthorUserId, source => source.AuthorUserId)
            .Map(destination => destination.AuthorName, source => source.AuthorName)
            .Map(destination => destination.AuthorRole, source => source.AuthorRole)
            .Map(destination => destination.Body, source => source.Body)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Support mappings
        config.NewConfig<Entities.Support.SupportAttachment, DTOs.Support.SupportAttachment>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CaseId, source => source.CaseId)
            .Map(destination => destination.MessageId, source => source.MessageId)
            .Map(destination => destination.FileName, source => source.FileName)
            .Map(destination => destination.ContentType, source => source.ContentType)
            .Map(destination => destination.Size, source => source.Size)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Support mappings
        config.NewConfig<DTOs.Support.SupportAttachment, Responses.Get.Support.SupportAttachmentResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.CaseId, source => source.CaseId)
            .Map(destination => destination.MessageId, source => source.MessageId)
            .Map(destination => destination.FileName, source => source.FileName)
            .Map(destination => destination.ContentType, source => source.ContentType)
            .Map(destination => destination.Size, source => source.Size)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Operations mappings
        config.NewConfig<Entities.Operations.ReadinessReport, DTOs.Operations.ReadinessReport>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Ready, source => source.Ready)
            .Map(destination => destination.RuntimeVersion, source => source.RuntimeVersion)
            .Map(destination => destination.Checks, source => source.Checks);

        // Operations mappings
        config.NewConfig<DTOs.Operations.ReadinessReport, Responses.Get.Operations.ReadinessReportResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Ready, source => source.Ready)
            .Map(destination => destination.RuntimeVersion, source => source.RuntimeVersion)
            .Map(destination => destination.Checks, source => source.Checks);

        // Operations mappings
        config.NewConfig<Entities.Operations.ReadinessCheck, DTOs.Operations.ReadinessCheck>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Key, source => source.Key)
            .Map(destination => destination.Ready, source => source.Ready)
            .Map(destination => destination.Required, source => source.Required);

        // Operations mappings
        config.NewConfig<DTOs.Operations.ReadinessCheck, Responses.Get.Operations.ReadinessCheckResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Key, source => source.Key)
            .Map(destination => destination.Ready, source => source.Ready)
            .Map(destination => destination.Required, source => source.Required);

        // Operations mappings
        config.NewConfig<Entities.Operations.HealthStatus, DTOs.Operations.HealthStatus>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Ready, source => source.Ready);

        // Operations mappings
        config.NewConfig<DTOs.Operations.HealthStatus, Responses.Get.Operations.HealthStatusResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Ready, source => source.Ready);

        // Orders mappings
        config.NewConfig<Entities.Orders.RefundRecord, DTOs.Orders.RefundRecord>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.SourceKind, source => source.SourceKind)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.PaymentId, source => source.PaymentId)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.Amount, source => source.Amount)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.GatewayReference, source => source.GatewayReference)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<DTOs.Orders.RefundRecord, Responses.Get.Orders.RefundRecordResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.SourceKind, source => source.SourceKind)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.PaymentId, source => source.PaymentId)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.Amount, source => source.Amount)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.GatewayReference, source => source.GatewayReference)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Reports mappings
        config.NewConfig<Entities.Reports.PopularProductReportItem, DTOs.Reports.PopularProductReportItem>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.QuantitySold, source => source.QuantitySold)
            .Map(destination => destination.SalesTotal, source => source.SalesTotal)
            .Map(destination => destination.OrderCount, source => source.OrderCount);

        // Reports mappings
        config.NewConfig<DTOs.Reports.PopularProductReportItem, Responses.Get.Reports.PopularProductReportItemResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.QuantitySold, source => source.QuantitySold)
            .Map(destination => destination.SalesTotal, source => source.SalesTotal)
            .Map(destination => destination.OrderCount, source => source.OrderCount);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReturnPolicy, DTOs.Orders.ReturnPolicy>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CanEdit, source => source.CanEdit)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.WindowDays, source => source.WindowDays)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules)
            .Map(destination => destination.ProductIds, source => source.ProductIds);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnPolicy, Responses.Get.Orders.ReturnPolicyResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CanEdit, source => source.CanEdit)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.WindowDays, source => source.WindowDays)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules)
            .Map(destination => destination.ProductIds, source => source.ProductIds);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReturnOverview, DTOs.Orders.ReturnOverview>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Requests, source => source.Requests)
            .Map(destination => destination.EligibleItems, source => source.EligibleItems);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnOverview, Responses.Get.Orders.ReturnOverviewResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Requests, source => source.Requests)
            .Map(destination => destination.EligibleItems, source => source.EligibleItems);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReturnRecord, DTOs.Orders.ReturnRecord>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.History, source => source.History)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.EstimatedRefund, source => source.EstimatedRefund)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note)
            .Map(destination => destination.RefundId, source => source.RefundId)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnRecord, Responses.Get.Orders.ReturnRecordResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.History, source => source.History)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.EstimatedRefund, source => source.EstimatedRefund)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note)
            .Map(destination => destination.RefundId, source => source.RefundId)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReturnEvent, DTOs.Orders.ReturnEvent>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note)
            .Map(destination => destination.RefundId, source => source.RefundId)
            .Map(destination => destination.ActorName, source => source.ActorName)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnEvent, Responses.Get.Orders.ReturnEventResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note)
            .Map(destination => destination.RefundId, source => source.RefundId)
            .Map(destination => destination.ActorName, source => source.ActorName)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Orders mappings
        config.NewConfig<Entities.Orders.ReturnOption, DTOs.Orders.ReturnOption>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.AvailableQuantity, source => source.AvailableQuantity)
            .Map(destination => destination.WindowEndsAt, source => source.WindowEndsAt)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnOption, Responses.Get.Orders.ReturnOptionResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ShopName, source => source.ShopName)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.AvailableQuantity, source => source.AvailableQuantity)
            .Map(destination => destination.WindowEndsAt, source => source.WindowEndsAt)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules);

        // Reviews mappings
        config.NewConfig<Entities.Reviews.ProductReviewReport, DTOs.Reviews.ProductReviewReport>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ReviewId, source => source.ReviewId)
            .Map(destination => destination.ReporterUserId, source => source.ReporterUserId)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ReviewedOn, source => source.ReviewedOn);

        // Reviews mappings
        config.NewConfig<DTOs.Reviews.ProductReviewReport, Responses.Get.Reviews.ProductReviewReportResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ReviewId, source => source.ReviewId)
            .Map(destination => destination.ReporterUserId, source => source.ReporterUserId)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.ReviewedOn, source => source.ReviewedOn);

        // Reviews mappings
        config.NewConfig<Entities.Reviews.ProductReview, DTOs.Reviews.ProductReview>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.Rating, source => source.Rating)
            .Map(destination => destination.Comment, source => source.Comment)
            .Map(destination => destination.IsPublished, source => source.IsPublished)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Reviews mappings
        config.NewConfig<DTOs.Reviews.ProductReview, Responses.Get.Reviews.ProductReviewResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.Rating, source => source.Rating)
            .Map(destination => destination.Comment, source => source.Comment)
            .Map(destination => destination.IsPublished, source => source.IsPublished)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.ShopBranch, DTOs.Marketplace.ShopBranch>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.Latitude, source => source.Latitude)
            .Map(destination => destination.Longitude, source => source.Longitude)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.ShopBranch, Responses.Get.Marketplace.ShopBranchResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.Latitude, source => source.Latitude)
            .Map(destination => destination.Longitude, source => source.Longitude)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.ShopMembership, DTOs.Marketplace.ShopMembership>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ApplicationRoles, source => source.ApplicationRoles)
            .Map(destination => destination.CanUseShopDesk, source => source.CanUseShopDesk)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.UserDisplayName, source => source.UserDisplayName)
            .Map(destination => destination.UserEmail, source => source.UserEmail)
            .Map(destination => destination.RoleName, source => source.RoleName)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.ShopMembership, Responses.Get.Marketplace.ShopMembershipResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.ApplicationRoles, source => source.ApplicationRoles)
            .Map(destination => destination.CanUseShopDesk, source => source.CanUseShopDesk)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.UserDisplayName, source => source.UserDisplayName)
            .Map(destination => destination.UserEmail, source => source.UserEmail)
            .Map(destination => destination.RoleName, source => source.RoleName)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.ShoppingPreference, DTOs.Shopping.ShoppingPreference>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RecommendationsEnabled, source => source.RecommendationsEnabled);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.ShoppingPreference, Responses.Get.Shopping.ShoppingPreferenceResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RecommendationsEnabled, source => source.RecommendationsEnabled);

        // Marketplace mappings
        config.NewConfig<Entities.Marketplace.Shop, DTOs.Marketplace.Shop>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.OwnerUserId, source => source.OwnerUserId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.PlatformFeePercent, source => source.PlatformFeePercent);

        // Marketplace mappings
        config.NewConfig<DTOs.Marketplace.Shop, Responses.Get.Marketplace.ShopResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.OwnerUserId, source => source.OwnerUserId)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.PlatformFeePercent, source => source.PlatformFeePercent);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReminderOn, source => source.ReminderOn)
            .Map(destination => destination.RepeatDays, source => source.RepeatDays)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Name, source => source.Name);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.Wishlist, Responses.Get.Shopping.WishlistResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReminderOn, source => source.ReminderOn)
            .Map(destination => destination.RepeatDays, source => source.RepeatDays)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.Name, source => source.Name);

        // Shopping mappings
        config.NewConfig<Entities.Shopping.WishlistItem, DTOs.Shopping.WishlistItem>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Price, source => source.Price)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.WishlistItem, Responses.Get.Shopping.WishlistItemResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.IsAvailable, source => source.IsAvailable)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ProductId, source => source.ProductId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Price, source => source.Price)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Tax mappings
        config.NewConfig<DTOs.Tax.BranchTaxInput, Entities.Tax.BranchTaxRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst);

        // Tax mappings
        config.NewConfig<DTOs.Tax.ProductTaxInput, Entities.Tax.ProductTaxRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ReturnPolicyInput, Entities.Orders.ReturnPolicy>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CanEdit, source => source.CanEdit)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.WindowDays, source => source.WindowDays)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules)
            .Map(destination => destination.ProductIds, source => source.ProductIds);

        // Orders mappings
        config.NewConfig<DTOs.Orders.ShipmentTrackingInput, Entities.Orders.ShipmentTrackingRequest>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation);

        // Shopping mappings
        config.NewConfig<DTOs.Shopping.ShoppingPreferenceInput, Entities.Shopping.ShoppingPreference>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RecommendationsEnabled, source => source.RecommendationsEnabled);

        // Auth mappings
        config.NewConfig<RequestModels.Put.Auth.UpdateProfileUserProfileRequest, DTOs.Auth.UserProfileInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.VerifyEmailVerifyEmailRequest, DTOs.Auth.VerifyEmailInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Token, source => source.Token);

        // Shopping mappings
        config.NewConfig<RequestModels.Post.Shopping.CreateAddressRequest, DTOs.Shopping.AddressInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Label, source => source.Label)
            .Map(destination => destination.RecipientName, source => source.RecipientName)
            .Map(destination => destination.Phone, source => source.Phone)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.StateCode, source => source.StateCode)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.IsDefault, source => source.IsDefault);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.UpdateAddressRequest, DTOs.Shopping.AddressInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Label, source => source.Label)
            .Map(destination => destination.RecipientName, source => source.RecipientName)
            .Map(destination => destination.Phone, source => source.Phone)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.StateCode, source => source.StateCode)
            .Map(destination => destination.DeliveryInstructions, source => source.DeliveryInstructions)
            .Map(destination => destination.IsDefault, source => source.IsDefault);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.ForgotPasswordForgotPasswordRequest, DTOs.Auth.ForgotPasswordInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.ResetPasswordResetPasswordRequest, DTOs.Auth.ResetPasswordInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Token, source => source.Token)
            .Map(destination => destination.NewPassword, source => source.NewPassword);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.ChangePasswordChangePasswordRequest, DTOs.Auth.ChangePasswordInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CurrentPassword, source => source.CurrentPassword)
            .Map(destination => destination.NewPassword, source => source.NewPassword);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.RegisterRegisterRequest, DTOs.Auth.RegisterInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Password, source => source.Password)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.LoginLoginRequest, DTOs.Auth.LoginInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Password, source => source.Password);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.RefreshRefreshTokenRequest, DTOs.Auth.RefreshTokenInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RefreshToken, source => source.RefreshToken);

        // Tax mappings
        config.NewConfig<RequestModels.Put.Tax.SetBranchTaxRequest, DTOs.Tax.BranchTaxInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Gstin, source => source.Gstin)
            .Map(destination => destination.DeliveryGstRate, source => source.DeliveryGstRate)
            .Map(destination => destination.DeliverySacCode, source => source.DeliverySacCode)
            .Map(destination => destination.UseUtgst, source => source.UseUtgst);

        // Catalog mappings
        config.NewConfig<RequestModels.Get.Catalog.ProductsProductPageRequest, DTOs.Catalog.ProductPageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.Query, source => source.Query)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.CategoryId, source => source.CategoryId)
            .Map(destination => destination.MinimumPrice, source => source.MinimumPrice)
            .Map(destination => destination.MaximumPrice, source => source.MaximumPrice)
            .Map(destination => destination.AvailableOnly, source => source.AvailableOnly);

        // Paging mappings
        config.NewConfig<PageResult<Entities.Catalog.Product>, PageResult<DTOs.Catalog.Product>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Paging mappings
        config.NewConfig<PageResult<DTOs.Catalog.Product>, PageResult<Responses.Get.Catalog.ProductResponse>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Orders mappings
        config.NewConfig<RequestModels.Get.Orders.MineOrderPageRequest, DTOs.Orders.OrderPageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.Query, source => source.Query)
            .Map(destination => destination.Status, source => source.Status);

        // Paging mappings
        config.NewConfig<PageResult<Entities.Orders.OrderSummary>, PageResult<DTOs.Orders.OrderSummary>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Paging mappings
        config.NewConfig<PageResult<DTOs.Orders.OrderSummary>, PageResult<Responses.Get.Orders.OrderSummaryResponse>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Orders mappings
        config.NewConfig<RequestModels.Get.Orders.OrdersOrderPageRequest, DTOs.Orders.OrderPageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.Query, source => source.Query)
            .Map(destination => destination.Status, source => source.Status);

        // Paging mappings
        config.NewConfig<PageResult<Entities.Orders.OrderLookupResult>, PageResult<DTOs.Orders.OrderLookupResult>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Paging mappings
        config.NewConfig<PageResult<DTOs.Orders.OrderLookupResult>, PageResult<Responses.Get.Orders.OrderLookupResultResponse>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Paging mappings
        config.NewConfig<PageResult<Entities.Marketplace.ShopMemberCandidate>, PageResult<DTOs.Marketplace.ShopMemberCandidate>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Paging mappings
        config.NewConfig<PageResult<DTOs.Marketplace.ShopMemberCandidate>, PageResult<Responses.Get.Marketplace.ShopMemberCandidateResponse>>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Items, source => source.Items)
            .Map(destination => destination.Page, source => source.Page)
            .Map(destination => destination.PageSize, source => source.PageSize)
            .Map(destination => destination.HasMore, source => source.HasMore);

        // Shopping mappings
        config.NewConfig<RequestModels.Post.Shopping.AddItemCartItemRequest, DTOs.Shopping.CartItemInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.UpdateItemCartItemRequest, DTOs.Shopping.CartItemInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Catalog mappings
        config.NewConfig<RequestModels.Post.Catalog.CreateCategoryRequest, DTOs.Catalog.CategoryInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.ParentCategoryId, source => source.ParentCategoryId)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Catalog mappings
        config.NewConfig<RequestModels.Put.Catalog.UpdateCategoryRequest, DTOs.Catalog.CategoryInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.ParentCategoryId, source => source.ParentCategoryId)
            .Map(destination => destination.IsActive, source => source.IsActive)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Catalog mappings
        config.NewConfig<RequestModels.Put.Catalog.SetActivationCategoryActivationRequest, DTOs.Catalog.CategoryActivationInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Orders mappings
        config.NewConfig<RequestModels.Get.Orders.GetDirectOffersDirectPurchaseRequest, DTOs.Orders.DirectPurchaseInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Shopping mappings
        config.NewConfig<RequestModels.Post.Shopping.CreateCouponRequest, DTOs.Shopping.CouponInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.UsageLimit, source => source.UsageLimit)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.UpdateCouponRequest, DTOs.Shopping.CouponInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Code, source => source.Code)
            .Map(destination => destination.DiscountType, source => source.DiscountType)
            .Map(destination => destination.DiscountValue, source => source.DiscountValue)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.UsageLimit, source => source.UsageLimit)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<RequestModels.Post.Marketplace.CreateZoneDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.UpdateZoneDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.DeliveryFee, source => source.DeliveryFee)
            .Map(destination => destination.MinimumOrder, source => source.MinimumOrder)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<RequestModels.Post.Marketplace.CreateSlotDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.UpdateSlotDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.StartsAt, source => source.StartsAt)
            .Map(destination => destination.EndsAt, source => source.EndsAt)
            .Map(destination => destination.Capacity, source => source.Capacity)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CreateDisputeRequest, DTOs.Orders.DisputeInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Reason, source => source.Reason);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.ResolveDisputeResolutionRequest, DTOs.Orders.DisputeResolutionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution);

        // Inventory mappings
        config.NewConfig<RequestModels.Put.Inventory.SetReorderLevelReorderLevelRequest, DTOs.Inventory.ReorderLevelInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReorderLevel, source => source.ReorderLevel);

        // Inventory mappings
        config.NewConfig<RequestModels.Post.Inventory.AdjustInventoryAdjustmentRequest, DTOs.Inventory.InventoryAdjustmentInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Notes, source => source.Notes);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.SetShopLoyaltyParticipationRequest, DTOs.Shopping.LoyaltyParticipationInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Enabled, source => source.Enabled);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.ConfirmRevisionBalanceRequest, DTOs.Orders.RevisionBalanceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReceiptReference, source => source.ReceiptReference)
            .Map(destination => destination.Amount, source => source.Amount);

        // Validation mappings
        config.NewConfig<RequestModels.Get.Validation.SearchLookupRequest, DTOs.Validation.LookupInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Query, source => source.Query);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.ConfirmCashPaymentCashPaymentConfirmationRequest, DTOs.Orders.CashPaymentConfirmationInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReceiptReference, source => source.ReceiptReference);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.VerifyRazorpayPaymentRazorpayVerificationRequest, DTOs.Orders.RazorpayVerificationInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RazorpayOrderId, source => source.RazorpayOrderId)
            .Map(destination => destination.RazorpayPaymentId, source => source.RazorpayPaymentId)
            .Map(destination => destination.RazorpaySignature, source => source.RazorpaySignature);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutCheckoutRequest, DTOs.Orders.CheckoutInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.SelectedProductVariantIds, source => source.SelectedProductVariantIds)
            .Map(destination => destination.AddressId, source => source.AddressId)
            .Map(destination => destination.Shops, source => source.Shops)
            .Map(destination => destination.SubstitutionPreferences, source => source.SubstitutionPreferences)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutCheckoutShopCheckoutSelectionRequest, DTOs.Orders.ShopCheckoutSelectionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.DeliverySlotId, source => source.DeliverySlotId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutCheckoutCheckoutItemSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Preference, source => source.Preference)
            .Map(destination => destination.MaximumUnitPrice, source => source.MaximumUnitPrice);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewCheckoutRequest, DTOs.Orders.CheckoutInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.SelectedProductVariantIds, source => source.SelectedProductVariantIds)
            .Map(destination => destination.AddressId, source => source.AddressId)
            .Map(destination => destination.Shops, source => source.Shops)
            .Map(destination => destination.SubstitutionPreferences, source => source.SubstitutionPreferences)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewCheckoutShopCheckoutSelectionRequest, DTOs.Orders.ShopCheckoutSelectionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.DeliverySlotId, source => source.DeliverySlotId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewCheckoutCheckoutItemSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Preference, source => source.Preference)
            .Map(destination => destination.MaximumUnitPrice, source => source.MaximumUnitPrice);

        // Orders mappings
        config.NewConfig<RequestModels.Get.Orders.GetDirectItemDirectPurchaseRequest, DTOs.Orders.DirectPurchaseInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewDirectDirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.SelectedProductVariantIds, source => source.SelectedProductVariantIds)
            .Map(destination => destination.AddressId, source => source.AddressId)
            .Map(destination => destination.Shops, source => source.Shops)
            .Map(destination => destination.SubstitutionPreferences, source => source.SubstitutionPreferences)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.Item, source => source.Item);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewDirectDirectCheckoutShopCheckoutSelectionRequest, DTOs.Orders.ShopCheckoutSelectionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.DeliverySlotId, source => source.DeliverySlotId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Preference, source => source.Preference)
            .Map(destination => destination.MaximumUnitPrice, source => source.MaximumUnitPrice);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.PreviewDirectDirectCheckoutDirectPurchaseRequest, DTOs.Orders.DirectPurchaseInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RewardPoints, source => source.RewardPoints)
            .Map(destination => destination.RequestId, source => source.RequestId)
            .Map(destination => destination.SelectedProductVariantIds, source => source.SelectedProductVariantIds)
            .Map(destination => destination.AddressId, source => source.AddressId)
            .Map(destination => destination.Shops, source => source.Shops)
            .Map(destination => destination.SubstitutionPreferences, source => source.SubstitutionPreferences)
            .Map(destination => destination.CouponCode, source => source.CouponCode)
            .Map(destination => destination.PaymentMethod, source => source.PaymentMethod)
            .Map(destination => destination.Item, source => source.Item);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutShopCheckoutSelectionRequest, DTOs.Orders.ShopCheckoutSelectionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.BranchId, source => source.BranchId)
            .Map(destination => destination.DeliverySlotId, source => source.DeliverySlotId)
            .Map(destination => destination.DeliveryDate, source => source.DeliveryDate);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Preference, source => source.Preference)
            .Map(destination => destination.MaximumUnitPrice, source => source.MaximumUnitPrice);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutDirectPurchaseRequest, DTOs.Orders.DirectPurchaseInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.SetProductAlertRequest, DTOs.Shopping.ProductAlertInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.StockAlert, source => source.StockAlert)
            .Map(destination => destination.PriceAlert, source => source.PriceAlert)
            .Map(destination => destination.TargetPrice, source => source.TargetPrice);

        // Catalog mappings
        config.NewConfig<RequestModels.Post.Catalog.CreateProductImageRequest, DTOs.Catalog.ProductImageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.AltText, source => source.AltText)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Catalog mappings
        config.NewConfig<RequestModels.Put.Catalog.UpdateProductImageRequest, DTOs.Catalog.ProductImageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ImageUrl, source => source.ImageUrl)
            .Map(destination => destination.AltText, source => source.AltText)
            .Map(destination => destination.SortOrder, source => source.SortOrder);

        // Catalog mappings
        config.NewConfig<RequestModels.Post.Catalog.CreateProductCreateRequest, DTOs.Catalog.ProductCreateInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.CategoryId, source => source.CategoryId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode);

        // Catalog mappings
        config.NewConfig<RequestModels.Put.Catalog.UpdateProductUpdateRequest, DTOs.Catalog.ProductUpdateInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CategoryId, source => source.CategoryId)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.Origin, source => source.Origin)
            .Map(destination => destination.Season, source => source.Season)
            .Map(destination => destination.Grade, source => source.Grade)
            .Map(destination => destination.PackedOn, source => source.PackedOn)
            .Map(destination => destination.StorageInstructions, source => source.StorageInstructions)
            .Map(destination => destination.CertificationName, source => source.CertificationName)
            .Map(destination => destination.CertificationReference, source => source.CertificationReference)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Tax mappings
        config.NewConfig<RequestModels.Put.Tax.SetProductTaxRequest, DTOs.Tax.ProductTaxInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode);

        // Catalog mappings
        config.NewConfig<RequestModels.Post.Catalog.CreateProductVariantRequest, DTOs.Catalog.ProductVariantInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsDefault, source => source.IsDefault)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Catalog mappings
        config.NewConfig<RequestModels.Put.Catalog.UpdateProductVariantRequest, DTOs.Catalog.ProductVariantInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.SKU, source => source.SKU)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.UnitQuantity, source => source.UnitQuantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.CurrencyCode, source => source.CurrencyCode)
            .Map(destination => destination.IsDefault, source => source.IsDefault)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Support mappings
        config.NewConfig<RequestModels.Put.Support.ResolveQualityResolutionRequest, DTOs.Support.QualityResolutionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Resolution, source => source.Resolution)
            .Map(destination => destination.Note, source => source.Note);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CreateRequestRefundRequest, DTOs.Orders.RefundInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Amount, source => source.Amount)
            .Map(destination => destination.Reason, source => source.Reason);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.SettleRefundSettlementRequest, DTOs.Orders.RefundSettlementInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.GatewayReference, source => source.GatewayReference);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.SavePolicyReturnPolicyRequest, DTOs.Orders.ReturnPolicyInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CanEdit, source => source.CanEdit)
            .Map(destination => destination.ShopId, source => source.ShopId)
            .Map(destination => destination.Enabled, source => source.Enabled)
            .Map(destination => destination.WindowDays, source => source.WindowDays)
            .Map(destination => destination.Instructions, source => source.Instructions)
            .Map(destination => destination.Rules, source => source.Rules)
            .Map(destination => destination.ProductIds, source => source.ProductIds);

        // Orders mappings
        config.NewConfig<RequestModels.Post.Orders.CreateRequestReturnCreateRequest, DTOs.Orders.ReturnCreateInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.Reason, source => source.Reason);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.UpdateReturnUpdateRequest, DTOs.Orders.ReturnUpdateInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note);

        // Reviews mappings
        config.NewConfig<RequestModels.Put.Reviews.ResolveReviewReportResolutionRequest, DTOs.Reviews.ReviewReportResolutionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Resolution, source => source.Resolution);

        // Reviews mappings
        config.NewConfig<RequestModels.Put.Reviews.SubmitProductReviewRequest, DTOs.Reviews.ProductReviewInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Rating, source => source.Rating)
            .Map(destination => destination.Comment, source => source.Comment);

        // Reviews mappings
        config.NewConfig<RequestModels.Post.Reviews.ReportReviewReportRequest, DTOs.Reviews.ReviewReportInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Reason, source => source.Reason);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.SetShipmentTrackingRequest, DTOs.Orders.ShipmentTrackingInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.CarrierName, source => source.CarrierName)
            .Map(destination => destination.TrackingReference, source => source.TrackingReference)
            .Map(destination => destination.TrackingUrl, source => source.TrackingUrl)
            .Map(destination => destination.DeliveryException, source => source.DeliveryException)
            .Map(destination => destination.DeliveryConfirmation, source => source.DeliveryConfirmation);

        // Marketplace mappings
        config.NewConfig<RequestModels.Post.Marketplace.CreateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.Latitude, source => source.Latitude)
            .Map(destination => destination.Longitude, source => source.Longitude)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.UpdateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.AddressLine, source => source.AddressLine)
            .Map(destination => destination.City, source => source.City)
            .Map(destination => destination.PostalCode, source => source.PostalCode)
            .Map(destination => destination.Latitude, source => source.Latitude)
            .Map(destination => destination.Longitude, source => source.Longitude)
            .Map(destination => destination.IsActive, source => source.IsActive);

        // Validation mappings
        config.NewConfig<RequestModels.Get.Validation.SearchCandidatesLookupRequest, DTOs.Validation.LookupInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Query, source => source.Query);

        // Marketplace mappings
        config.NewConfig<RequestModels.Post.Marketplace.AddShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.RoleName, source => source.RoleName);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.UpdateShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.UserId, source => source.UserId)
            .Map(destination => destination.RoleName, source => source.RoleName);

        // Orders mappings
        config.NewConfig<RequestModels.Put.Orders.UpdateStatusOrderStatusRequest, DTOs.Orders.OrderStatusInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.Note, source => source.Note)
            .Map(destination => destination.CustomerNote, source => source.CustomerNote);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.SetShoppingPreferenceRequest, DTOs.Shopping.ShoppingPreferenceInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.RecommendationsEnabled, source => source.RecommendationsEnabled);

        // Marketplace mappings
        config.NewConfig<RequestModels.Post.Marketplace.CreateShopRequest, DTOs.Marketplace.ShopInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.Description, source => source.Description);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.UpdateShopRequest, DTOs.Marketplace.ShopInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name)
            .Map(destination => destination.Slug, source => source.Slug)
            .Map(destination => destination.Description, source => source.Description);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.SetStatusShopStatusRequest, DTOs.Marketplace.ShopStatusInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status);

        // Marketplace mappings
        config.NewConfig<RequestModels.Put.Marketplace.SetPlatformFeePlatformFeeRequest, DTOs.Marketplace.PlatformFeeInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.PlatformFeePercent, source => source.PlatformFeePercent);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.CreateCreateSuperUserRequest, DTOs.Auth.CreateSuperUserInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Password, source => source.Password)
            .Map(destination => destination.DisplayName, source => source.DisplayName);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.BootstrapCreateSuperUserRequest, DTOs.Auth.CreateSuperUserInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Password, source => source.Password)
            .Map(destination => destination.DisplayName, source => source.DisplayName);

        // Support mappings
        config.NewConfig<RequestModels.Post.Support.CreateSupportCreateRequest, DTOs.Support.SupportCreateInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.IssueType, source => source.IssueType)
            .Map(destination => destination.AffectedQuantity, source => source.AffectedQuantity)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.Subject, source => source.Subject)
            .Map(destination => destination.Message, source => source.Message);

        // Support mappings
        config.NewConfig<RequestModels.Post.Support.ReplySupportMessageRequest, DTOs.Support.SupportMessageInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Body, source => source.Body);

        // Support mappings
        config.NewConfig<RequestModels.Put.Support.SetStatusSupportStatusRequest, DTOs.Support.SupportStatusInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Status, source => source.Status);

        // Auth mappings
        config.NewConfig<RequestModels.Post.Auth.CreateCreateManagedUserRequest, DTOs.Auth.CreateManagedUserInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.Password, source => source.Password)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber)
            .Map(destination => destination.RoleName, source => source.RoleName);

        // Auth mappings
        config.NewConfig<RequestModels.Put.Auth.UpdateUpdateManagedUserRequest, DTOs.Auth.UpdateManagedUserInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.SetWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReminderOn, source => source.ReminderOn)
            .Map(destination => destination.RepeatDays, source => source.RepeatDays);

        // Shopping mappings
        config.NewConfig<RequestModels.Post.Shopping.CompleteWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.ReminderOn, source => source.ReminderOn)
            .Map(destination => destination.RepeatDays, source => source.RepeatDays);

        // Shopping mappings
        config.NewConfig<RequestModels.Post.Shopping.CreateWishlistRequest, DTOs.Shopping.WishlistInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.UpdateWishlistRequest, DTOs.Shopping.WishlistInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Name, source => source.Name);

        // Shopping mappings
        config.NewConfig<RequestModels.Put.Shopping.UpdateItemQuantityWishlistItemRequest, DTOs.Shopping.WishlistItemInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Quantity, source => source.Quantity);

        // Substitution proposal and decision contracts

        config.NewConfig<Entities.Orders.SubstitutionProposal, DTOs.Orders.SubstitutionProposal>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.OriginalProductName, source => source.OriginalProductName)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.PreviousGrandTotal, source => source.PreviousGrandTotal)
            .Map(destination => destination.ProposedGrandTotal, source => source.ProposedGrandTotal)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DecidedOn, source => source.DecidedOn);

        config.NewConfig<DTOs.Orders.SubstitutionProposal, Responses.Get.Orders.SubstitutionProposalResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.ShopOrderId, source => source.ShopOrderId)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.OriginalProductName, source => source.OriginalProductName)
            .Map(destination => destination.ProductName, source => source.ProductName)
            .Map(destination => destination.UnitName, source => source.UnitName)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.UnitPrice, source => source.UnitPrice)
            .Map(destination => destination.PreviousGrandTotal, source => source.PreviousGrandTotal)
            .Map(destination => destination.ProposedGrandTotal, source => source.ProposedGrandTotal)
            .Map(destination => destination.GstRate, source => source.GstRate)
            .Map(destination => destination.HsnCode, source => source.HsnCode)
            .Map(destination => destination.Reason, source => source.Reason)
            .Map(destination => destination.Status, source => source.Status)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.DecidedOn, source => source.DecidedOn);

        config.NewConfig<RequestModels.Post.Orders.ProposeSubstitutionRequest, DTOs.Orders.SubstitutionProposalInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Quantity, source => source.Quantity)
            .Map(destination => destination.OrderItemId, source => source.OrderItemId)
            .Map(destination => destination.ProductVariantId, source => source.ProductVariantId)
            .Map(destination => destination.Reason, source => source.Reason);

        config.NewConfig<RequestModels.Put.Orders.DecideSubstitutionRequest, DTOs.Orders.SubstitutionDecisionInput>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Approve, source => source.Approve);
    }
}
