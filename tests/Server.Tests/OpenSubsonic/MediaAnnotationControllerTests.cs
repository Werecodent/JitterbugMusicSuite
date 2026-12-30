using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class MediaAnnotationControllerTests
{
    [Theory, RandomData]
    public void PutStar_Works(SubsonicRequest request)
    {
        new MediaAnnotationController().PutStar(request).Assert().IsNot(null);
    }
}
