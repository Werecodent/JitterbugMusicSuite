using Werecodent.JitterbugMusicSuite.Models.Conversion.Series;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Series;

public class StringSeriesConvertHintTests
    : BaseSeriesConvertHint<StringSeriesConvertHintTests, IEnumerable<string>>
{
    protected override ISeriesConvertHint<StringSeriesConvertHintTests> CreateSeriesHint(
        string? seriesName,
        string itemName,
        Func<StringSeriesConvertHintTests, IEnumerable<string>?> getter,
        Action<StringSeriesConvertHintTests, IEnumerable<string>?> setter
    )
    {
        return new StringSeriesConvertHint<StringSeriesConvertHintTests>(
            seriesName,
            itemName,
            getter,
            setter
        );
    }
}
