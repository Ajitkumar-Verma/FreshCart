using DeleteDTOs = FreshCart.Common.Requests.Delete;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Mapping;

/// <summary>Central mapping rules, grouped by domain with explicit destination fields.</summary>
public sealed class ProfileMapper : Profile
{
    /// <summary>Defines request, persistence, application and public response mappings.</summary>
    public ProfileMapper()
    {
        AllowNullCollections = true;

        // Auditing mappings
        CreateMap<Entities.Auditing.AuditLogEntry, DTOs.Auditing.AuditLogEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ActorUserId, options => options.MapFrom(source => source.ActorUserId))
            .ForMember(destination => destination.ActorName, options => options.MapFrom(source => source.ActorName))
            .ForMember(destination => destination.EntityDisplayName, options => options.MapFrom(source => source.EntityDisplayName))
            .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action))
            .ForMember(destination => destination.EntityName, options => options.MapFrom(source => source.EntityName))
            .ForMember(destination => destination.EntityId, options => options.MapFrom(source => source.EntityId))
            .ForMember(destination => destination.Details, options => options.MapFrom(source => source.Details))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Auditing.AuditLogEntry, ResponseDTOs.Get.Auditing.AuditLogEntryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ActorUserId, options => options.MapFrom(source => source.ActorUserId))
            .ForMember(destination => destination.ActorName, options => options.MapFrom(source => source.ActorName))
            .ForMember(destination => destination.EntityDisplayName, options => options.MapFrom(source => source.EntityDisplayName))
            .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action))
            .ForMember(destination => destination.EntityName, options => options.MapFrom(source => source.EntityName))
            .ForMember(destination => destination.EntityId, options => options.MapFrom(source => source.EntityId))
            .ForMember(destination => destination.Details, options => options.MapFrom(source => source.Details))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        // Auth mappings
        CreateMap<DTOs.Auth.Authentication, ResponseDTOs.Get.Auth.AuthResponse>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.Roles, options => options.MapFrom(source => source.Roles))
            .ForMember(destination => destination.AccessToken, options => options.MapFrom(source => source.AccessToken))
            .ForMember(destination => destination.ExpiresAtUtc, options => options.MapFrom(source => source.ExpiresAtUtc))
            .ForMember(destination => destination.RefreshToken, options => options.MapFrom(source => source.RefreshToken))
            .ForMember(destination => destination.RefreshTokenExpiresAtUtc, options => options.MapFrom(source => source.RefreshTokenExpiresAtUtc));

        CreateMap<Entities.Auth.UserAccount, DTOs.Auth.TokenSubject>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.SecurityStamp, options => options.MapFrom(source => source.SecurityStamp));

        CreateMap<Entities.Auth.UserAccount, DTOs.Auth.AccountEmailRecipient>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.EmailConfirmed, options => options.MapFrom(source => source.EmailConfirmed));

        CreateMap<Entities.Auth.ManagedUserRecord, DTOs.Auth.ManagedUser>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.HasProfilePicture, options => options.MapFrom(source => source.HasProfilePicture))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn))
            .ForMember(destination => destination.Roles, options => options.Ignore());

        CreateMap<Entities.Auth.ManagedUserPageRecord, DTOs.Auth.ManagedUser>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.HasProfilePicture, options => options.MapFrom(source => source.HasProfilePicture))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn))
            .ForMember(destination => destination.Roles, options => options.Ignore());

        CreateMap<GetDTOs.Auth.SearchUsersRequest, DTOs.Auth.UserPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Role, options => options.MapFrom(source => source.Role));

        CreateMap<PageResult<DTOs.Auth.ManagedUser>, PageResult<ResponseDTOs.Get.Auth.ManagedUserResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<DTOs.Auth.ManagedUser, ResponseDTOs.Get.Auth.ManagedUserResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.HasProfilePicture, options => options.MapFrom(source => source.HasProfilePicture))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn))
            .ForMember(destination => destination.Roles, options => options.MapFrom(source => source.Roles));

        CreateMap<Entities.Auth.EmailVerificationStatus, DTOs.Auth.EmailVerificationStatus>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Verified, options => options.MapFrom(source => source.Verified))
            .ForMember(destination => destination.CanSend, options => options.MapFrom(source => source.CanSend));

        CreateMap<DTOs.Auth.EmailVerificationStatus, ResponseDTOs.Get.Auth.EmailVerificationStatusResponse>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Verified, options => options.MapFrom(source => source.Verified))
            .ForMember(destination => destination.CanSend, options => options.MapFrom(source => source.CanSend));

        CreateMap<Entities.Auth.VerificationSendResult, DTOs.Auth.VerificationSendResult>(MemberList.Destination)
            .ForMember(destination => destination.Sent, options => options.MapFrom(source => source.Sent));

        CreateMap<DTOs.Auth.VerificationSendResult, ResponseDTOs.Get.Auth.VerificationSendResultResponse>(MemberList.Destination)
            .ForMember(destination => destination.Sent, options => options.MapFrom(source => source.Sent));

        CreateMap<Entities.Auth.VerificationResult, DTOs.Auth.VerificationResult>(MemberList.Destination)
            .ForMember(destination => destination.Verified, options => options.MapFrom(source => source.Verified));

        CreateMap<DTOs.Auth.VerificationResult, ResponseDTOs.Get.Auth.VerificationResultResponse>(MemberList.Destination)
            .ForMember(destination => destination.Verified, options => options.MapFrom(source => source.Verified));

        CreateMap<Entities.Auth.AccountSession, DTOs.Auth.AccountSession>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.LastRenewedOn, options => options.MapFrom(source => source.LastRenewedOn))
            .ForMember(destination => destination.ExpiresAt, options => options.MapFrom(source => source.ExpiresAt))
            .ForMember(destination => destination.IsCurrent, options => options.MapFrom(source => source.IsCurrent));

        CreateMap<DTOs.Auth.AccountSession, ResponseDTOs.Get.Auth.AccountSessionResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.LastRenewedOn, options => options.MapFrom(source => source.LastRenewedOn))
            .ForMember(destination => destination.ExpiresAt, options => options.MapFrom(source => source.ExpiresAt))
            .ForMember(destination => destination.IsCurrent, options => options.MapFrom(source => source.IsCurrent));

        CreateMap<Entities.Auth.SessionRevocationResult, DTOs.Auth.SessionRevocationResult>(MemberList.Destination)
            .ForMember(destination => destination.Revoked, options => options.MapFrom(source => source.Revoked));

        CreateMap<DTOs.Auth.SessionRevocationResult, ResponseDTOs.Get.Auth.SessionRevocationResultResponse>(MemberList.Destination)
            .ForMember(destination => destination.Revoked, options => options.MapFrom(source => source.Revoked));

        CreateMap<PutDTOs.Auth.UpdateProfileRequest, DTOs.Auth.UserProfileInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber));

        CreateMap<DTOs.Auth.UserProfileInput, DTOs.Auth.UpdateManagedUserInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber));

        CreateMap<DTOs.Files.FileContent, ResponseDTOs.Get.Files.FileContentResponse>(MemberList.Destination)
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Size, options => options.MapFrom(source => source.Content.LongLength))
            .ForMember(destination => destination.ContentBase64, options => options.MapFrom(source => Convert.ToBase64String(source.Content)));

        CreateMap<PostDTOs.Files.FileUploadRequest, DTOs.Files.FileContent>(MemberList.Destination)
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Content, options => options.MapFrom(source => Convert.FromBase64String(source.ContentBase64)));

        CreateMap<Entities.Auth.ProfilePicture, DTOs.Files.FileContent>(MemberList.Destination)
            .ForMember(destination => destination.FileName, options => options.Ignore())
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Content, options => options.MapFrom(source => source.Content));

        CreateMap<PostDTOs.Auth.VerifyEmailRequest, DTOs.Auth.VerifyEmailInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Token, options => options.MapFrom(source => source.Token));

        CreateMap<PostDTOs.Auth.ForgotPasswordRequest, DTOs.Auth.ForgotPasswordInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email));

        CreateMap<PostDTOs.Auth.ResetPasswordRequest, DTOs.Auth.ResetPasswordInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Token, options => options.MapFrom(source => source.Token))
            .ForMember(destination => destination.NewPassword, options => options.MapFrom(source => source.NewPassword));

        CreateMap<PostDTOs.Auth.ChangePasswordRequest, DTOs.Auth.ChangePasswordInput>(MemberList.Destination)
            .ForMember(destination => destination.CurrentPassword, options => options.MapFrom(source => source.CurrentPassword))
            .ForMember(destination => destination.NewPassword, options => options.MapFrom(source => source.NewPassword));

        CreateMap<PostDTOs.Auth.RegisterRequest, DTOs.Auth.RegisterInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Password, options => options.MapFrom(source => source.Password))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber));

        CreateMap<PostDTOs.Auth.LoginRequest, DTOs.Auth.LoginInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Password, options => options.MapFrom(source => source.Password));

        CreateMap<PostDTOs.Auth.RefreshTokenRequest, DTOs.Auth.RefreshTokenInput>(MemberList.Destination)
            .ForMember(destination => destination.RefreshToken, options => options.MapFrom(source => source.RefreshToken));

        CreateMap<PostDTOs.Auth.CreateSuperUserRequest, DTOs.Auth.CreateSuperUserInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Password, options => options.MapFrom(source => source.Password))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName));

        CreateMap<PostDTOs.Auth.BootstrapSuperUserRequest, DTOs.Auth.CreateSuperUserInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Password, options => options.MapFrom(source => source.Password))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName));

        CreateMap<PostDTOs.Auth.CreateManagedUserRequest, DTOs.Auth.CreateManagedUserInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.Password, options => options.MapFrom(source => source.Password))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName));

        CreateMap<PutDTOs.Auth.UpdateManagedUserRequest, DTOs.Auth.UpdateManagedUserInput>(MemberList.Destination)
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.PhoneNumber, options => options.MapFrom(source => source.PhoneNumber));

        CreateMap<DeleteDTOs.Auth.AccountRevokeSessionRequest, DTOs.Auth.AccountRevokeSessionInput>(MemberList.Destination)
            .ForMember(destination => destination.SessionId, options => options.MapFrom(source => source.SessionId));

        CreateMap<PutDTOs.Auth.UserEnableShopDeskRequest, DTOs.Auth.UserEnableShopDeskInput>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId));

        CreateMap<DeleteDTOs.Auth.DeleteUserRequest, DTOs.Auth.DeleteUserInput>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId));

        // Catalog mappings
        CreateMap<Entities.Catalog.Product, DTOs.Catalog.Product>(MemberList.Destination)
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.TaxConfigured, options => options.MapFrom(source => source.TaxConfigured))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.CategoryName, options => options.MapFrom(source => source.CategoryName))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.Price, options => options.MapFrom(source => source.Price))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable));

        CreateMap<DTOs.Catalog.Product, ResponseDTOs.Get.Catalog.ProductResponse>(MemberList.Destination)
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.TaxConfigured, options => options.MapFrom(source => source.TaxConfigured))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.CategoryName, options => options.MapFrom(source => source.CategoryName))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.Price, options => options.MapFrom(source => source.Price))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable));

        CreateMap<Entities.Catalog.Category, DTOs.Catalog.Category>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ParentCategoryId, options => options.MapFrom(source => source.ParentCategoryId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder))
            .ForMember(destination => destination.IsDeleted, options => options.MapFrom(source => source.IsDeleted));

        CreateMap<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ParentCategoryId, options => options.MapFrom(source => source.ParentCategoryId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder))
            .ForMember(destination => destination.IsDeleted, options => options.MapFrom(source => source.IsDeleted));

        CreateMap<Entities.Catalog.ProductImage, DTOs.Catalog.ProductImage>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<DTOs.Catalog.ProductImage, ResponseDTOs.Get.Catalog.ProductImageResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<Entities.Catalog.ProductVariant, DTOs.Catalog.ProductVariant>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Catalog.ProductVariant, ResponseDTOs.Get.Catalog.ProductVariantResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<GetDTOs.Catalog.SearchProductsRequest, DTOs.Catalog.ProductPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId))
            .ForMember(destination => destination.MinimumPrice, options => options.MapFrom(source => source.MinimumPrice))
            .ForMember(destination => destination.MaximumPrice, options => options.MapFrom(source => source.MaximumPrice))
            .ForMember(destination => destination.AvailableOnly, options => options.MapFrom(source => source.AvailableOnly))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction));

        CreateMap<GetDTOs.Catalog.SearchManagedProductsRequest, DTOs.Catalog.ManagedProductPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId));

        CreateMap<GetDTOs.Inventory.SearchInventoryRequest, DTOs.Inventory.InventoryPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.LowStockOnly, options => options.MapFrom(source => source.LowStockOnly));

        CreateMap<PageResult<DTOs.Catalog.Category>, PageResult<ResponseDTOs.Get.Catalog.CategoryResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Inventory.InventoryItem>, PageResult<ResponseDTOs.Get.Inventory.InventoryItemResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Reviews.ProductReview>, PageResult<ResponseDTOs.Get.Reviews.ProductReviewResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Reviews.ProductReviewReport>, PageResult<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Reviews.ProductReviewSummary, DTOs.Reviews.ProductReviewSummary>(MemberList.Destination)
            .ForMember(destination => destination.ReviewCount, options => options.MapFrom(source => source.ReviewCount))
            .ForMember(destination => destination.AverageRating, options => options.MapFrom(source => source.AverageRating));

        CreateMap<DTOs.Reviews.ProductReviewSummary, ResponseDTOs.Get.Reviews.ProductReviewSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.ReviewCount, options => options.MapFrom(source => source.ReviewCount))
            .ForMember(destination => destination.AverageRating, options => options.MapFrom(source => source.AverageRating));

        CreateMap<PageResult<Entities.Catalog.Product>, PageResult<DTOs.Catalog.Product>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Catalog.Product>, PageResult<ResponseDTOs.Get.Catalog.ProductResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PostDTOs.Catalog.CreateCategoryRequest, DTOs.Catalog.CategoryInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.ParentCategoryId, options => options.MapFrom(source => source.ParentCategoryId))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<PutDTOs.Catalog.UpdateCategoryRequest, DTOs.Catalog.CategoryInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.ParentCategoryId, options => options.MapFrom(source => source.ParentCategoryId))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<PutDTOs.Catalog.SetCategoryActivationRequest, DTOs.Catalog.CategoryActivationInput>(MemberList.Destination)
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PostDTOs.Catalog.CreateProductImageRequest, DTOs.Catalog.ProductImageInput>(MemberList.Destination)
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<PostDTOs.Catalog.ProductImageUploadRequest, DTOs.Catalog.ProductImageUpload>(MemberList.Destination)
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Content, options => options.MapFrom(source => Convert.FromBase64String(source.ContentBase64)))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<PutDTOs.Catalog.UpdateProductImageRequest, DTOs.Catalog.ProductImageInput>(MemberList.Destination)
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<PostDTOs.Catalog.CreateProductRequest, DTOs.Catalog.ProductCreateInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<PutDTOs.Catalog.UpdateProductRequest, DTOs.Catalog.ProductUpdateInput>(MemberList.Destination)
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PostDTOs.Catalog.CreateProductVariantRequest, DTOs.Catalog.ProductVariantInput>(MemberList.Destination)
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Catalog.UpdateProductVariantRequest, DTOs.Catalog.ProductVariantInput>(MemberList.Destination)
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Catalog.ProductCreateInput, Entities.Catalog.ProductFreshnessDetails>(MemberList.Destination)
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Origin) ? null : source.Origin.Trim()))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Season) ? null : source.Season.Trim()))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Grade) ? null : source.Grade.Trim()))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn.HasValue ? source.PackedOn.Value.Date : (DateTime?)null))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.StorageInstructions) ? null : source.StorageInstructions.Trim()))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.CertificationName) ? null : source.CertificationName.Trim()))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.CertificationReference) ? null : source.CertificationReference.Trim()));

        CreateMap<DTOs.Catalog.ProductUpdateInput, Entities.Catalog.ProductFreshnessDetails>(MemberList.Destination)
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Origin) ? null : source.Origin.Trim()))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Season) ? null : source.Season.Trim()))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Grade) ? null : source.Grade.Trim()))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn.HasValue ? source.PackedOn.Value.Date : (DateTime?)null))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.StorageInstructions) ? null : source.StorageInstructions.Trim()))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.CertificationName) ? null : source.CertificationName.Trim()))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.CertificationReference) ? null : source.CertificationReference.Trim()));

        CreateMap<DTOs.Catalog.ProductVariantInput, Entities.Catalog.ProductVariant>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ProductId, options => options.Ignore())
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU.Trim().ToUpperInvariant()))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName.Trim()))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode.Trim().ToUpperInvariant()))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Catalog.ProductImageInput, Entities.Catalog.ProductImage>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ProductId, options => options.Ignore())
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl.Trim()))
            .ForMember(destination => destination.AltText, options => options.MapFrom(source => source.AltText == null ? null : source.AltText.Trim()))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder));

        CreateMap<DTOs.Catalog.CategoryInput, Entities.Catalog.Category>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name.Trim()))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug.Trim().ToLowerInvariant()))
            .ForMember(destination => destination.ParentCategoryId, options => options.MapFrom(source => source.ParentCategoryId))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.SortOrder, options => options.MapFrom(source => source.SortOrder))
            .ForMember(destination => destination.IsDeleted, options => options.Ignore())
            .ForMember(destination => destination.TotalCount, options => options.Ignore());

        CreateMap<DeleteDTOs.Catalog.DeleteProductVariantRequest, DTOs.Catalog.DeleteProductVariantInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.VariantId, options => options.MapFrom(source => source.VariantId));

        CreateMap<DeleteDTOs.Catalog.DeleteProductRequest, DTOs.Catalog.DeleteProductInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId));

        CreateMap<DeleteDTOs.Catalog.DeleteProductImageRequest, DTOs.Catalog.DeleteProductImageInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageId, options => options.MapFrom(source => source.ImageId));

        CreateMap<PutDTOs.Catalog.RestoreCategoryRequest, DTOs.Catalog.RestoreCategoryInput>(MemberList.Destination)
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId));

        CreateMap<DeleteDTOs.Catalog.DeleteCategoryRequest, DTOs.Catalog.DeleteCategoryInput>(MemberList.Destination)
            .ForMember(destination => destination.CategoryId, options => options.MapFrom(source => source.CategoryId));

        // Inventory mappings
        CreateMap<Entities.Inventory.InventoryItem, DTOs.Inventory.InventoryItem>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.VariantName, options => options.MapFrom(source => source.VariantName))
            .ForMember(destination => destination.QuantityOnHand, options => options.MapFrom(source => source.QuantityOnHand))
            .ForMember(destination => destination.ReorderLevel, options => options.MapFrom(source => source.ReorderLevel))
            .ForMember(destination => destination.IsLowStock, options => options.MapFrom(source => source.IsLowStock));

        CreateMap<DTOs.Inventory.InventoryItem, ResponseDTOs.Get.Inventory.InventoryItemResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.VariantName, options => options.MapFrom(source => source.VariantName))
            .ForMember(destination => destination.QuantityOnHand, options => options.MapFrom(source => source.QuantityOnHand))
            .ForMember(destination => destination.ReorderLevel, options => options.MapFrom(source => source.ReorderLevel))
            .ForMember(destination => destination.IsLowStock, options => options.MapFrom(source => source.IsLowStock));

        CreateMap<PutDTOs.Inventory.SetReorderLevelRequest, DTOs.Inventory.ReorderLevelInput>(MemberList.Destination)
            .ForMember(destination => destination.ReorderLevel, options => options.MapFrom(source => source.ReorderLevel));

        CreateMap<PostDTOs.Inventory.AdjustInventoryRequest, DTOs.Inventory.InventoryAdjustmentInput>(MemberList.Destination)
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Notes, options => options.MapFrom(source => source.Notes));

        CreateMap<PostDTOs.Inventory.InventoryCreateRequest, DTOs.Inventory.InventoryCreateInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId));

        // Marketplace mappings
        CreateMap<Entities.Marketplace.ShopMemberCandidate, DTOs.Marketplace.ShopMemberCandidate>(MemberList.Destination)
            .ForMember(destination => destination.ApplicationRoles, options => options.MapFrom(source => source.ApplicationRoles))
            .ForMember(destination => destination.CanUseShopDesk, options => options.MapFrom(source => source.CanUseShopDesk))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email));

        CreateMap<DTOs.Marketplace.ShopMemberCandidate, ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse>(MemberList.Destination)
            .ForMember(destination => destination.ApplicationRoles, options => options.MapFrom(source => source.ApplicationRoles))
            .ForMember(destination => destination.CanUseShopDesk, options => options.MapFrom(source => source.CanUseShopDesk))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.DisplayName, options => options.MapFrom(source => source.DisplayName))
            .ForMember(destination => destination.Email, options => options.MapFrom(source => source.Email));

        CreateMap<Entities.Marketplace.ManagedShopPageRecord, DTOs.Marketplace.Shop>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.OwnerUserId, options => options.MapFrom(source => source.OwnerUserId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.PlatformFeePercent, options => options.MapFrom(source => source.PlatformFeePercent));

        CreateMap<GetDTOs.Marketplace.SearchManagedShopsRequest, DTOs.Marketplace.ManagedShopPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<Entities.Marketplace.ShopBranchPageRecord, DTOs.Marketplace.ShopBranch>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PageResult<DTOs.Marketplace.ShopBranch>, PageResult<ResponseDTOs.Get.Marketplace.ShopBranchResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Marketplace.ShopMembershipPageRecord, DTOs.Marketplace.ShopMembership>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ApplicationRoles, options => options.MapFrom(source => source.ApplicationRoles))
            .ForMember(destination => destination.CanUseShopDesk, options => options.MapFrom(source => source.CanUseShopDesk))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.UserDisplayName, options => options.MapFrom(source => source.UserDisplayName))
            .ForMember(destination => destination.UserEmail, options => options.MapFrom(source => source.UserEmail))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PageResult<DTOs.Marketplace.ShopMembership>, PageResult<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Marketplace.DeliveryZonePageRecord, DTOs.Marketplace.DeliveryZone>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PageResult<DTOs.Marketplace.DeliveryZone>, PageResult<ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Marketplace.DeliverySlotPageRecord, DTOs.Marketplace.DeliverySlot>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PageResult<DTOs.Marketplace.DeliverySlot>, PageResult<ResponseDTOs.Get.Marketplace.DeliverySlotResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Shopping.CouponPageRecord, DTOs.Shopping.Coupon>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PageResult<DTOs.Shopping.Coupon>, PageResult<ResponseDTOs.Get.Shopping.CouponResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Auditing.AuditLogPageRecord, DTOs.Auditing.AuditLogEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ActorUserId, options => options.MapFrom(source => source.ActorUserId))
            .ForMember(destination => destination.ActorName, options => options.MapFrom(source => source.ActorName))
            .ForMember(destination => destination.EntityDisplayName, options => options.MapFrom(source => source.EntityDisplayName))
            .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action))
            .ForMember(destination => destination.EntityName, options => options.MapFrom(source => source.EntityName))
            .ForMember(destination => destination.EntityId, options => options.MapFrom(source => source.EntityId))
            .ForMember(destination => destination.Details, options => options.MapFrom(source => source.Details))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<GetDTOs.Auditing.SearchAuditLogsRequest, DTOs.Auditing.AuditLogPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.ActorUserId, options => options.MapFrom(source => source.ActorUserId))
            .ForMember(destination => destination.EntityName, options => options.MapFrom(source => source.EntityName))
            .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action))
            .ForMember(destination => destination.FromDate, options => options.MapFrom(source => source.FromDate))
            .ForMember(destination => destination.ToDate, options => options.MapFrom(source => source.ToDate));

        CreateMap<PageResult<DTOs.Auditing.AuditLogEntry>, PageResult<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Inventory.LowStockPageRecord, DTOs.Inventory.InventoryItem>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.VariantName, options => options.MapFrom(source => source.VariantName))
            .ForMember(destination => destination.QuantityOnHand, options => options.MapFrom(source => source.QuantityOnHand))
            .ForMember(destination => destination.ReorderLevel, options => options.MapFrom(source => source.ReorderLevel))
            .ForMember(destination => destination.IsLowStock, options => options.MapFrom(source => source.IsLowStock));

        CreateMap<GetDTOs.Validation.SearchActiveRequest, DTOs.Validation.ActivePageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<Entities.Marketplace.DeliveryZone, DTOs.Marketplace.DeliveryZone>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.DeliveryZone, ResponseDTOs.Get.Marketplace.DeliveryZoneResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<Entities.Marketplace.DeliverySlot, DTOs.Marketplace.DeliverySlot>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.DeliverySlot, ResponseDTOs.Get.Marketplace.DeliverySlotResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<Entities.Marketplace.DeliverySlotAvailability, DTOs.Marketplace.DeliverySlotAvailability>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.ReservedCount, options => options.MapFrom(source => source.ReservedCount))
            .ForMember(destination => destination.AvailableCapacity, options => options.Ignore());

        CreateMap<DTOs.Marketplace.DeliverySlotAvailability, ResponseDTOs.Get.Marketplace.DeliverySlotAvailabilityResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.ReservedCount, options => options.MapFrom(source => source.ReservedCount))
            .ForMember(destination => destination.AvailableCapacity, options => options.Ignore());

        CreateMap<Entities.Marketplace.ShopBranch, DTOs.Marketplace.ShopBranch>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.ShopBranch, ResponseDTOs.Get.Marketplace.ShopBranchResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<Entities.Marketplace.ShopMembership, DTOs.Marketplace.ShopMembership>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ApplicationRoles, options => options.MapFrom(source => source.ApplicationRoles))
            .ForMember(destination => destination.CanUseShopDesk, options => options.MapFrom(source => source.CanUseShopDesk))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.UserDisplayName, options => options.MapFrom(source => source.UserDisplayName))
            .ForMember(destination => destination.UserEmail, options => options.MapFrom(source => source.UserEmail))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.ShopMembership, ResponseDTOs.Get.Marketplace.ShopMembershipResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ApplicationRoles, options => options.MapFrom(source => source.ApplicationRoles))
            .ForMember(destination => destination.CanUseShopDesk, options => options.MapFrom(source => source.CanUseShopDesk))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.UserDisplayName, options => options.MapFrom(source => source.UserDisplayName))
            .ForMember(destination => destination.UserEmail, options => options.MapFrom(source => source.UserEmail))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<Entities.Marketplace.ShopPageRecord, DTOs.Marketplace.Shop>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.OwnerUserId, options => options.MapFrom(source => source.OwnerUserId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.PlatformFeePercent, options => options.MapFrom(source => source.PlatformFeePercent));

        CreateMap<PageResult<DTOs.Marketplace.Shop>, PageResult<ResponseDTOs.Get.Marketplace.ShopResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Marketplace.Shop, DTOs.Marketplace.Shop>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.OwnerUserId, options => options.MapFrom(source => source.OwnerUserId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.PlatformFeePercent, options => options.MapFrom(source => source.PlatformFeePercent));

        CreateMap<DTOs.Marketplace.Shop, ResponseDTOs.Get.Marketplace.ShopResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.OwnerUserId, options => options.MapFrom(source => source.OwnerUserId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.PlatformFeePercent, options => options.MapFrom(source => source.PlatformFeePercent));

        CreateMap<PageResult<Entities.Marketplace.ShopMemberCandidate>, PageResult<DTOs.Marketplace.ShopMemberCandidate>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Marketplace.ShopMemberCandidate>, PageResult<ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PostDTOs.Marketplace.CreateDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Marketplace.UpdateDeliveryZoneRequest, DTOs.Marketplace.DeliveryZoneInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PostDTOs.Marketplace.CreateDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(MemberList.Destination)
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Marketplace.UpdateDeliverySlotRequest, DTOs.Marketplace.DeliverySlotInput>(MemberList.Destination)
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PostDTOs.Marketplace.CreateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Marketplace.UpdateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PostDTOs.Marketplace.AddShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName));

        CreateMap<PutDTOs.Marketplace.UpdateShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RoleName, options => options.MapFrom(source => source.RoleName));

        CreateMap<PostDTOs.Marketplace.CreateShopRequest, DTOs.Marketplace.ShopInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description));

        CreateMap<PutDTOs.Marketplace.UpdateShopRequest, DTOs.Marketplace.ShopInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description));

        CreateMap<PutDTOs.Marketplace.SetShopStatusRequest, DTOs.Marketplace.ShopStatusInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<PutDTOs.Marketplace.SetPlatformFeeRequest, DTOs.Marketplace.PlatformFeeInput>(MemberList.Destination)
            .ForMember(destination => destination.PlatformFeePercent, options => options.MapFrom(source => source.PlatformFeePercent));

        CreateMap<DTOs.Marketplace.ShopBranchInput, Entities.Marketplace.ShopBranch>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ShopId, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name.Trim()))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine.Trim()))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City.Trim()))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode.Trim()))
            .ForMember(destination => destination.Latitude, options => options.MapFrom(source => source.Latitude))
            .ForMember(destination => destination.Longitude, options => options.MapFrom(source => source.Longitude))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.DeliveryZoneInput, Entities.Marketplace.DeliveryZone>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ShopBranchId, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name.Trim()))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode.Trim()))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.DeliverySlotInput, Entities.Marketplace.DeliverySlot>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ShopBranchId, options => options.Ignore())
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Capacity, options => options.MapFrom(source => source.Capacity))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Marketplace.ShopInput, Entities.Marketplace.Shop>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name.Trim()))
            .ForMember(destination => destination.Slug, options => options.MapFrom(source => source.Slug.Trim().ToLowerInvariant()))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => string.IsNullOrWhiteSpace(source.Description) ? null : source.Description.Trim()))
            .ForMember(destination => destination.OwnerUserId, options => options.Ignore())
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.PlatformFeePercent, options => options.Ignore());

        CreateMap<DeleteDTOs.Marketplace.DeleteShopRequest, DTOs.Marketplace.DeleteShopInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId));

        CreateMap<DeleteDTOs.Marketplace.DeleteShopMembershipRequest, DTOs.Marketplace.DeleteShopMembershipInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.MembershipId, options => options.MapFrom(source => source.MembershipId));

        CreateMap<DeleteDTOs.Marketplace.DeleteShopBranchRequest, DTOs.Marketplace.DeleteShopBranchInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId));

        CreateMap<DeleteDTOs.Marketplace.DeleteDeliveryZoneRequest, DTOs.Marketplace.DeleteDeliveryZoneInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.ZoneId, options => options.MapFrom(source => source.ZoneId));

        CreateMap<DeleteDTOs.Marketplace.DeleteDeliverySlotRequest, DTOs.Marketplace.DeleteDeliverySlotInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.SlotId, options => options.MapFrom(source => source.SlotId));

        // Notifications mappings
        CreateMap<Entities.Notifications.UserNotificationPageRecord, DTOs.Notifications.UserNotification>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.ReadAt, options => options.MapFrom(source => source.ReadAt))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<GetDTOs.Notifications.SearchNotificationsRequest, DTOs.Notifications.NotificationPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Unread, options => options.MapFrom(source => source.Unread))
            .ForMember(destination => destination.Kind, options => options.MapFrom(source => source.Kind))
            .ForMember(destination => destination.Since, options => options.MapFrom(source => source.Since));

        CreateMap<PageResult<DTOs.Notifications.UserNotification>, PageResult<ResponseDTOs.Get.Notifications.UserNotificationResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Notifications.UserNotification, DTOs.Notifications.UserNotification>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.ReadAt, options => options.MapFrom(source => source.ReadAt))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Notifications.UserNotification, ResponseDTOs.Get.Notifications.UserNotificationResponse>(MemberList.Destination)
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.ReadAt, options => options.MapFrom(source => source.ReadAt))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Notifications.OrderEmail, DTOs.Notifications.OrderEmail>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Recipient, options => options.MapFrom(source => source.Recipient))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Attempts, options => options.MapFrom(source => source.Attempts))
            .ForMember(destination => destination.ManualRetryCount, options => options.MapFrom(source => source.ManualRetryCount))
            .ForMember(destination => destination.LastManualRetryByDisplayName, options => options.MapFrom(source => source.LastManualRetryByDisplayName))
            .ForMember(destination => destination.LastManualRetryOn, options => options.MapFrom(source => source.LastManualRetryOn))
            .ForMember(destination => destination.LeaseToken, options => options.MapFrom(source => source.LeaseToken))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.SentAt, options => options.MapFrom(source => source.SentAt));

        CreateMap<Entities.Notifications.OrderEmailPageRecord, DTOs.Notifications.OrderEmail>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Recipient, options => options.MapFrom(source => source.Recipient))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Attempts, options => options.MapFrom(source => source.Attempts))
            .ForMember(destination => destination.ManualRetryCount, options => options.MapFrom(source => source.ManualRetryCount))
            .ForMember(destination => destination.LastManualRetryByDisplayName, options => options.MapFrom(source => source.LastManualRetryByDisplayName))
            .ForMember(destination => destination.LastManualRetryOn, options => options.MapFrom(source => source.LastManualRetryOn))
            .ForMember(destination => destination.LeaseToken, options => options.MapFrom(source => source.LeaseToken))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.SentAt, options => options.MapFrom(source => source.SentAt));

        CreateMap<DTOs.Notifications.OrderEmail, ResponseDTOs.Get.Notifications.OrderEmailResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Recipient, options => options.MapFrom(source => source.Recipient))
            .ForMember(destination => destination.Title, options => options.MapFrom(source => source.Title))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Attempts, options => options.MapFrom(source => source.Attempts))
            .ForMember(destination => destination.ManualRetryCount, options => options.MapFrom(source => source.ManualRetryCount))
            .ForMember(destination => destination.LastManualRetryByDisplayName, options => options.MapFrom(source => source.LastManualRetryByDisplayName))
            .ForMember(destination => destination.LastManualRetryOn, options => options.MapFrom(source => source.LastManualRetryOn))
            .ForMember(destination => destination.LeaseToken, options => options.MapFrom(source => source.LeaseToken))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.SentAt, options => options.MapFrom(source => source.SentAt));

        CreateMap<PostDTOs.Notifications.OrderEmailsRetryRequest, DTOs.Notifications.OrderEmailsRetryInput>(MemberList.Destination)
            .ForMember(destination => destination.EmailId, options => options.MapFrom(source => source.EmailId));

        CreateMap<PutDTOs.Notifications.NotificationMarkReadRequest, DTOs.Notifications.NotificationMarkReadInput>(MemberList.Destination)
            .ForMember(destination => destination.NotificationId, options => options.MapFrom(source => source.NotificationId));

        CreateMap<DeleteDTOs.Notifications.DeleteNotificationRequest, DTOs.Notifications.DeleteNotificationInput>(MemberList.Destination)
            .ForMember(destination => destination.NotificationId, options => options.MapFrom(source => source.NotificationId));

        // Operations mappings
        CreateMap<Entities.Operations.ReadinessReport, DTOs.Operations.ReadinessReport>(MemberList.Destination)
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready))
            .ForMember(destination => destination.RuntimeVersion, options => options.MapFrom(source => source.RuntimeVersion))
            .ForMember(destination => destination.Checks, options => options.MapFrom(source => source.Checks));

        CreateMap<DTOs.Operations.ReadinessReport, ResponseDTOs.Get.Operations.ReadinessReportResponse>(MemberList.Destination)
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready))
            .ForMember(destination => destination.RuntimeVersion, options => options.MapFrom(source => source.RuntimeVersion))
            .ForMember(destination => destination.Checks, options => options.MapFrom(source => source.Checks));

        CreateMap<Entities.Operations.ReadinessCheck, DTOs.Operations.ReadinessCheck>(MemberList.Destination)
            .ForMember(destination => destination.Key, options => options.MapFrom(source => source.Key))
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready))
            .ForMember(destination => destination.Required, options => options.MapFrom(source => source.Required));

        CreateMap<DTOs.Operations.ReadinessCheck, ResponseDTOs.Get.Operations.ReadinessCheckResponse>(MemberList.Destination)
            .ForMember(destination => destination.Key, options => options.MapFrom(source => source.Key))
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready))
            .ForMember(destination => destination.Required, options => options.MapFrom(source => source.Required));

        CreateMap<Entities.Operations.HealthStatus, DTOs.Operations.HealthStatus>(MemberList.Destination)
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready));

        CreateMap<DTOs.Operations.HealthStatus, ResponseDTOs.Get.Operations.HealthStatusResponse>(MemberList.Destination)
            .ForMember(destination => destination.Ready, options => options.MapFrom(source => source.Ready));

        // Orders mappings
        CreateMap<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId));

        CreateMap<Entities.Orders.OrderSummaryPageRecord, DTOs.Orders.OrderSummary>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId));

        CreateMap<DTOs.Orders.OrderSummary, ResponseDTOs.Get.Orders.OrderSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId));

        CreateMap<Entities.Orders.OrderLookupResult, DTOs.Orders.OrderLookupResult>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ItemCount, options => options.MapFrom(source => source.ItemCount));

        CreateMap<Entities.Orders.OrderLookupPageRecord, DTOs.Orders.OrderLookupResult>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ItemCount, options => options.MapFrom(source => source.ItemCount));

        CreateMap<DTOs.Orders.OrderLookupResult, ResponseDTOs.Get.Orders.OrderLookupResultResponse>(MemberList.Destination)
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ItemCount, options => options.MapFrom(source => source.ItemCount));

        CreateMap<Entities.Orders.OrderDispute, DTOs.Orders.OrderDispute>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.RaisedByUserId, options => options.MapFrom(source => source.RaisedByUserId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<Entities.Orders.DisputePageRecord, DTOs.Orders.OrderDispute>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.RaisedByUserId, options => options.MapFrom(source => source.RaisedByUserId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<DTOs.Orders.OrderDispute, ResponseDTOs.Get.Orders.OrderDisputeResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.RaisedByUserId, options => options.MapFrom(source => source.RaisedByUserId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<Entities.Orders.OrderDocument, DTOs.Orders.OrderDocument>(MemberList.Destination)
            .ForMember(destination => destination.RevisionNumber, options => options.MapFrom(source => source.RevisionNumber))
            .ForMember(destination => destination.RevisionReason, options => options.MapFrom(source => source.RevisionReason))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.DocumentNumber, options => options.MapFrom(source => source.DocumentNumber))
            .ForMember(destination => destination.IssuedAtUtc, options => options.MapFrom(source => source.IssuedAtUtc))
            .ForMember(destination => destination.HistoricalDetailsAvailable, options => options.MapFrom(source => source.HistoricalDetailsAvailable))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.DeliveryAddress, options => options.MapFrom(source => source.DeliveryAddress))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.Totals, options => options.MapFrom(source => source.Totals))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.Payment, options => options.MapFrom(source => source.Payment))
            .ForMember(destination => destination.AmountPaid, options => options.MapFrom(source => source.AmountPaid))
            .ForMember(destination => destination.AmountRefunded, options => options.MapFrom(source => source.AmountRefunded))
            .ForMember(destination => destination.AmountDue, options => options.MapFrom(source => source.AmountDue))
            .ForMember(destination => destination.Timeline, options => options.MapFrom(source => source.Timeline));

        CreateMap<DTOs.Orders.OrderDocument, ResponseDTOs.Get.Orders.OrderDocumentResponse>(MemberList.Destination)
            .ForMember(destination => destination.RevisionNumber, options => options.MapFrom(source => source.RevisionNumber))
            .ForMember(destination => destination.RevisionReason, options => options.MapFrom(source => source.RevisionReason))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.DocumentNumber, options => options.MapFrom(source => source.DocumentNumber))
            .ForMember(destination => destination.IssuedAtUtc, options => options.MapFrom(source => source.IssuedAtUtc))
            .ForMember(destination => destination.HistoricalDetailsAvailable, options => options.MapFrom(source => source.HistoricalDetailsAvailable))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.DeliveryAddress, options => options.MapFrom(source => source.DeliveryAddress))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.Totals, options => options.MapFrom(source => source.Totals))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.Payment, options => options.MapFrom(source => source.Payment))
            .ForMember(destination => destination.AmountPaid, options => options.MapFrom(source => source.AmountPaid))
            .ForMember(destination => destination.AmountRefunded, options => options.MapFrom(source => source.AmountRefunded))
            .ForMember(destination => destination.AmountDue, options => options.MapFrom(source => source.AmountDue))
            .ForMember(destination => destination.Timeline, options => options.MapFrom(source => source.Timeline));

        CreateMap<Entities.Orders.OrderShipmentDocument, DTOs.Orders.OrderShipmentDocument>(MemberList.Destination)
            .ForMember(destination => destination.Tracking, options => options.MapFrom(source => source.Tracking))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName))
            .ForMember(destination => destination.DispatchAddress, options => options.MapFrom(source => source.DispatchAddress))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<DTOs.Orders.OrderShipmentDocument, ResponseDTOs.Get.Orders.OrderShipmentDocumentResponse>(MemberList.Destination)
            .ForMember(destination => destination.Tracking, options => options.MapFrom(source => source.Tracking))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName))
            .ForMember(destination => destination.DispatchAddress, options => options.MapFrom(source => source.DispatchAddress))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<Entities.Orders.ShipmentTracking, DTOs.Orders.ShipmentTracking>(MemberList.Destination)
            .ForMember(destination => destination.CarrierName, options => options.MapFrom(source => source.CarrierName))
            .ForMember(destination => destination.TrackingReference, options => options.MapFrom(source => source.TrackingReference))
            .ForMember(destination => destination.TrackingUrl, options => options.MapFrom(source => source.TrackingUrl))
            .ForMember(destination => destination.DeliveryException, options => options.MapFrom(source => source.DeliveryException))
            .ForMember(destination => destination.DeliveryConfirmation, options => options.MapFrom(source => source.DeliveryConfirmation))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn));

        CreateMap<DTOs.Orders.ShipmentTracking, ResponseDTOs.Get.Orders.ShipmentTrackingResponse>(MemberList.Destination)
            .ForMember(destination => destination.CarrierName, options => options.MapFrom(source => source.CarrierName))
            .ForMember(destination => destination.TrackingReference, options => options.MapFrom(source => source.TrackingReference))
            .ForMember(destination => destination.TrackingUrl, options => options.MapFrom(source => source.TrackingUrl))
            .ForMember(destination => destination.DeliveryException, options => options.MapFrom(source => source.DeliveryException))
            .ForMember(destination => destination.DeliveryConfirmation, options => options.MapFrom(source => source.DeliveryConfirmation))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn));

        CreateMap<Entities.Orders.OrderItemSummary, DTOs.Orders.OrderItemSummary>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.SubstitutionPreference, options => options.MapFrom(source => source.SubstitutionPreference))
            .ForMember(destination => destination.MaximumSubstituteUnitPrice, options => options.MapFrom(source => source.MaximumSubstituteUnitPrice));

        CreateMap<DTOs.Orders.OrderItemSummary, ResponseDTOs.Get.Orders.OrderItemSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.SubstitutionPreference, options => options.MapFrom(source => source.SubstitutionPreference))
            .ForMember(destination => destination.MaximumSubstituteUnitPrice, options => options.MapFrom(source => source.MaximumSubstituteUnitPrice));

        CreateMap<Entities.Orders.PaymentRecord, DTOs.Orders.PaymentRecord>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Method, options => options.MapFrom(source => source.Method))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.GatewayOrderId, options => options.MapFrom(source => source.GatewayOrderId))
            .ForMember(destination => destination.PaidAt, options => options.MapFrom(source => source.PaidAt));

        CreateMap<DTOs.Orders.PaymentRecord, ResponseDTOs.Get.Orders.PaymentRecordResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Method, options => options.MapFrom(source => source.Method))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.GatewayOrderId, options => options.MapFrom(source => source.GatewayOrderId))
            .ForMember(destination => destination.PaidAt, options => options.MapFrom(source => source.PaidAt));

        CreateMap<Entities.Orders.OrderTimelineEntry, DTOs.Orders.OrderTimelineEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ChangedByDisplayName, options => options.MapFrom(source => source.ChangedByDisplayName))
            .ForMember(destination => destination.CustomerNote, options => options.MapFrom(source => source.CustomerNote));

        CreateMap<DTOs.Orders.OrderTimelineEntry, ResponseDTOs.Get.Orders.OrderTimelineEntryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ChangedByDisplayName, options => options.MapFrom(source => source.ChangedByDisplayName))
            .ForMember(destination => destination.CustomerNote, options => options.MapFrom(source => source.CustomerNote));

        CreateMap<Entities.Orders.OrderDetail, DTOs.Orders.OrderDetail>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId))
            .ForMember(destination => destination.IsShopScoped, options => options.MapFrom(source => source.IsShopScoped))
            .ForMember(destination => destination.Document, options => options.MapFrom(source => source.Document))
            .ForMember(destination => destination.ShopOrders, options => options.MapFrom(source => source.ShopOrders));

        CreateMap<DTOs.Orders.OrderDetail, ResponseDTOs.Get.Orders.OrderDetailResponse>(MemberList.Destination)
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId))
            .ForMember(destination => destination.IsShopScoped, options => options.MapFrom(source => source.IsShopScoped))
            .ForMember(destination => destination.Document, options => options.MapFrom(source => source.Document))
            .ForMember(destination => destination.ShopOrders, options => options.MapFrom(source => source.ShopOrders));

        CreateMap<Entities.Orders.ShopOrderDetail, DTOs.Orders.ShopOrderDetail>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopOrderTotal, options => options.MapFrom(source => source.ShopOrderTotal))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.Tracking, options => options.MapFrom(source => source.Tracking))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<DTOs.Orders.ShopOrderDetail, ResponseDTOs.Get.Orders.ShopOrderDetailResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopOrderTotal, options => options.MapFrom(source => source.ShopOrderTotal))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.Tracking, options => options.MapFrom(source => source.Tracking))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<Entities.Orders.ShopOrderSummary, DTOs.Orders.ShopOrderSummary>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopOrderTotal, options => options.MapFrom(source => source.ShopOrderTotal))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName));

        CreateMap<Entities.Orders.ShopOrderPageRecord, DTOs.Orders.ShopOrderSummary>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopOrderTotal, options => options.MapFrom(source => source.ShopOrderTotal))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName));

        CreateMap<DTOs.Orders.ShopOrderSummary, ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopBranchId, options => options.MapFrom(source => source.ShopBranchId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopOrderTotal, options => options.MapFrom(source => source.ShopOrderTotal))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName));

        CreateMap<Entities.Orders.ReorderResult, DTOs.Orders.ReorderResult>(MemberList.Destination)
            .ForMember(destination => destination.Cart, options => options.MapFrom(source => source.Cart))
            .ForMember(destination => destination.UnavailableProducts, options => options.MapFrom(source => source.UnavailableProducts));

        CreateMap<DTOs.Orders.ReorderResult, ResponseDTOs.Get.Orders.ReorderResultResponse>(MemberList.Destination)
            .ForMember(destination => destination.Cart, options => options.MapFrom(source => source.Cart))
            .ForMember(destination => destination.UnavailableProducts, options => options.MapFrom(source => source.UnavailableProducts));

        CreateMap<Entities.Orders.CheckoutQuote, DTOs.Orders.CheckoutQuote>(MemberList.Destination)
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.RewardsAvailable, options => options.MapFrom(source => source.RewardsAvailable))
            .ForMember(destination => destination.MaximumRewardPoints, options => options.MapFrom(source => source.MaximumRewardPoints))
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.EstimatedPointsEarned, options => options.MapFrom(source => source.EstimatedPointsEarned))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<DTOs.Orders.CheckoutQuote, ResponseDTOs.Get.Orders.CheckoutQuoteResponse>(MemberList.Destination)
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.RewardsAvailable, options => options.MapFrom(source => source.RewardsAvailable))
            .ForMember(destination => destination.MaximumRewardPoints, options => options.MapFrom(source => source.MaximumRewardPoints))
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.EstimatedPointsEarned, options => options.MapFrom(source => source.EstimatedPointsEarned))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<Entities.Orders.PaymentAvailability, DTOs.Orders.PaymentAvailability>(MemberList.Destination)
            .ForMember(destination => destination.CashOnDeliveryAvailable, options => options.MapFrom(source => source.CashOnDeliveryAvailable))
            .ForMember(destination => destination.RazorpayAvailable, options => options.MapFrom(source => source.RazorpayAvailable));

        CreateMap<DTOs.Orders.PaymentAvailability, ResponseDTOs.Get.Orders.PaymentAvailabilityResponse>(MemberList.Destination)
            .ForMember(destination => destination.CashOnDeliveryAvailable, options => options.MapFrom(source => source.CashOnDeliveryAvailable))
            .ForMember(destination => destination.RazorpayAvailable, options => options.MapFrom(source => source.RazorpayAvailable));

        CreateMap<Entities.Orders.CheckoutRequestStatus, DTOs.Orders.CheckoutRequestStatus>(MemberList.Destination)
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.Completed, options => options.MapFrom(source => source.Completed))
            .ForMember(destination => destination.InProgress, options => options.MapFrom(source => source.InProgress))
            .ForMember(destination => destination.NeedsReconciliation, options => options.MapFrom(source => source.NeedsReconciliation))
            .ForMember(destination => destination.Order, options => options.MapFrom(source => source.Order));

        CreateMap<DTOs.Orders.CheckoutRequestStatus, ResponseDTOs.Get.Orders.CheckoutRequestStatusResponse>(MemberList.Destination)
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.Completed, options => options.MapFrom(source => source.Completed))
            .ForMember(destination => destination.InProgress, options => options.MapFrom(source => source.InProgress))
            .ForMember(destination => destination.NeedsReconciliation, options => options.MapFrom(source => source.NeedsReconciliation))
            .ForMember(destination => destination.Order, options => options.MapFrom(source => source.Order));

        CreateMap<Entities.Orders.RefundRecord, DTOs.Orders.RefundRecord>(MemberList.Destination)
            .ForMember(destination => destination.SourceKind, options => options.MapFrom(source => source.SourceKind))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.PaymentId, options => options.MapFrom(source => source.PaymentId))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<Entities.Orders.RefundPageRecord, DTOs.Orders.RefundRecord>(MemberList.Destination)
            .ForMember(destination => destination.SourceKind, options => options.MapFrom(source => source.SourceKind))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.PaymentId, options => options.MapFrom(source => source.PaymentId))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<DTOs.Orders.RefundRecord, ResponseDTOs.Get.Orders.RefundRecordResponse>(MemberList.Destination)
            .ForMember(destination => destination.SourceKind, options => options.MapFrom(source => source.SourceKind))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.PaymentId, options => options.MapFrom(source => source.PaymentId))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber));

        CreateMap<Entities.Orders.ReturnPolicy, DTOs.Orders.ReturnPolicy>(MemberList.Destination)
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.WindowDays, options => options.MapFrom(source => source.WindowDays))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules))
            .ForMember(destination => destination.ProductIds, options => options.MapFrom(source => source.ProductIds));

        CreateMap<DTOs.Orders.ReturnPolicy, ResponseDTOs.Get.Orders.ReturnPolicyResponse>(MemberList.Destination)
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.WindowDays, options => options.MapFrom(source => source.WindowDays))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules))
            .ForMember(destination => destination.ProductIds, options => options.MapFrom(source => source.ProductIds));

        CreateMap<Entities.Orders.ReturnOverview, DTOs.Orders.ReturnOverview>(MemberList.Destination)
            .ForMember(destination => destination.Requests, options => options.MapFrom(source => source.Requests))
            .ForMember(destination => destination.EligibleItems, options => options.MapFrom(source => source.EligibleItems));

        CreateMap<DTOs.Orders.ReturnOverview, ResponseDTOs.Get.Orders.ReturnOverviewResponse>(MemberList.Destination)
            .ForMember(destination => destination.Requests, options => options.MapFrom(source => source.Requests))
            .ForMember(destination => destination.EligibleItems, options => options.MapFrom(source => source.EligibleItems));

        CreateMap<Entities.Orders.ReturnRecord, DTOs.Orders.ReturnRecord>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.History, options => options.MapFrom(source => source.History))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.EstimatedRefund, options => options.MapFrom(source => source.EstimatedRefund))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.RefundId, options => options.MapFrom(source => source.RefundId))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Orders.ReturnPageRecord, DTOs.Orders.ReturnRecord>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.History, options => options.MapFrom(source => source.History))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.EstimatedRefund, options => options.MapFrom(source => source.EstimatedRefund))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.RefundId, options => options.MapFrom(source => source.RefundId))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Orders.ReturnRecord, ResponseDTOs.Get.Orders.ReturnRecordResponse>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.History, options => options.MapFrom(source => source.History))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.EstimatedRefund, options => options.MapFrom(source => source.EstimatedRefund))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.RefundId, options => options.MapFrom(source => source.RefundId))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Orders.ReturnEvent, DTOs.Orders.ReturnEvent>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.RefundId, options => options.MapFrom(source => source.RefundId))
            .ForMember(destination => destination.ActorName, options => options.MapFrom(source => source.ActorName))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Orders.ReturnEvent, ResponseDTOs.Get.Orders.ReturnEventResponse>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.RefundId, options => options.MapFrom(source => source.RefundId))
            .ForMember(destination => destination.ActorName, options => options.MapFrom(source => source.ActorName))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Orders.ReturnOption, DTOs.Orders.ReturnOption>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.AvailableQuantity, options => options.MapFrom(source => source.AvailableQuantity))
            .ForMember(destination => destination.WindowEndsAt, options => options.MapFrom(source => source.WindowEndsAt))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules));

        CreateMap<DTOs.Orders.ReturnOption, ResponseDTOs.Get.Orders.ReturnOptionResponse>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.AvailableQuantity, options => options.MapFrom(source => source.AvailableQuantity))
            .ForMember(destination => destination.WindowEndsAt, options => options.MapFrom(source => source.WindowEndsAt))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules));

        CreateMap<DTOs.Orders.ReturnPolicyInput, Entities.Orders.ReturnPolicy>(MemberList.Destination)
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.WindowDays, options => options.MapFrom(source => source.WindowDays))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules))
            .ForMember(destination => destination.ProductIds, options => options.MapFrom(source => source.ProductIds));

        CreateMap<DTOs.Orders.ShipmentTrackingInput, Entities.Orders.ShipmentTrackingDetails>(MemberList.Destination)
            .ForMember(destination => destination.CarrierName, options => options.MapFrom(source => source.CarrierName))
            .ForMember(destination => destination.TrackingReference, options => options.MapFrom(source => source.TrackingReference))
            .ForMember(destination => destination.TrackingUrl, options => options.MapFrom(source => source.TrackingUrl))
            .ForMember(destination => destination.DeliveryException, options => options.MapFrom(source => source.DeliveryException))
            .ForMember(destination => destination.DeliveryConfirmation, options => options.MapFrom(source => source.DeliveryConfirmation));

        CreateMap<GetDTOs.Orders.SearchMyOrdersRequest, DTOs.Orders.OrderPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.From, options => options.MapFrom(source => source.From))
            .ForMember(destination => destination.To, options => options.MapFrom(source => source.To));

        CreateMap<PageResult<Entities.Orders.OrderSummary>, PageResult<DTOs.Orders.OrderSummary>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Orders.OrderSummary>, PageResult<ResponseDTOs.Get.Orders.OrderSummaryResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Orders.SearchOrdersRequest, DTOs.Orders.OrderPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.From, options => options.Ignore())
            .ForMember(destination => destination.To, options => options.Ignore());

        CreateMap<PageResult<Entities.Orders.OrderLookupResult>, PageResult<DTOs.Orders.OrderLookupResult>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Orders.OrderLookupResult>, PageResult<ResponseDTOs.Get.Orders.OrderLookupResultResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Orders.SearchShopOrdersRequest, DTOs.Orders.ShopOrderPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<PageResult<DTOs.Orders.ShopOrderSummary>, PageResult<ResponseDTOs.Get.Orders.ShopOrderSummaryResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Notifications.SearchOrderEmailsRequest, DTOs.Notifications.OrderEmailPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<PageResult<DTOs.Notifications.OrderEmail>, PageResult<ResponseDTOs.Get.Notifications.OrderEmailResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Orders.RefundRecord>, PageResult<ResponseDTOs.Get.Orders.RefundRecordResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<PageResult<DTOs.Orders.OrderDispute>, PageResult<ResponseDTOs.Get.Orders.OrderDisputeResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Orders.SearchShopReturnsRequest, DTOs.Orders.ReturnPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<PageResult<DTOs.Orders.ReturnRecord>, PageResult<ResponseDTOs.Get.Orders.ReturnRecordResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Support.SearchSupportCasesRequest, DTOs.Support.SupportCasePageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        CreateMap<PageResult<DTOs.Support.SupportCase>, PageResult<ResponseDTOs.Get.Support.SupportCaseResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<GetDTOs.Orders.GetDirectOffersRequest, DTOs.Orders.DirectPurchaseInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PostDTOs.Orders.CreateDisputeRequest, DTOs.Orders.DisputeInput>(MemberList.Destination)
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        CreateMap<PutDTOs.Orders.ResolveDisputeRequest, DTOs.Orders.DisputeResolutionInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution));

        CreateMap<PostDTOs.Orders.ConfirmRevisionBalanceRequest, DTOs.Orders.RevisionBalanceInput>(MemberList.Destination)
            .ForMember(destination => destination.ReceiptReference, options => options.MapFrom(source => source.ReceiptReference))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount));

        CreateMap<PostDTOs.Orders.ConfirmCashPaymentRequest, DTOs.Orders.CashPaymentConfirmationInput>(MemberList.Destination)
            .ForMember(destination => destination.ReceiptReference, options => options.MapFrom(source => source.ReceiptReference));

        CreateMap<PostDTOs.Orders.VerifyRazorpayPaymentRequest, DTOs.Orders.RazorpayVerificationInput>(MemberList.Destination)
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayPaymentId, options => options.MapFrom(source => source.RazorpayPaymentId))
            .ForMember(destination => destination.RazorpaySignature, options => options.MapFrom(source => source.RazorpaySignature));

        CreateMap<PostDTOs.Orders.CheckoutRequest, DTOs.Orders.CheckoutInput>(MemberList.Destination)
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.SelectedProductVariantIds, options => options.MapFrom(source => source.SelectedProductVariantIds))
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId))
            .ForMember(destination => destination.Shops, options => options.MapFrom(source => source.Shops))
            .ForMember(destination => destination.SubstitutionPreferences, options => options.MapFrom(source => source.SubstitutionPreferences))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod));

        CreateMap<PostDTOs.Orders.CheckoutShopRequest, DTOs.Orders.ShopCheckoutSelectionInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.DeliverySlotId, options => options.MapFrom(source => source.DeliverySlotId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate));

        CreateMap<PostDTOs.Orders.CheckoutSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Preference, options => options.MapFrom(source => source.Preference))
            .ForMember(destination => destination.MaximumUnitPrice, options => options.MapFrom(source => source.MaximumUnitPrice));

        CreateMap<PostDTOs.Orders.PreviewCheckoutRequest, DTOs.Orders.CheckoutInput>(MemberList.Destination)
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.SelectedProductVariantIds, options => options.MapFrom(source => source.SelectedProductVariantIds))
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId))
            .ForMember(destination => destination.Shops, options => options.MapFrom(source => source.Shops))
            .ForMember(destination => destination.SubstitutionPreferences, options => options.MapFrom(source => source.SubstitutionPreferences))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod));

        CreateMap<PostDTOs.Orders.PreviewCheckoutShopRequest, DTOs.Orders.ShopCheckoutSelectionInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.DeliverySlotId, options => options.MapFrom(source => source.DeliverySlotId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate));

        CreateMap<PostDTOs.Orders.PreviewSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Preference, options => options.MapFrom(source => source.Preference))
            .ForMember(destination => destination.MaximumUnitPrice, options => options.MapFrom(source => source.MaximumUnitPrice));

        CreateMap<GetDTOs.Orders.GetDirectItemRequest, DTOs.Orders.DirectPurchaseInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PostDTOs.Orders.PreviewDirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>(MemberList.Destination)
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.SelectedProductVariantIds, options => options.MapFrom(source => source.SelectedProductVariantIds))
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId))
            .ForMember(destination => destination.Shops, options => options.MapFrom(source => source.Shops))
            .ForMember(destination => destination.SubstitutionPreferences, options => options.MapFrom(source => source.SubstitutionPreferences))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.Item, options => options.MapFrom(source => source.Item));

        CreateMap<PostDTOs.Orders.PreviewDirectCheckoutShopRequest, DTOs.Orders.ShopCheckoutSelectionInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.DeliverySlotId, options => options.MapFrom(source => source.DeliverySlotId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate));

        CreateMap<PostDTOs.Orders.PreviewDirectSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Preference, options => options.MapFrom(source => source.Preference))
            .ForMember(destination => destination.MaximumUnitPrice, options => options.MapFrom(source => source.MaximumUnitPrice));

        CreateMap<PostDTOs.Orders.PreviewDirectCheckoutItemRequest, DTOs.Orders.DirectPurchaseInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PostDTOs.Orders.DirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>(MemberList.Destination)
            .ForMember(destination => destination.RewardPoints, options => options.MapFrom(source => source.RewardPoints))
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.SelectedProductVariantIds, options => options.MapFrom(source => source.SelectedProductVariantIds))
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId))
            .ForMember(destination => destination.Shops, options => options.MapFrom(source => source.Shops))
            .ForMember(destination => destination.SubstitutionPreferences, options => options.MapFrom(source => source.SubstitutionPreferences))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.Item, options => options.MapFrom(source => source.Item));

        CreateMap<PostDTOs.Orders.DirectCheckoutShopRequest, DTOs.Orders.ShopCheckoutSelectionInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.DeliverySlotId, options => options.MapFrom(source => source.DeliverySlotId))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate));

        CreateMap<PostDTOs.Orders.DirectCheckoutSubstitutionPreferenceRequest, DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Preference, options => options.MapFrom(source => source.Preference))
            .ForMember(destination => destination.MaximumUnitPrice, options => options.MapFrom(source => source.MaximumUnitPrice));

        CreateMap<PostDTOs.Orders.DirectCheckoutItemRequest, DTOs.Orders.DirectPurchaseInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PostDTOs.Orders.CreateRefundRequest, DTOs.Orders.RefundInput>(MemberList.Destination)
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        CreateMap<PutDTOs.Orders.SettleRefundRequest, DTOs.Orders.RefundSettlementInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference));

        CreateMap<PutDTOs.Orders.SaveReturnPolicyRequest, DTOs.Orders.ReturnPolicyInput>(MemberList.Destination)
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.WindowDays, options => options.MapFrom(source => source.WindowDays))
            .ForMember(destination => destination.Instructions, options => options.MapFrom(source => source.Instructions))
            .ForMember(destination => destination.Rules, options => options.MapFrom(source => source.Rules))
            .ForMember(destination => destination.ProductIds, options => options.MapFrom(source => source.ProductIds));

        CreateMap<PostDTOs.Orders.CreateReturnRequest, DTOs.Orders.ReturnCreateInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        CreateMap<PutDTOs.Orders.UpdateReturnRequest, DTOs.Orders.ReturnUpdateInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note));

        CreateMap<PutDTOs.Orders.SetShipmentTrackingRequest, DTOs.Orders.ShipmentTrackingInput>(MemberList.Destination)
            .ForMember(destination => destination.CarrierName, options => options.MapFrom(source => source.CarrierName))
            .ForMember(destination => destination.TrackingReference, options => options.MapFrom(source => source.TrackingReference))
            .ForMember(destination => destination.TrackingUrl, options => options.MapFrom(source => source.TrackingUrl))
            .ForMember(destination => destination.DeliveryException, options => options.MapFrom(source => source.DeliveryException))
            .ForMember(destination => destination.DeliveryConfirmation, options => options.MapFrom(source => source.DeliveryConfirmation));

        CreateMap<PutDTOs.Orders.UpdateOrderStatusRequest, DTOs.Orders.OrderStatusInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note))
            .ForMember(destination => destination.CustomerNote, options => options.MapFrom(source => source.CustomerNote));

        CreateMap<Entities.Orders.SubstitutionProposal, DTOs.Orders.SubstitutionProposal>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.OriginalProductName, options => options.MapFrom(source => source.OriginalProductName))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.PreviousGrandTotal, options => options.MapFrom(source => source.PreviousGrandTotal))
            .ForMember(destination => destination.ProposedGrandTotal, options => options.MapFrom(source => source.ProposedGrandTotal))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DecidedOn, options => options.MapFrom(source => source.DecidedOn));

        CreateMap<DTOs.Orders.SubstitutionProposal, ResponseDTOs.Get.Orders.SubstitutionProposalResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.OriginalProductName, options => options.MapFrom(source => source.OriginalProductName))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.PreviousGrandTotal, options => options.MapFrom(source => source.PreviousGrandTotal))
            .ForMember(destination => destination.ProposedGrandTotal, options => options.MapFrom(source => source.ProposedGrandTotal))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.DecidedOn, options => options.MapFrom(source => source.DecidedOn));

        CreateMap<PostDTOs.Orders.ProposeSubstitutionRequest, DTOs.Orders.SubstitutionProposalInput>(MemberList.Destination)
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        CreateMap<PutDTOs.Orders.DecideSubstitutionRequest, DTOs.Orders.SubstitutionDecisionInput>(MemberList.Destination)
            .ForMember(destination => destination.Approve, options => options.MapFrom(source => source.Approve));

        CreateMap<PostDTOs.Orders.ReturnsRefundRequest, DTOs.Orders.ReturnsRefundInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ReturnId, options => options.MapFrom(source => source.ReturnId));

        CreateMap<PostDTOs.Orders.PaymentRecoveryResumeRequest, DTOs.Orders.PaymentRecoveryResumeInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId));

        CreateMap<PostDTOs.Orders.OrderReorderRequest, DTOs.Orders.OrderReorderInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId));

        CreateMap<PostDTOs.Orders.CancelOrderRequest, DTOs.Orders.CancelOrderInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId));

        CreateMap<Entities.Orders.CheckoutAttempt, DTOs.Orders.CheckoutAttempt>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RequestId, options => options.MapFrom(source => source.RequestId))
            .ForMember(destination => destination.RequestHash, options => options.MapFrom(source => source.RequestHash))
            .ForMember(destination => destination.SnapshotHash, options => options.MapFrom(source => source.SnapshotHash))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.State, options => options.MapFrom(source => source.State))
            .ForMember(destination => destination.GatewayOrderId, options => options.MapFrom(source => source.GatewayOrderId))
            .ForMember(destination => destination.LeaseId, options => options.MapFrom(source => source.LeaseId))
            .ForMember(destination => destination.LeaseUntil, options => options.MapFrom(source => source.LeaseUntil))
            .ForMember(destination => destination.NeedsReconciliation, options => options.MapFrom(source => source.NeedsReconciliation));

        CreateMap<DTOs.Orders.DisputeInput, Entities.Orders.OrderDispute>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.OrderId, options => options.Ignore())
            .ForMember(destination => destination.RaisedByUserId, options => options.Ignore())
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.Resolution, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.ResolvedOn, options => options.Ignore())
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.OrderNumber, options => options.Ignore());

        CreateMap<DTOs.Orders.RefundInput, Entities.Orders.RefundRecord>(MemberList.Destination)
            .ForMember(destination => destination.SourceKind, options => options.Ignore())
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.PaymentId, options => options.Ignore())
            .ForMember(destination => destination.OrderId, options => options.Ignore())
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.GatewayReference, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.OrderNumber, options => options.Ignore());

        CreateMap<DTOs.Orders.ReturnCreateInput, Entities.Orders.ReturnRecord>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.Ignore())
            .ForMember(destination => destination.History, options => options.Ignore())
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.OrderId, options => options.Ignore())
            .ForMember(destination => destination.ShopOrderId, options => options.Ignore())
            .ForMember(destination => destination.ShopId, options => options.Ignore())
            .ForMember(destination => destination.OrderNumber, options => options.Ignore())
            .ForMember(destination => destination.ProductName, options => options.Ignore())
            .ForMember(destination => destination.EstimatedRefund, options => options.Ignore())
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.Note, options => options.Ignore())
            .ForMember(destination => destination.RefundId, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        // Reverse maps of the order document graph: services rebuild the stored entities from DTOs when a transaction must change and persist them.
        CreateMap<DTOs.Shopping.CartItem, Entities.Shopping.CartItem>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.IsDeleted, options => options.MapFrom(source => source.IsDeleted));

        CreateMap<DTOs.Shopping.Address, Entities.Shopping.Address>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<DTOs.Orders.OrderSummary, Entities.Orders.OrderSummary>(MemberList.Destination)
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.RewardsRedeemed, options => options.MapFrom(source => source.RewardsRedeemed))
            .ForMember(destination => destination.RewardsEligible, options => options.MapFrom(source => source.RewardsEligible))
            .ForMember(destination => destination.IncludedGstAmount, options => options.MapFrom(source => source.IncludedGstAmount))
            .ForMember(destination => destination.PaymentMethod, options => options.MapFrom(source => source.PaymentMethod))
            .ForMember(destination => destination.CheckoutRequestId, options => options.MapFrom(source => source.CheckoutRequestId))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.OrderStatus, options => options.MapFrom(source => source.OrderStatus))
            .ForMember(destination => destination.PaymentStatus, options => options.MapFrom(source => source.PaymentStatus))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.RazorpayOrderId, options => options.MapFrom(source => source.RazorpayOrderId))
            .ForMember(destination => destination.RazorpayKeyId, options => options.MapFrom(source => source.RazorpayKeyId));

        CreateMap<DTOs.Orders.OrderItemSummary, Entities.Orders.OrderItemSummary>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.SubstitutionPreference, options => options.MapFrom(source => source.SubstitutionPreference))
            .ForMember(destination => destination.MaximumSubstituteUnitPrice, options => options.MapFrom(source => source.MaximumSubstituteUnitPrice));

        CreateMap<DTOs.Orders.PaymentRecord, Entities.Orders.PaymentRecord>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.Method, options => options.MapFrom(source => source.Method))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.GatewayReference, options => options.MapFrom(source => source.GatewayReference))
            .ForMember(destination => destination.GatewayOrderId, options => options.MapFrom(source => source.GatewayOrderId))
            .ForMember(destination => destination.PaidAt, options => options.MapFrom(source => source.PaidAt));

        CreateMap<DTOs.Orders.OrderTimelineEntry, Entities.Orders.OrderTimelineEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ChangedByDisplayName, options => options.MapFrom(source => source.ChangedByDisplayName))
            .ForMember(destination => destination.CustomerNote, options => options.MapFrom(source => source.CustomerNote));

        CreateMap<DTOs.Orders.ShipmentTracking, Entities.Orders.ShipmentTracking>(MemberList.Destination)
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn))
            .ForMember(destination => destination.CarrierName, options => options.MapFrom(source => source.CarrierName))
            .ForMember(destination => destination.TrackingReference, options => options.MapFrom(source => source.TrackingReference))
            .ForMember(destination => destination.TrackingUrl, options => options.MapFrom(source => source.TrackingUrl))
            .ForMember(destination => destination.DeliveryException, options => options.MapFrom(source => source.DeliveryException))
            .ForMember(destination => destination.DeliveryConfirmation, options => options.MapFrom(source => source.DeliveryConfirmation));

        CreateMap<DTOs.Orders.OrderShipmentDocument, Entities.Orders.OrderShipmentDocument>(MemberList.Destination)
            .ForMember(destination => destination.Tracking, options => options.MapFrom(source => source.Tracking))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName))
            .ForMember(destination => destination.DispatchAddress, options => options.MapFrom(source => source.DispatchAddress))
            .ForMember(destination => destination.DeliveryDate, options => options.MapFrom(source => source.DeliveryDate))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFee, options => options.MapFrom(source => source.DeliveryFee))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrandTotal, options => options.MapFrom(source => source.GrandTotal))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<DTOs.Orders.OrderDocument, Entities.Orders.OrderDocument>(MemberList.Destination)
            .ForMember(destination => destination.RevisionNumber, options => options.MapFrom(source => source.RevisionNumber))
            .ForMember(destination => destination.RevisionReason, options => options.MapFrom(source => source.RevisionReason))
            .ForMember(destination => destination.Tax, options => options.MapFrom(source => source.Tax))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.DocumentNumber, options => options.MapFrom(source => source.DocumentNumber))
            .ForMember(destination => destination.IssuedAtUtc, options => options.MapFrom(source => source.IssuedAtUtc))
            .ForMember(destination => destination.HistoricalDetailsAvailable, options => options.MapFrom(source => source.HistoricalDetailsAvailable))
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.CustomerEmail, options => options.MapFrom(source => source.CustomerEmail))
            .ForMember(destination => destination.DeliveryAddress, options => options.MapFrom(source => source.DeliveryAddress))
            .ForMember(destination => destination.CouponCode, options => options.MapFrom(source => source.CouponCode))
            .ForMember(destination => destination.Totals, options => options.MapFrom(source => source.Totals))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.Payment, options => options.MapFrom(source => source.Payment))
            .ForMember(destination => destination.AmountPaid, options => options.MapFrom(source => source.AmountPaid))
            .ForMember(destination => destination.AmountRefunded, options => options.MapFrom(source => source.AmountRefunded))
            .ForMember(destination => destination.AmountDue, options => options.MapFrom(source => source.AmountDue))
            .ForMember(destination => destination.Timeline, options => options.MapFrom(source => source.Timeline));

        CreateMap<DTOs.Tax.TaxAmounts, Entities.Tax.TaxAmounts>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        CreateMap<DTOs.Tax.OrderTaxLine, Entities.Tax.OrderTaxLine>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        CreateMap<DTOs.Tax.ShipmentTaxSummary, Entities.Tax.ShipmentTaxSummary>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.SellerStateCode, options => options.MapFrom(source => source.SellerStateCode))
            .ForMember(destination => destination.SupplyStateCode, options => options.MapFrom(source => source.SupplyStateCode))
            .ForMember(destination => destination.SellerStateName, options => options.MapFrom(source => source.SellerStateName))
            .ForMember(destination => destination.SupplyStateName, options => options.MapFrom(source => source.SupplyStateName))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Delivery, options => options.MapFrom(source => source.Delivery))
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        CreateMap<DTOs.Tax.CheckoutTaxSummary, Entities.Tax.CheckoutTaxSummary>(MemberList.Destination)
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.PricesIncludeTax, options => options.MapFrom(source => source.PricesIncludeTax))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        // Reports mappings
        CreateMap<Entities.Reports.SalesSummary, DTOs.Reports.SalesSummary>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.OrderCount, options => options.MapFrom(source => source.OrderCount))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFees, options => options.MapFrom(source => source.DeliveryFees))
            .ForMember(destination => destination.Discounts, options => options.MapFrom(source => source.Discounts))
            .ForMember(destination => destination.GrossTotal, options => options.MapFrom(source => source.GrossTotal));

        CreateMap<DTOs.Reports.SalesSummary, ResponseDTOs.Get.Reports.SalesSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.OrderCount, options => options.MapFrom(source => source.OrderCount))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal))
            .ForMember(destination => destination.DeliveryFees, options => options.MapFrom(source => source.DeliveryFees))
            .ForMember(destination => destination.Discounts, options => options.MapFrom(source => source.Discounts))
            .ForMember(destination => destination.GrossTotal, options => options.MapFrom(source => source.GrossTotal));

        CreateMap<Entities.Reports.OperationsReport, DTOs.Reports.OperationsReport>(MemberList.Destination)
            .ForMember(destination => destination.FromDate, options => options.MapFrom(source => source.FromDate))
            .ForMember(destination => destination.ToDate, options => options.MapFrom(source => source.ToDate))
            .ForMember(destination => destination.GeneratedAtUtc, options => options.MapFrom(source => source.GeneratedAtUtc))
            .ForMember(destination => destination.PlatformScope, options => options.MapFrom(source => source.PlatformScope))
            .ForMember(destination => destination.SlotsTruncated, options => options.MapFrom(source => source.SlotsTruncated))
            .ForMember(destination => destination.Metrics, options => options.MapFrom(source => source.Metrics))
            .ForMember(destination => destination.Money, options => options.MapFrom(source => source.Money))
            .ForMember(destination => destination.Slots, options => options.MapFrom(source => source.Slots));

        CreateMap<DTOs.Reports.OperationsReport, ResponseDTOs.Get.Reports.OperationsReportResponse>(MemberList.Destination)
            .ForMember(destination => destination.FromDate, options => options.MapFrom(source => source.FromDate))
            .ForMember(destination => destination.ToDate, options => options.MapFrom(source => source.ToDate))
            .ForMember(destination => destination.GeneratedAtUtc, options => options.MapFrom(source => source.GeneratedAtUtc))
            .ForMember(destination => destination.PlatformScope, options => options.MapFrom(source => source.PlatformScope))
            .ForMember(destination => destination.SlotsTruncated, options => options.MapFrom(source => source.SlotsTruncated))
            .ForMember(destination => destination.Metrics, options => options.MapFrom(source => source.Metrics))
            .ForMember(destination => destination.Money, options => options.MapFrom(source => source.Money))
            .ForMember(destination => destination.Slots, options => options.MapFrom(source => source.Slots));

        CreateMap<Entities.Reports.OperationalMetrics, DTOs.Reports.OperationalMetrics>(MemberList.Destination)
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.Cancelled, options => options.MapFrom(source => source.Cancelled))
            .ForMember(destination => destination.Delivered, options => options.MapFrom(source => source.Delivered))
            .ForMember(destination => destination.TimedDeliveries, options => options.MapFrom(source => source.TimedDeliveries))
            .ForMember(destination => destination.AverageFulfilmentMinutes, options => options.MapFrom(source => source.AverageFulfilmentMinutes))
            .ForMember(destination => destination.Substitutions, options => options.MapFrom(source => source.Substitutions))
            .ForMember(destination => destination.ApprovedSubstitutions, options => options.MapFrom(source => source.ApprovedSubstitutions))
            .ForMember(destination => destination.SupportCases, options => options.MapFrom(source => source.SupportCases))
            .ForMember(destination => destination.AnsweredCases, options => options.MapFrom(source => source.AnsweredCases))
            .ForMember(destination => destination.AverageFirstResponseMinutes, options => options.MapFrom(source => source.AverageFirstResponseMinutes))
            .ForMember(destination => destination.CurrentStockouts, options => options.MapFrom(source => source.CurrentStockouts));

        CreateMap<DTOs.Reports.OperationalMetrics, ResponseDTOs.Get.Reports.OperationalMetricsResponse>(MemberList.Destination)
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments))
            .ForMember(destination => destination.Cancelled, options => options.MapFrom(source => source.Cancelled))
            .ForMember(destination => destination.Delivered, options => options.MapFrom(source => source.Delivered))
            .ForMember(destination => destination.TimedDeliveries, options => options.MapFrom(source => source.TimedDeliveries))
            .ForMember(destination => destination.AverageFulfilmentMinutes, options => options.MapFrom(source => source.AverageFulfilmentMinutes))
            .ForMember(destination => destination.Substitutions, options => options.MapFrom(source => source.Substitutions))
            .ForMember(destination => destination.ApprovedSubstitutions, options => options.MapFrom(source => source.ApprovedSubstitutions))
            .ForMember(destination => destination.SupportCases, options => options.MapFrom(source => source.SupportCases))
            .ForMember(destination => destination.AnsweredCases, options => options.MapFrom(source => source.AnsweredCases))
            .ForMember(destination => destination.AverageFirstResponseMinutes, options => options.MapFrom(source => source.AverageFirstResponseMinutes))
            .ForMember(destination => destination.CurrentStockouts, options => options.MapFrom(source => source.CurrentStockouts));

        CreateMap<Entities.Reports.OperationalMoney, DTOs.Reports.OperationalMoney>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.Collected, options => options.MapFrom(source => source.Collected))
            .ForMember(destination => destination.CompletedRefunds, options => options.MapFrom(source => source.CompletedRefunds))
            .ForMember(destination => destination.RefundCount, options => options.MapFrom(source => source.RefundCount));

        CreateMap<DTOs.Reports.OperationalMoney, ResponseDTOs.Get.Reports.OperationalMoneyResponse>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.Collected, options => options.MapFrom(source => source.Collected))
            .ForMember(destination => destination.CompletedRefunds, options => options.MapFrom(source => source.CompletedRefunds))
            .ForMember(destination => destination.RefundCount, options => options.MapFrom(source => source.RefundCount));

        CreateMap<Entities.Reports.SlotUtilization, DTOs.Reports.SlotUtilization>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.CurrentDailyCapacity, options => options.MapFrom(source => source.CurrentDailyCapacity))
            .ForMember(destination => destination.ReferenceCapacity, options => options.MapFrom(source => source.ReferenceCapacity))
            .ForMember(destination => destination.Bookings, options => options.MapFrom(source => source.Bookings))
            .ForMember(destination => destination.PeakDailyBookings, options => options.MapFrom(source => source.PeakDailyBookings))
            .ForMember(destination => destination.ReferenceUsagePercent, options => options.MapFrom(source => source.ReferenceUsagePercent));

        CreateMap<DTOs.Reports.SlotUtilization, ResponseDTOs.Get.Reports.SlotUtilizationResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.BranchName, options => options.MapFrom(source => source.BranchName))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.CurrentDailyCapacity, options => options.MapFrom(source => source.CurrentDailyCapacity))
            .ForMember(destination => destination.ReferenceCapacity, options => options.MapFrom(source => source.ReferenceCapacity))
            .ForMember(destination => destination.Bookings, options => options.MapFrom(source => source.Bookings))
            .ForMember(destination => destination.PeakDailyBookings, options => options.MapFrom(source => source.PeakDailyBookings))
            .ForMember(destination => destination.ReferenceUsagePercent, options => options.MapFrom(source => source.ReferenceUsagePercent));

        CreateMap<Entities.Reports.PopularProductReportItem, DTOs.Reports.PopularProductReportItem>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.QuantitySold, options => options.MapFrom(source => source.QuantitySold))
            .ForMember(destination => destination.SalesTotal, options => options.MapFrom(source => source.SalesTotal))
            .ForMember(destination => destination.OrderCount, options => options.MapFrom(source => source.OrderCount));

        CreateMap<DTOs.Reports.PopularProductReportItem, ResponseDTOs.Get.Reports.PopularProductReportItemResponse>(MemberList.Destination)
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.QuantitySold, options => options.MapFrom(source => source.QuantitySold))
            .ForMember(destination => destination.SalesTotal, options => options.MapFrom(source => source.SalesTotal))
            .ForMember(destination => destination.OrderCount, options => options.MapFrom(source => source.OrderCount));

        // Reviews mappings
        CreateMap<Entities.Reviews.ProductReviewReport, DTOs.Reviews.ProductReviewReport>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ReviewId, options => options.MapFrom(source => source.ReviewId))
            .ForMember(destination => destination.ReporterUserId, options => options.MapFrom(source => source.ReporterUserId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ReviewedOn, options => options.MapFrom(source => source.ReviewedOn));

        CreateMap<DTOs.Reviews.ProductReviewReport, ResponseDTOs.Get.Reviews.ProductReviewReportResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ReviewId, options => options.MapFrom(source => source.ReviewId))
            .ForMember(destination => destination.ReporterUserId, options => options.MapFrom(source => source.ReporterUserId))
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.ReviewedOn, options => options.MapFrom(source => source.ReviewedOn));

        CreateMap<Entities.Reviews.ProductReview, DTOs.Reviews.ProductReview>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.Rating, options => options.MapFrom(source => source.Rating))
            .ForMember(destination => destination.Comment, options => options.MapFrom(source => source.Comment))
            .ForMember(destination => destination.IsPublished, options => options.MapFrom(source => source.IsPublished))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Reviews.ProductReview, ResponseDTOs.Get.Reviews.ProductReviewResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.Rating, options => options.MapFrom(source => source.Rating))
            .ForMember(destination => destination.Comment, options => options.MapFrom(source => source.Comment))
            .ForMember(destination => destination.IsPublished, options => options.MapFrom(source => source.IsPublished))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Reviews.ProductReviewInput, Entities.Reviews.ProductReview>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ProductId, options => options.Ignore())
            .ForMember(destination => destination.UserId, options => options.Ignore())
            .ForMember(destination => destination.OrderItemId, options => options.Ignore())
            .ForMember(destination => destination.Rating, options => options.MapFrom(source => source.Rating))
            .ForMember(destination => destination.Comment, options => options.MapFrom(source => source.Comment))
            .ForMember(destination => destination.IsPublished, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.TotalCount, options => options.Ignore());

        CreateMap<DTOs.Reviews.ReviewReportInput, Entities.Reviews.ProductReviewReport>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ReviewId, options => options.Ignore())
            .ForMember(destination => destination.ReporterUserId, options => options.Ignore())
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason))
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.Resolution, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.ReviewedOn, options => options.Ignore())
            .ForMember(destination => destination.TotalCount, options => options.Ignore());

        CreateMap<PutDTOs.Reviews.ResolveReviewReportRequest, DTOs.Reviews.ReviewReportResolutionInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution));

        CreateMap<PutDTOs.Reviews.SubmitReviewRequest, DTOs.Reviews.ProductReviewInput>(MemberList.Destination)
            .ForMember(destination => destination.Rating, options => options.MapFrom(source => source.Rating))
            .ForMember(destination => destination.Comment, options => options.MapFrom(source => source.Comment));

        CreateMap<PostDTOs.Reviews.ReportReviewRequest, DTOs.Reviews.ReviewReportInput>(MemberList.Destination)
            .ForMember(destination => destination.Reason, options => options.MapFrom(source => source.Reason));

        CreateMap<DeleteDTOs.Reviews.DeleteReviewsMineRequest, DTOs.Reviews.DeleteReviewsMineInput>(MemberList.Destination)
            .ForMember(destination => destination.ReviewId, options => options.MapFrom(source => source.ReviewId));

        // Shopping mappings
        CreateMap<Entities.Shopping.LoyaltyLedger, DTOs.Shopping.LoyaltyEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.Kind, options => options.MapFrom(source => source.Kind))
            .ForMember(destination => destination.Points, options => options.MapFrom(source => source.Points))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.Description, options => options.Ignore());

        CreateMap<Entities.Shopping.LoyaltyLedgerPageRecord, DTOs.Shopping.LoyaltyEntry>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.Kind, options => options.MapFrom(source => source.Kind))
            .ForMember(destination => destination.Points, options => options.MapFrom(source => source.Points))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.Description, options => options.Ignore());

        CreateMap<GetDTOs.Shopping.SearchLoyaltyLedgerRequest, DTOs.Shopping.LoyaltyLedgerPageInput>(MemberList.Destination)
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query))
            .ForMember(destination => destination.Sort, options => options.MapFrom(source => source.Sort))
            .ForMember(destination => destination.Direction, options => options.MapFrom(source => source.Direction))
            .ForMember(destination => destination.Type, options => options.MapFrom(source => source.Type));

        CreateMap<PageResult<DTOs.Shopping.LoyaltyEntry>, PageResult<ResponseDTOs.Get.Shopping.LoyaltyEntryResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<DTOs.Shopping.LoyaltyEntry, ResponseDTOs.Get.Shopping.LoyaltyEntryResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.Kind, options => options.MapFrom(source => source.Kind))
            .ForMember(destination => destination.Points, options => options.MapFrom(source => source.Points))
            .ForMember(destination => destination.Description, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Shopping.AddressPageRecord, DTOs.Shopping.Address>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<PageResult<DTOs.Shopping.Address>, PageResult<ResponseDTOs.Get.Shopping.AddressResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Shopping.Address, DTOs.Shopping.Address>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<DTOs.Shopping.Address, ResponseDTOs.Get.Shopping.AddressResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<Entities.Shopping.Cart, DTOs.Shopping.Cart>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal));

        CreateMap<DTOs.Shopping.Cart, ResponseDTOs.Get.Shopping.CartResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Subtotal, options => options.MapFrom(source => source.Subtotal));

        CreateMap<Entities.Shopping.CartItem, DTOs.Shopping.CartItem>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.IsDeleted, options => options.MapFrom(source => source.IsDeleted));

        CreateMap<DTOs.Shopping.CartItem, ResponseDTOs.Get.Shopping.CartItemResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ImageUrl, options => options.MapFrom(source => source.ImageUrl))
            .ForMember(destination => destination.Origin, options => options.MapFrom(source => source.Origin))
            .ForMember(destination => destination.Season, options => options.MapFrom(source => source.Season))
            .ForMember(destination => destination.Grade, options => options.MapFrom(source => source.Grade))
            .ForMember(destination => destination.PackedOn, options => options.MapFrom(source => source.PackedOn))
            .ForMember(destination => destination.StorageInstructions, options => options.MapFrom(source => source.StorageInstructions))
            .ForMember(destination => destination.CertificationName, options => options.MapFrom(source => source.CertificationName))
            .ForMember(destination => destination.CertificationReference, options => options.MapFrom(source => source.CertificationReference))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.SKU, options => options.MapFrom(source => source.SKU))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.UnitPrice, options => options.MapFrom(source => source.UnitPrice))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.LineTotal, options => options.MapFrom(source => source.LineTotal))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.IsDeleted, options => options.MapFrom(source => source.IsDeleted));

        CreateMap<Entities.Shopping.CouponOffer, DTOs.Shopping.CouponOffer>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.EligibleSubtotal, options => options.MapFrom(source => source.EligibleSubtotal))
            .ForMember(destination => destination.EstimatedDiscount, options => options.MapFrom(source => source.EstimatedDiscount))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<DTOs.Shopping.CouponOffer, ResponseDTOs.Get.Shopping.CouponOfferResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.EligibleSubtotal, options => options.MapFrom(source => source.EligibleSubtotal))
            .ForMember(destination => destination.EstimatedDiscount, options => options.MapFrom(source => source.EstimatedDiscount))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Shopping.Coupon, ResponseDTOs.Get.Shopping.CouponResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<DTOs.Shopping.LoyaltyWallet, ResponseDTOs.Get.Shopping.LoyaltyWalletResponse>(MemberList.Destination)
            .ForMember(destination => destination.Balance, options => options.MapFrom(source => source.Balance))
            .ForMember(destination => destination.AvailablePoints, options => options.MapFrom(source => source.AvailablePoints))
            .ForMember(destination => destination.SpendPerPoint, options => options.MapFrom(source => source.SpendPerPoint))
            .ForMember(destination => destination.RedemptionPercent, options => options.MapFrom(source => source.RedemptionPercent))
            .ForMember(destination => destination.PointsExpire, options => options.MapFrom(source => source.PointsExpire))
            .ForMember(destination => destination.Entries, options => options.MapFrom(source => source.Entries));

        CreateMap<Entities.Shopping.LoyaltyShopSettings, DTOs.Shopping.LoyaltyShopSettings>(MemberList.Destination)
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit));

        CreateMap<DTOs.Shopping.LoyaltyShopSettings, ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse>(MemberList.Destination)
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled))
            .ForMember(destination => destination.CanEdit, options => options.MapFrom(source => source.CanEdit));

        CreateMap<Entities.Shopping.ProductAlert, DTOs.Shopping.ProductAlert>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.UserId, options => options.MapFrom(source => source.UserId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CurrentPrice, options => options.MapFrom(source => source.CurrentPrice))
            .ForMember(destination => destination.IsPublic, options => options.MapFrom(source => source.IsPublic))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.StockAlert, options => options.MapFrom(source => source.StockAlert))
            .ForMember(destination => destination.PriceAlert, options => options.MapFrom(source => source.PriceAlert))
            .ForMember(destination => destination.TargetPrice, options => options.MapFrom(source => source.TargetPrice))
            .ForMember(destination => destination.PriceCurrencyCode, options => options.MapFrom(source => source.PriceCurrencyCode))
            .ForMember(destination => destination.PricePaused, options => options.MapFrom(source => source.PricePaused))
            .ForMember(destination => destination.LastPrice, options => options.MapFrom(source => source.LastPrice))
            .ForMember(destination => destination.LastCurrencyCode, options => options.MapFrom(source => source.LastCurrencyCode))
            .ForMember(destination => destination.LastAvailable, options => options.MapFrom(source => source.LastAvailable))
            .ForMember(destination => destination.LastNotifiedOn, options => options.MapFrom(source => source.LastNotifiedOn));

        CreateMap<DTOs.Shopping.ProductAlert, ResponseDTOs.Get.Shopping.ProductAlertResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.UnitQuantity, options => options.MapFrom(source => source.UnitQuantity))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode))
            .ForMember(destination => destination.CurrentPrice, options => options.MapFrom(source => source.CurrentPrice))
            .ForMember(destination => destination.IsPublic, options => options.MapFrom(source => source.IsPublic))
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.StockAlert, options => options.MapFrom(source => source.StockAlert))
            .ForMember(destination => destination.PriceAlert, options => options.MapFrom(source => source.PriceAlert))
            .ForMember(destination => destination.TargetPrice, options => options.MapFrom(source => source.TargetPrice))
            .ForMember(destination => destination.PriceCurrencyCode, options => options.MapFrom(source => source.PriceCurrencyCode))
            .ForMember(destination => destination.PricePaused, options => options.MapFrom(source => source.PricePaused))
            .ForMember(destination => destination.LastNotifiedOn, options => options.MapFrom(source => source.LastNotifiedOn));

        CreateMap<Entities.Shopping.ShoppingPreference, DTOs.Shopping.ShoppingPreference>(MemberList.Destination)
            .ForMember(destination => destination.RecommendationsEnabled, options => options.MapFrom(source => source.RecommendationsEnabled));

        CreateMap<DTOs.Shopping.ShoppingPreference, ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse>(MemberList.Destination)
            .ForMember(destination => destination.RecommendationsEnabled, options => options.MapFrom(source => source.RecommendationsEnabled));

        CreateMap<Entities.Shopping.WishlistPageRecord, DTOs.Shopping.Wishlist>(MemberList.Destination)
            .ForMember(destination => destination.ReminderOn, options => options.MapFrom(source => source.ReminderOn))
            .ForMember(destination => destination.RepeatDays, options => options.MapFrom(source => source.RepeatDays))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name));

        CreateMap<PageResult<DTOs.Shopping.Wishlist>, PageResult<ResponseDTOs.Get.Shopping.WishlistResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(MemberList.Destination)
            .ForMember(destination => destination.ReminderOn, options => options.MapFrom(source => source.ReminderOn))
            .ForMember(destination => destination.RepeatDays, options => options.MapFrom(source => source.RepeatDays))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name));

        CreateMap<DTOs.Shopping.Wishlist, ResponseDTOs.Get.Shopping.WishlistResponse>(MemberList.Destination)
            .ForMember(destination => destination.ReminderOn, options => options.MapFrom(source => source.ReminderOn))
            .ForMember(destination => destination.RepeatDays, options => options.MapFrom(source => source.RepeatDays))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name));

        CreateMap<Entities.Shopping.WishlistItemPageRecord, DTOs.Shopping.WishlistItem>(MemberList.Destination)
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Price, options => options.MapFrom(source => source.Price))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<PageResult<DTOs.Shopping.WishlistItem>, PageResult<ResponseDTOs.Get.Shopping.WishlistItemResponse>>(MemberList.Destination)
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Page, options => options.MapFrom(source => source.Page))
            .ForMember(destination => destination.PageSize, options => options.MapFrom(source => source.PageSize))
            .ForMember(destination => destination.HasMore, options => options.MapFrom(source => source.HasMore))
            .ForMember(destination => destination.TotalCount, options => options.MapFrom(source => source.TotalCount));

        CreateMap<Entities.Shopping.WishlistItem, DTOs.Shopping.WishlistItem>(MemberList.Destination)
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Price, options => options.MapFrom(source => source.Price))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<DTOs.Shopping.WishlistItem, ResponseDTOs.Get.Shopping.WishlistItemResponse>(MemberList.Destination)
            .ForMember(destination => destination.IsAvailable, options => options.MapFrom(source => source.IsAvailable))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Price, options => options.MapFrom(source => source.Price))
            .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode));

        CreateMap<PostDTOs.Shopping.CreateAddressRequest, DTOs.Shopping.AddressInput>(MemberList.Destination)
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<PutDTOs.Shopping.UpdateAddressRequest, DTOs.Shopping.AddressInput>(MemberList.Destination)
            .ForMember(destination => destination.Label, options => options.MapFrom(source => source.Label))
            .ForMember(destination => destination.RecipientName, options => options.MapFrom(source => source.RecipientName))
            .ForMember(destination => destination.Phone, options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.AddressLine, options => options.MapFrom(source => source.AddressLine))
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.City))
            .ForMember(destination => destination.PostalCode, options => options.MapFrom(source => source.PostalCode))
            .ForMember(destination => destination.StateCode, options => options.MapFrom(source => source.StateCode))
            .ForMember(destination => destination.DeliveryInstructions, options => options.MapFrom(source => source.DeliveryInstructions))
            .ForMember(destination => destination.IsDefault, options => options.MapFrom(source => source.IsDefault));

        CreateMap<PostDTOs.Shopping.AddCartItemRequest, DTOs.Shopping.CartItemInput>(MemberList.Destination)
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PutDTOs.Shopping.UpdateCartItemRequest, DTOs.Shopping.CartItemInput>(MemberList.Destination)
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<PostDTOs.Shopping.CreateCouponRequest, DTOs.Shopping.CouponInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Shopping.UpdateCouponRequest, DTOs.Shopping.CouponInput>(MemberList.Destination)
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.MapFrom(source => source.Code))
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Shopping.SetShopLoyaltyParticipationRequest, DTOs.Shopping.LoyaltyParticipationInput>(MemberList.Destination)
            .ForMember(destination => destination.Enabled, options => options.MapFrom(source => source.Enabled));

        CreateMap<PutDTOs.Shopping.SetProductAlertRequest, DTOs.Shopping.ProductAlertInput>(MemberList.Destination)
            .ForMember(destination => destination.StockAlert, options => options.MapFrom(source => source.StockAlert))
            .ForMember(destination => destination.PriceAlert, options => options.MapFrom(source => source.PriceAlert))
            .ForMember(destination => destination.TargetPrice, options => options.MapFrom(source => source.TargetPrice));

        CreateMap<PutDTOs.Shopping.SetShoppingPreferenceRequest, DTOs.Shopping.ShoppingPreferenceInput>(MemberList.Destination)
            .ForMember(destination => destination.RecommendationsEnabled, options => options.MapFrom(source => source.RecommendationsEnabled));

        CreateMap<PutDTOs.Shopping.SetWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>(MemberList.Destination)
            .ForMember(destination => destination.ReminderOn, options => options.MapFrom(source => source.ReminderOn))
            .ForMember(destination => destination.RepeatDays, options => options.MapFrom(source => source.RepeatDays));

        CreateMap<PostDTOs.Shopping.CompleteWishlistReminderRequest, DTOs.Shopping.WishlistReminderInput>(MemberList.Destination)
            .ForMember(destination => destination.ReminderOn, options => options.MapFrom(source => source.ReminderOn))
            .ForMember(destination => destination.RepeatDays, options => options.MapFrom(source => source.RepeatDays));

        CreateMap<PostDTOs.Shopping.CreateWishlistRequest, DTOs.Shopping.WishlistInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name));

        CreateMap<PutDTOs.Shopping.UpdateWishlistRequest, DTOs.Shopping.WishlistInput>(MemberList.Destination)
            .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name));

        CreateMap<PutDTOs.Shopping.UpdateWishlistItemQuantityRequest, DTOs.Shopping.WishlistItemInput>(MemberList.Destination)
            .ForMember(destination => destination.Quantity, options => options.MapFrom(source => source.Quantity));

        CreateMap<DTOs.Shopping.CouponInput, Entities.Shopping.Coupon>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.Code, options => options.Ignore())
            .ForMember(destination => destination.DiscountType, options => options.MapFrom(source => source.DiscountType))
            .ForMember(destination => destination.DiscountValue, options => options.MapFrom(source => source.DiscountValue))
            .ForMember(destination => destination.MinimumOrder, options => options.MapFrom(source => source.MinimumOrder))
            .ForMember(destination => destination.StartsAt, options => options.MapFrom(source => source.StartsAt))
            .ForMember(destination => destination.EndsAt, options => options.MapFrom(source => source.EndsAt))
            .ForMember(destination => destination.UsageLimit, options => options.MapFrom(source => source.UsageLimit))
            .ForMember(destination => destination.IsActive, options => options.MapFrom(source => source.IsActive));

        CreateMap<PutDTOs.Shopping.SetDefaultAddressRequest, DTOs.Shopping.SetDefaultAddressInput>(MemberList.Destination)
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId));

        CreateMap<DeleteDTOs.Shopping.DeleteAddressRequest, DTOs.Shopping.DeleteAddressInput>(MemberList.Destination)
            .ForMember(destination => destination.AddressId, options => options.MapFrom(source => source.AddressId));

        CreateMap<DeleteDTOs.Shopping.DeleteWishlistRequest, DTOs.Shopping.DeleteWishlistInput>(MemberList.Destination)
            .ForMember(destination => destination.WishlistId, options => options.MapFrom(source => source.WishlistId));

        CreateMap<PostDTOs.Shopping.WishlistAddItemRequest, DTOs.Shopping.WishlistAddItemInput>(MemberList.Destination)
            .ForMember(destination => destination.WishlistId, options => options.MapFrom(source => source.WishlistId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId));

        CreateMap<DeleteDTOs.Shopping.WishlistRemoveItemRequest, DTOs.Shopping.WishlistRemoveItemInput>(MemberList.Destination)
            .ForMember(destination => destination.WishlistId, options => options.MapFrom(source => source.WishlistId))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId));

        CreateMap<DeleteDTOs.Shopping.DeleteProductAlertRequest, DTOs.Shopping.DeleteProductAlertInput>(MemberList.Destination)
            .ForMember(destination => destination.VariantId, options => options.MapFrom(source => source.VariantId));

        CreateMap<DeleteDTOs.Shopping.DeleteCouponsRequest, DTOs.Shopping.DeleteCouponsInput>(MemberList.Destination)
            .ForMember(destination => destination.CouponId, options => options.MapFrom(source => source.CouponId));

        CreateMap<DeleteDTOs.Shopping.CartRemoveItemRequest, DTOs.Shopping.CartRemoveItemInput>(MemberList.Destination)
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId));

        // Support mappings
        CreateMap<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(MemberList.Destination)
            .ForMember(destination => destination.Case, options => options.MapFrom(source => source.Case))
            .ForMember(destination => destination.Messages, options => options.MapFrom(source => source.Messages))
            .ForMember(destination => destination.Attachments, options => options.MapFrom(source => source.Attachments));

        CreateMap<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(MemberList.Destination)
            .ForMember(destination => destination.Case, options => options.MapFrom(source => source.Case))
            .ForMember(destination => destination.Messages, options => options.MapFrom(source => source.Messages))
            .ForMember(destination => destination.Attachments, options => options.MapFrom(source => source.Attachments));

        CreateMap<Entities.Support.SupportCase, DTOs.Support.SupportCase>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.IssueType, options => options.MapFrom(source => source.IssueType))
            .ForMember(destination => destination.AffectedQuantity, options => options.MapFrom(source => source.AffectedQuantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.ResolutionNote, options => options.MapFrom(source => source.ResolutionNote))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.CanResolve, options => options.MapFrom(source => source.CanResolve))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CustomerUserId, options => options.MapFrom(source => source.CustomerUserId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.Subject, options => options.MapFrom(source => source.Subject))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn));

        CreateMap<Entities.Support.SupportCasePageRecord, DTOs.Support.SupportCase>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.IssueType, options => options.MapFrom(source => source.IssueType))
            .ForMember(destination => destination.AffectedQuantity, options => options.MapFrom(source => source.AffectedQuantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.ResolutionNote, options => options.MapFrom(source => source.ResolutionNote))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.CanResolve, options => options.MapFrom(source => source.CanResolve))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.CustomerUserId, options => options.MapFrom(source => source.CustomerUserId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.Subject, options => options.MapFrom(source => source.Subject))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn));

        CreateMap<DTOs.Support.SupportCase, ResponseDTOs.Get.Support.SupportCaseResponse>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.IssueType, options => options.MapFrom(source => source.IssueType))
            .ForMember(destination => destination.AffectedQuantity, options => options.MapFrom(source => source.AffectedQuantity))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.UnitName, options => options.MapFrom(source => source.UnitName))
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.ResolutionNote, options => options.MapFrom(source => source.ResolutionNote))
            .ForMember(destination => destination.ResolvedOn, options => options.MapFrom(source => source.ResolvedOn))
            .ForMember(destination => destination.CanResolve, options => options.MapFrom(source => source.CanResolve))
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.OrderId, options => options.MapFrom(source => source.OrderId))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.OrderNumber, options => options.MapFrom(source => source.OrderNumber))
            .ForMember(destination => destination.ShopName, options => options.MapFrom(source => source.ShopName))
            .ForMember(destination => destination.Subject, options => options.MapFrom(source => source.Subject))
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn))
            .ForMember(destination => destination.UpdatedOn, options => options.MapFrom(source => source.UpdatedOn));

        CreateMap<Entities.Support.SupportMessage, DTOs.Support.SupportMessage>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CaseId, options => options.MapFrom(source => source.CaseId))
            .ForMember(destination => destination.AuthorUserId, options => options.MapFrom(source => source.AuthorUserId))
            .ForMember(destination => destination.AuthorName, options => options.MapFrom(source => source.AuthorName))
            .ForMember(destination => destination.AuthorRole, options => options.MapFrom(source => source.AuthorRole))
            .ForMember(destination => destination.Body, options => options.MapFrom(source => source.Body))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Support.SupportMessage, ResponseDTOs.Get.Support.SupportMessageResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CaseId, options => options.MapFrom(source => source.CaseId))
            .ForMember(destination => destination.AuthorUserId, options => options.MapFrom(source => source.AuthorUserId))
            .ForMember(destination => destination.AuthorName, options => options.MapFrom(source => source.AuthorName))
            .ForMember(destination => destination.AuthorRole, options => options.MapFrom(source => source.AuthorRole))
            .ForMember(destination => destination.Body, options => options.MapFrom(source => source.Body))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Support.SupportAttachment, DTOs.Support.SupportAttachment>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CaseId, options => options.MapFrom(source => source.CaseId))
            .ForMember(destination => destination.MessageId, options => options.MapFrom(source => source.MessageId))
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Size, options => options.MapFrom(source => source.Size))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<DTOs.Support.SupportAttachment, ResponseDTOs.Get.Support.SupportAttachmentResponse>(MemberList.Destination)
            .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CaseId, options => options.MapFrom(source => source.CaseId))
            .ForMember(destination => destination.MessageId, options => options.MapFrom(source => source.MessageId))
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Size, options => options.MapFrom(source => source.Size))
            .ForMember(destination => destination.CreatedOn, options => options.MapFrom(source => source.CreatedOn));

        CreateMap<Entities.Support.SupportAttachmentFile, DTOs.Files.FileContent>(MemberList.Destination)
            .ForMember(destination => destination.FileName, options => options.MapFrom(source => source.FileName))
            .ForMember(destination => destination.ContentType, options => options.MapFrom(source => source.ContentType))
            .ForMember(destination => destination.Content, options => options.MapFrom(source => source.Bytes));

        CreateMap<DTOs.Support.SupportCreateInput, Entities.Support.SupportCase>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.Ignore())
            .ForMember(destination => destination.IssueType, options => options.Ignore())
            .ForMember(destination => destination.AffectedQuantity, options => options.Ignore())
            .ForMember(destination => destination.ProductName, options => options.Ignore())
            .ForMember(destination => destination.UnitName, options => options.Ignore())
            .ForMember(destination => destination.Resolution, options => options.Ignore())
            .ForMember(destination => destination.ResolutionNote, options => options.Ignore())
            .ForMember(destination => destination.ResolvedOn, options => options.Ignore())
            .ForMember(destination => destination.CanResolve, options => options.Ignore())
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.OrderId, options => options.Ignore())
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.ShopId, options => options.Ignore())
            .ForMember(destination => destination.CustomerUserId, options => options.Ignore())
            .ForMember(destination => destination.OrderNumber, options => options.Ignore())
            .ForMember(destination => destination.ShopName, options => options.Ignore())
            .ForMember(destination => destination.Subject, options => options.MapFrom(source => source.Subject))
            .ForMember(destination => destination.Status, options => options.Ignore())
            .ForMember(destination => destination.CreatedOn, options => options.Ignore())
            .ForMember(destination => destination.UpdatedOn, options => options.Ignore());

        CreateMap<PutDTOs.Support.ResolveQualityIssueRequest, DTOs.Support.QualityResolutionInput>(MemberList.Destination)
            .ForMember(destination => destination.Resolution, options => options.MapFrom(source => source.Resolution))
            .ForMember(destination => destination.Note, options => options.MapFrom(source => source.Note));

        CreateMap<PostDTOs.Support.CreateSupportRequest, DTOs.Support.SupportCreateInput>(MemberList.Destination)
            .ForMember(destination => destination.OrderItemId, options => options.MapFrom(source => source.OrderItemId))
            .ForMember(destination => destination.IssueType, options => options.MapFrom(source => source.IssueType))
            .ForMember(destination => destination.AffectedQuantity, options => options.MapFrom(source => source.AffectedQuantity))
            .ForMember(destination => destination.ShopOrderId, options => options.MapFrom(source => source.ShopOrderId))
            .ForMember(destination => destination.Subject, options => options.MapFrom(source => source.Subject))
            .ForMember(destination => destination.Message, options => options.MapFrom(source => source.Message));

        CreateMap<PostDTOs.Support.ReplySupportRequest, DTOs.Support.SupportMessageInput>(MemberList.Destination)
            .ForMember(destination => destination.Body, options => options.MapFrom(source => source.Body));

        CreateMap<PutDTOs.Support.SetSupportStatusRequest, DTOs.Support.SupportStatusInput>(MemberList.Destination)
            .ForMember(destination => destination.Status, options => options.MapFrom(source => source.Status));

        // Tax mappings
        CreateMap<Entities.Tax.BranchTaxSettings, DTOs.Tax.BranchTaxSettings>(MemberList.Destination)
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.DeliveryGstRate, options => options.MapFrom(source => source.DeliveryGstRate))
            .ForMember(destination => destination.DeliverySacCode, options => options.MapFrom(source => source.DeliverySacCode))
            .ForMember(destination => destination.UseUtgst, options => options.MapFrom(source => source.UseUtgst))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<DTOs.Tax.BranchTaxSettings, ResponseDTOs.Get.Tax.BranchTaxSettingsResponse>(MemberList.Destination)
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.DeliveryGstRate, options => options.MapFrom(source => source.DeliveryGstRate))
            .ForMember(destination => destination.DeliverySacCode, options => options.MapFrom(source => source.DeliverySacCode))
            .ForMember(destination => destination.UseUtgst, options => options.MapFrom(source => source.UseUtgst))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<Entities.Tax.CheckoutTaxSummary, DTOs.Tax.CheckoutTaxSummary>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.PricesIncludeTax, options => options.MapFrom(source => source.PricesIncludeTax))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments));

        CreateMap<DTOs.Tax.CheckoutTaxSummary, ResponseDTOs.Get.Tax.CheckoutTaxSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.PricesIncludeTax, options => options.MapFrom(source => source.PricesIncludeTax))
            .ForMember(destination => destination.Shipments, options => options.MapFrom(source => source.Shipments));

        CreateMap<Entities.Tax.ShipmentTaxSummary, DTOs.Tax.ShipmentTaxSummary>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.SellerStateCode, options => options.MapFrom(source => source.SellerStateCode))
            .ForMember(destination => destination.SupplyStateCode, options => options.MapFrom(source => source.SupplyStateCode))
            .ForMember(destination => destination.SellerStateName, options => options.MapFrom(source => source.SellerStateName))
            .ForMember(destination => destination.SupplyStateName, options => options.MapFrom(source => source.SupplyStateName))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Delivery, options => options.MapFrom(source => source.Delivery));

        CreateMap<DTOs.Tax.ShipmentTaxSummary, ResponseDTOs.Get.Tax.ShipmentTaxSummaryResponse>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.ShopId, options => options.MapFrom(source => source.ShopId))
            .ForMember(destination => destination.BranchId, options => options.MapFrom(source => source.BranchId))
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.SellerStateCode, options => options.MapFrom(source => source.SellerStateCode))
            .ForMember(destination => destination.SupplyStateCode, options => options.MapFrom(source => source.SupplyStateCode))
            .ForMember(destination => destination.SellerStateName, options => options.MapFrom(source => source.SellerStateName))
            .ForMember(destination => destination.SupplyStateName, options => options.MapFrom(source => source.SupplyStateName))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items))
            .ForMember(destination => destination.Delivery, options => options.MapFrom(source => source.Delivery));

        CreateMap<Entities.Tax.OrderTaxLine, DTOs.Tax.OrderTaxLine>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<DTOs.Tax.OrderTaxLine, ResponseDTOs.Get.Tax.OrderTaxLineResponse>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount))
            .ForMember(destination => destination.ProductVariantId, options => options.MapFrom(source => source.ProductVariantId))
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.ProductName))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<Entities.Tax.TaxAmounts, DTOs.Tax.TaxAmounts>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        CreateMap<DTOs.Tax.TaxAmounts, ResponseDTOs.Get.Tax.TaxAmountsResponse>(MemberList.Destination)
            .ForMember(destination => destination.TaxableAmount, options => options.MapFrom(source => source.TaxableAmount))
            .ForMember(destination => destination.CgstAmount, options => options.MapFrom(source => source.CgstAmount))
            .ForMember(destination => destination.SgstAmount, options => options.MapFrom(source => source.SgstAmount))
            .ForMember(destination => destination.UtgstAmount, options => options.MapFrom(source => source.UtgstAmount))
            .ForMember(destination => destination.IgstAmount, options => options.MapFrom(source => source.IgstAmount))
            .ForMember(destination => destination.TaxAmount, options => options.MapFrom(source => source.TaxAmount))
            .ForMember(destination => destination.DiscountAmount, options => options.MapFrom(source => source.DiscountAmount))
            .ForMember(destination => destination.GrossAmount, options => options.MapFrom(source => source.GrossAmount));

        CreateMap<Entities.Tax.ProductTaxSettings, DTOs.Tax.ProductTaxSettings>(MemberList.Destination)
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<DTOs.Tax.ProductTaxSettings, ResponseDTOs.Get.Tax.ProductTaxSettingsResponse>(MemberList.Destination)
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode))
            .ForMember(destination => destination.ProductId, options => options.MapFrom(source => source.ProductId))
            .ForMember(destination => destination.IsConfigured, options => options.MapFrom(source => source.IsConfigured));

        CreateMap<DTOs.Tax.BranchTaxInput, Entities.Tax.BranchTaxConfiguration>(MemberList.Destination)
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.DeliveryGstRate, options => options.MapFrom(source => source.DeliveryGstRate))
            .ForMember(destination => destination.DeliverySacCode, options => options.MapFrom(source => source.DeliverySacCode))
            .ForMember(destination => destination.UseUtgst, options => options.MapFrom(source => source.UseUtgst));

        CreateMap<DTOs.Tax.ProductTaxInput, Entities.Tax.ProductTaxConfiguration>(MemberList.Destination)
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode));

        CreateMap<PutDTOs.Tax.SetBranchTaxRequest, DTOs.Tax.BranchTaxInput>(MemberList.Destination)
            .ForMember(destination => destination.Gstin, options => options.MapFrom(source => source.Gstin))
            .ForMember(destination => destination.DeliveryGstRate, options => options.MapFrom(source => source.DeliveryGstRate))
            .ForMember(destination => destination.DeliverySacCode, options => options.MapFrom(source => source.DeliverySacCode))
            .ForMember(destination => destination.UseUtgst, options => options.MapFrom(source => source.UseUtgst));

        CreateMap<PutDTOs.Tax.SetProductTaxRequest, DTOs.Tax.ProductTaxInput>(MemberList.Destination)
            .ForMember(destination => destination.GstRate, options => options.MapFrom(source => source.GstRate))
            .ForMember(destination => destination.HsnCode, options => options.MapFrom(source => source.HsnCode));

        // Validation mappings
        CreateMap<GetDTOs.Validation.SearchRequest, DTOs.Validation.LookupInput>(MemberList.Destination)
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query));

        CreateMap<GetDTOs.Validation.SearchCandidatesRequest, DTOs.Validation.LookupInput>(MemberList.Destination)
            .ForMember(destination => destination.Query, options => options.MapFrom(source => source.Query));
    }
}
