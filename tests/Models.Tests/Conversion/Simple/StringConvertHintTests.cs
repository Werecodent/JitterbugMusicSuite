using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class StringConvertHintTests : BaseConvertHintTests<StringConvertHintTests, string>
{
    protected override IConvertHint<StringConvertHintTests> CreateHint(
        string name,
        Func<StringConvertHintTests, string?> getter,
        Action<StringConvertHintTests, string?> setter
    )
    {
        return new StringConvertHint<StringConvertHintTests>(name, getter, setter);
    }
}
