using FreshCart.Common.Auth;
using FreshCart.Common.Dto.Auth;
using FreshCart.Common.Dto.Shopping;
using FreshCart.Common.Entities.Shopping;
using FreshCart.Common.Responses.Get.Shopping;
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

        config.NewConfig<LoyaltyLedgerEntity, LoyaltyEntryDto>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.Kind, source => source.Kind)
            .Map(destination => destination.Points, source => source.Points)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Ignore(destination => destination.Description);

        config.NewConfig<LoyaltyEntryDto, LoyaltyEntryResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.OrderId, source => source.OrderId)
            .Map(destination => destination.OrderNumber, source => source.OrderNumber)
            .Map(destination => destination.Kind, source => source.Kind)
            .Map(destination => destination.Points, source => source.Points)
            .Map(destination => destination.Description, source => source.Description)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn);

        // Users: managed read model, DTO and public response

        config.NewConfig<ManagedUserRecord, ManagedUserDto>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.HasProfilePicture, source => source.HasProfilePicture)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn)
            .Ignore(destination => destination.Roles);

        config.NewConfig<ManagedUserDto, ManagedUserResponse>()
            .IgnoreNonMapped(true)
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.HasProfilePicture, source => source.HasProfilePicture)
            .Map(destination => destination.Email, source => source.Email)
            .Map(destination => destination.DisplayName, source => source.DisplayName)
            .Map(destination => destination.PhoneNumber, source => source.PhoneNumber)
            .Map(destination => destination.CreatedOn, source => source.CreatedOn)
            .Map(destination => destination.UpdatedOn, source => source.UpdatedOn)
            .Map(destination => destination.Roles, source => source.Roles);
    }
}
