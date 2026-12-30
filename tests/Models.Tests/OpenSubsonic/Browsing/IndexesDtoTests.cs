using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.Browsing;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic.Browsing;

public class IndexesDtoTests : BaseSubsonicDtoTests<IndexesDto>
{
    [Theory, RandomData]
    internal void CombinedIgnoredArticles_NullSafe(IndexesDto original)
    {
        original.CombinedIgnoredArticles = null;
        original.CombinedIgnoredArticles.Assert().Is(null);
    }
}
