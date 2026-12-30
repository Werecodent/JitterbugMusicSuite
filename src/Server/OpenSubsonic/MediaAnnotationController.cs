using Microsoft.AspNetCore.Mvc;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;

namespace Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;

/// <summary>Endpoints for the OpenSubsonic System category.</summary>
[ApiController, Route("rest")]
public sealed class MediaAnnotationController : ControllerBase
{
    /// <summary>A subsonic-response element with a nested musicFolders element on success.</summary>
    /// <param name="options"><inheritdoc cref="SubsonicRequest" path="/summary"/></param>
    /// <returns><inheritdoc cref="NoContentDto" path="/summary"/></returns>
    [HttpPut("star")]
    public SubsonicDataResponse<NoContentDto> PutStar([FromQuery] SubsonicRequest options)
    {
        return new SubsonicDataResponse<NoContentDto>();
    }
}
