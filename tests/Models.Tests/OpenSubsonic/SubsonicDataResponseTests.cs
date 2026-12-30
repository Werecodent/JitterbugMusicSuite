using System.Xml.Serialization;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic;

public class SubsonicDataResponseTests
{
    [Fact]
    internal void RoundTripsViaJson()
    {
        Tools.Tester.VerifyJsonSerialization<SubsonicDataResponse<LicenseDto>>();
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaJson()
    {
        SubsonicDataResponse<LicenseDto> original = new()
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
        Tools.Tester.VerifyXmlSerialization<SubsonicDataResponse<LicenseDto>>();
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaXml()
    {
        SubsonicDataResponse<LicenseDto> original = new()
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
        SubsonicDataResponse<LicenseDto> original = new()
        {
            Status = null,
            Version = null,
            Type = null,
            ServerVersion = null,
            OpenSubsonic = null,
        };
        SubsonicDataResponse<LicenseDto> dupe = new() { JsonDataProvider = null };

        original.Assert().Is(dupe);
    }

    [Theory, RandomData]
    internal virtual void GetSchema_IsNull(SubsonicDataResponse<LicenseDto> original)
    {
        original.GetSchema().Assert().Is(null);
    }
}
