using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class SharingControllerTests
{
    [Theory, RandomData]
    public void GetShares_Works(SubsonicRequest request)
    {
        new SharingController().GetShares(request).Assert().IsNot(null);
    }
}
