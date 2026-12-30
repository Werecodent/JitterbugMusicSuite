using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class SystemControllerTests
{
    [Theory, RandomData]
    public void Ping_Works(SubsonicRequest request)
    {
        new SystemController().Ping(request).Assert().IsNot(null);
    }

    [Theory, RandomData]
    public void GetLicense_Works(SubsonicRequest request)
    {
        new SystemController().GetLicense(request).Assert().IsNot(null);
    }

    [Theory, RandomData]
    public void GetSupportedExtensions_Works(SubsonicRequest request)
    {
        new SystemController().GetSupportedExtensions(request).Assert().IsNot(null);
    }
}
