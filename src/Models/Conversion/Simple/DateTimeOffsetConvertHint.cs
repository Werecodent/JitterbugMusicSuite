using System.Globalization;

namespace Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

/// <inheritdoc/>
public sealed class DateTimeOffsetConvertHint<T>(
    string name,
    Func<T, DateTimeOffset?> getter,
    Action<T, DateTimeOffset?> setter
) : BaseSimpleConvertHint<T, DateTimeOffset?>(name, getter, setter)
{
    /// <inheritdoc/>
    protected override string? ConvertToString(DateTimeOffset? value)
    {
        return value?.ToString("o", CultureInfo.InvariantCulture);
    }

    /// <inheritdoc/>
    protected override DateTimeOffset? ConvertToData(string? value)
    {
        return (value != null) ? DateTime.Parse(value, CultureInfo.InvariantCulture) : null;
    }
}
