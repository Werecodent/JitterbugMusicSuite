using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.Browsing;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic.Browsing;

public class ArtistsDtoTests : BaseSubsonicDtoTests<ArtistsDto>
{
    [Theory, RandomData]
    internal void CombinedIgnoredArticles_NullSafe(ArtistsDto original)
    {
        original.CombinedIgnoredArticles = null;
        original.CombinedIgnoredArticles.Assert().Is(null);
    }
}
