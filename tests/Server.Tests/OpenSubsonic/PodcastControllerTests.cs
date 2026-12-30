using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class PodcastControllerTests
{
    [Theory, RandomData]
    public void GetPodcasts_Works(SubsonicRequest request)
    {
        new PodcastController().GetPodcasts(request).Assert().IsNot(null);
    }
}
