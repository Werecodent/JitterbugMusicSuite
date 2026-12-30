using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class MediaRetrievalControllerTests
{
    [Theory, RandomData]
    public void GetLyrics_Works(SubsonicRequest request)
    {
        new MediaRetrievalController().GetLyrics(request).Assert().IsNot(null);
    }
}
