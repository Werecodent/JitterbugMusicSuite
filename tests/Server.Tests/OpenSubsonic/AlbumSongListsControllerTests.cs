using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class AlbumSongListsControllerTests
{
    [Theory, RandomData]
    public void GetAlbumList_Works(SubsonicRequest request)
    {
        new AlbumSongListsController().GetAlbumList(request).Assert().IsNot(null);
    }
}
