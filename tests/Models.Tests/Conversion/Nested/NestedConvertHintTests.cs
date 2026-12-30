using System.Text.Json;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Nested;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Nested;

public sealed class NestedConvertHintTests : IXmlSerializable
{
    public LicenseDto? Element { get; set; }

    private static NestedConvertHint<NestedConvertHintTests, LicenseDto> ElementHint =>
        new("element", m => m.Element, (m, v) => m.Element = v);

    [Theory, RandomData]
    internal void RoundTripsViaXml(NestedConvertHintTests original)
    {
        ConvertTester.XmlTrip(original);
    }

    [Fact]
    internal void RoundTripsDefaultsViaXml()
    {
        ConvertTester.XmlTrip(new NestedConvertHintTests());
    }

    [Theory, RandomData]
    internal void RoundTripsViaJson(NestedConvertHintTests original)
    {
        NestedConvertHintTests dupe = new();

        dynamic? elementValue = ElementHint.GetValueForJson(original);
        ElementHint.SetValueForJson(dupe, JsonSerializer.SerializeToElement(elementValue));

        original.Element.Assert().Is(dupe.Element);
    }

    [Theory, RandomData]
    internal void RoundTripsUsingDefaultsViaJson(NestedConvertHintTests dupe)
    {
        NestedConvertHintTests original = new() { Element = default };

        dynamic? attributeValue = ElementHint.GetValueForJson(original);
        ElementHint.SetValueForJson(
            dupe,
            JsonSerializer.SerializeToElement(attributeValue, typeof(LicenseDto))
        );

        original.Element.Assert().Is(dupe.Element);
    }

    [Theory, RandomData]
    internal void ResetToDefault_Works(NestedConvertHintTests original)
    {
        ElementHint.ResetToDefault(original);

        original.Element.Assert().Is(default);
    }

    [Fact]
    internal void PreventsAttribute()
    {
        dynamic instance = new NestedConvertHint<NestedConvertHintTests, LicenseDto>(
            "child",
            _ => null,
            (_, __) => { }
        );
        Tools.Asserter.Throws<InvalidOperationException>(() => instance.WriteAttribute(null, null));
        Tools.Asserter.Throws<InvalidOperationException>(() => instance.ReadAttribute(null, null));
    }

    [Fact]
    internal void GuardsNulls()
    {
        dynamic instance = new NestedConvertHint<NestedConvertHintTests, LicenseDto>(
            "child",
            _ => null,
            (_, __) => { }
        );
        Tools.Asserter.Throws<ArgumentNullException>(() => instance.WriteElement(null, null));
        Tools.Asserter.Throws<ArgumentNullException>(() => instance.ReadElement(null, null));
    }

    public XmlSchema? GetSchema()
    {
        return null;
    }

    void IXmlSerializable.ReadXml(XmlReader reader)
    {
        XmlHintConverter.FromXml(reader, this, null, [ElementHint]);
    }

    void IXmlSerializable.WriteXml(XmlWriter writer)
    {
        XmlHintConverter.ToXml(writer, this, null, [ElementHint]);
    }
}
