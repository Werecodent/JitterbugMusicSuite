using System.Text.Json;
using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Tests.Conversion;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.OpenSubsonic;

public abstract class BaseSubsonicDtoTests<T>
    where T : XmlHintSerializable<T>, new()
{
    [Theory, RandomData]
    internal void SerializesToJson(T original)
    {
        JsonSerializer.Serialize(original).Assert().IsNot(null);
    }

    [Theory, RandomData]
    internal void RoundTripsViaJson(T original)
    {
        ConvertTester.JsonTrip(original);
    }

    [Theory, RandomData]
    internal void RoundTripsViaXml(T original)
    {
        ConvertTester.XmlTrip(original);
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaXml()
    {
        ConvertTester.XmlTrip(new T());
    }

    [Theory, RandomData]
    internal void GetSchema_IsNull(T model)
    {
        model.GetSchema().Assert().Is(null);
    }
}
