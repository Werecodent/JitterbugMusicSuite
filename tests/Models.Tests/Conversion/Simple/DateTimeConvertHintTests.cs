using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class DateTimeConvertHintTests : BaseConvertHintTests<DateTimeConvertHintTests, DateTime?>
{
    protected override IConvertHint<DateTimeConvertHintTests> CreateHint(
        string name,
        Func<DateTimeConvertHintTests, DateTime?> getter,
        Action<DateTimeConvertHintTests, DateTime?> setter
    )
    {
        return new DateTimeConvertHint<DateTimeConvertHintTests>(name, getter, setter);
    }
}
