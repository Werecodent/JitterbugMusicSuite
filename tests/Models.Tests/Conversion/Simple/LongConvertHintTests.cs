using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class LongConvertHintTests : BaseConvertHintTests<LongConvertHintTests, long?>
{
    protected override IConvertHint<LongConvertHintTests> CreateHint(
        string name,
        Func<LongConvertHintTests, long?> getter,
        Action<LongConvertHintTests, long?> setter
    )
    {
        return new LongConvertHint<LongConvertHintTests>(name, getter, setter);
    }
}
