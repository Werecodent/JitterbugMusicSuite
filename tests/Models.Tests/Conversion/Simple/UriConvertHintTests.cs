using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Simple;

public class UriConvertHintTests : BaseConvertHintTests<UriConvertHintTests, Uri?>
{
    protected override IConvertHint<UriConvertHintTests> CreateHint(
        string name,
        Func<UriConvertHintTests, Uri?> getter,
        Action<UriConvertHintTests, Uri?> setter
    )
    {
        return new UriConvertHint<UriConvertHintTests>(name, getter, setter);
    }
}
