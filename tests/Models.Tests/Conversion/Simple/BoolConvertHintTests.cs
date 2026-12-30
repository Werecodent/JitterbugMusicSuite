using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class BoolConvertHintTests : BaseConvertHintTests<BoolConvertHintTests, bool?>
{
    protected override IConvertHint<BoolConvertHintTests> CreateHint(
        string name,
        Func<BoolConvertHintTests, bool?> getter,
        Action<BoolConvertHintTests, bool?> setter
    )
    {
        return new BoolConvertHint<BoolConvertHintTests>(name, getter, setter);
    }
}
