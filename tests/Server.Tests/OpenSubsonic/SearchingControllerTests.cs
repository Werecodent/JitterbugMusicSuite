using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class SearchingControllerTests
{
    [Theory, RandomData]
    public void Search_Works(SubsonicRequest request)
    {
        new SearchingController().Search(request).Assert().IsNot(null);
    }
}
