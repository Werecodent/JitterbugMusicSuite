using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Werecodent.JitterbugMusicSuite.Models.Tests.Conversion;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic;

public class SubsonicDataResponseTests
{
    [Theory, RandomData]
    internal void RoundTripsViaJson(SubsonicDataResponse<LicenseDto> original)
    {
        ConvertTester.JsonTrip(original);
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
        ConvertTester.JsonTrip(original);
    }

    [Theory, RandomData]
    internal void RoundTripsViaXml(SubsonicDataResponse<LicenseDto> original)
    {
        ConvertTester.XmlTrip(original);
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
        ConvertTester.XmlTrip(original);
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
