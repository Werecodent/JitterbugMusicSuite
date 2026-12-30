using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic;

public class SubsonicSeriesResponseTests
{
    [Fact]
    internal void RoundTripsViaJson()
    {
        Tools.Tester.VerifyJsonSerialization<SubsonicSeriesResponse<ExtensionDto>>();
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaJson()
    {
        SubsonicSeriesResponse<ExtensionDto> original = new()
        {
            Status = null,
            Version = null,
            Type = null,
            ServerVersion = null,
            OpenSubsonic = null,
        };
        Tools.Tester.VerifyJsonSerialization(original);
    }

    [Fact]
    internal void RoundTripsViaXml()
    {
        Tools.Tester.VerifyXmlSerialization<SubsonicSeriesResponse<ExtensionDto>>();
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaXml()
    {
        SubsonicSeriesResponse<ExtensionDto> original = new()
        {
            Status = null,
            Version = null,
            Type = null,
            ServerVersion = null,
            OpenSubsonic = null,
        };
        Tools.Tester.VerifyXmlSerialization(original);
    }

    [Fact]
    internal virtual void NullDictViaJsonResets()
    {
        SubsonicSeriesResponse<ExtensionDto> original = new()
        {
            Status = null,
            Version = null,
            Type = null,
            ServerVersion = null,
            OpenSubsonic = null,
        };
        SubsonicSeriesResponse<ExtensionDto> dupe = new() { JsonDataProvider = null };

        original.Assert().Is(dupe);
    }

    [Theory, RandomData]
    internal virtual void GetSchema_IsNull(SubsonicSeriesResponse<ExtensionDto> original)
    {
        original.GetSchema().Assert().Is(null);
    }
}
