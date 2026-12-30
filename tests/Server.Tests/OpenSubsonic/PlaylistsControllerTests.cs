using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class PlaylistsControllerTests
{
    [Theory, RandomData]
    public void GetPlaylists_Works(SubsonicRequest request)
    {
        new PlaylistsController().GetPlaylists(request).Assert().IsNot(null);
    }
}
