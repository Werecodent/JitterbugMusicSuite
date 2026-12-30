namespace Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

/// <inheritdoc/>
public sealed class BoolConvertHint<T>(string name, Func<T, bool?> getter, Action<T, bool?> setter)
    : BaseSimpleConvertHint<T, bool?>(name, getter, setter)
{
    /// <inheritdoc/>
    protected override string? ConvertToString(bool? value)
    {
        if (value == null)
        {
            return null;
        }
        else if (value.Value)
        {
            return "true";
        }
        else
        {
            return "false";
        }
    }

    /// <inheritdoc/>
    protected override bool? ConvertToData(string? value)
    {
        return (value == null) ? null : value == "true";
    }
}
