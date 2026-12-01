using Dapper;
using System.Data;
using System.Globalization;

namespace FreshCart.Repository.Persistence;

public sealed class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override DateOnly Parse(object value)
    {
        if (value is DateTime dateTime)
            return DateOnly.FromDateTime(dateTime);

        if (value is DateOnly date)
            return date;

        if (value is string text && DateOnly.TryParseExact(
                text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
            return parsedDate;

        throw new DataException($"Cannot convert {value.GetType().Name} to {nameof(DateOnly)}.");
    }

    public override void SetValue(IDbDataParameter parameter, DateOnly value)
    {
        parameter.DbType = DbType.Date;
        parameter.Value = value.ToDateTime(TimeOnly.MinValue);
    }
}
