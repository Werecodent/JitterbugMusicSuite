using Werecodent.JitterbugMusicSuite.Models.Conversion.Series;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Series;

public class IntSeriesConvertHintTests
    : BaseSeriesConvertHint<IntSeriesConvertHintTests, IEnumerable<int>>
{
    protected override ISeriesConvertHint<IntSeriesConvertHintTests> CreateSeriesHint(
        string? seriesName,
        string itemName,
        Func<IntSeriesConvertHintTests, IEnumerable<int>?> getter,
        Action<IntSeriesConvertHintTests, IEnumerable<int>?> setter
    )
    {
        return new IntSeriesConvertHint<IntSeriesConvertHintTests>(
            seriesName,
            itemName,
            getter,
            setter
        );
    }
}
