using FreshCart.Common.Dto.Shopping;
using FreshCart.Common.Entities.Shopping;
using FreshCart.Common.Responses.Get.Shopping;

namespace FreshCart.Service.Shopping;
internal static class LoyaltyEntryMapper
{
    internal static LoyaltyEntryDto ToDto(LoyaltyLedgerEntity entity, string description)
    {
        return new LoyaltyEntryDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            OrderNumber = entity.OrderNumber,
            Kind = entity.Kind,
            Points = entity.Points,
            Description = description,
            CreatedOn = entity.CreatedOn
        };
    }

    internal static LoyaltyEntryResponse ToResponse(LoyaltyEntryDto dto)
    {
        return new LoyaltyEntryResponse
        {
            Id = dto.Id,
            OrderId = dto.OrderId,
            OrderNumber = dto.OrderNumber,
            Kind = dto.Kind,
            Points = dto.Points,
            Description = dto.Description,
            CreatedOn = dto.CreatedOn
        };
    }
}
