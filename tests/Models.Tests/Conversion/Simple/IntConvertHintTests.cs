using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class IntConvertHintTests : BaseConvertHintTests<IntConvertHintTests, int?>
{
    protected override IConvertHint<IntConvertHintTests> CreateHint(
        string name,
        Func<IntConvertHintTests, int?> getter,
        Action<IntConvertHintTests, int?> setter
    )
    {
        return new IntConvertHint<IntConvertHintTests>(name, getter, setter);
    }
}
