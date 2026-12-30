using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class DoubleConvertHintTests : BaseConvertHintTests<DoubleConvertHintTests, double?>
{
    protected override IConvertHint<DoubleConvertHintTests> CreateHint(
        string name,
        Func<DoubleConvertHintTests, double?> getter,
        Action<DoubleConvertHintTests, double?> setter
    )
    {
        return new DoubleConvertHint<DoubleConvertHintTests>(name, getter, setter);
    }
}
