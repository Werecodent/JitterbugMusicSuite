using System.Text.Json;
using Werecodent.JitterbugMusicSuite.Models.Conversion;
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

    [Fact]
    internal void RoundTripsViaJson()
    {
        Tools.Tester.VerifyJsonSerialization<T>();
    }

    [Fact]
    internal void RoundTripsViaXml()
    {
        Tools.Tester.VerifyXmlSerialization<T>();
    }

    [Fact]
    internal virtual void RoundTripsDefaultsViaXml()
    {
        Tools.Tester.VerifyXmlSerialization(new T());
    }

    [Theory, RandomData]
    internal void GetSchema_IsNull(T model)
    {
        model.GetSchema().Assert().Is(null);
    }
}
