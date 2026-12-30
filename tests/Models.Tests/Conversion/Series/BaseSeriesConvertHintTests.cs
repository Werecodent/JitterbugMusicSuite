using System.Xml;
using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Series;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion.Series;

public abstract class BaseSeriesConvertHint<T, TData> : BaseConvertHintTests<T, TData>
    where T : BaseSeriesConvertHint<T, TData>, new()
{
    public TData? SeriesAttribute { get; set; }

    public TData? SeriesElement { get; set; }

    protected IConvertHint<T> SeriesAttributeHint =>
        CreateSeriesHint(
            "attributeSeries",
            "attributeItem",
            m => m.SeriesAttribute,
            (m, v) => m.SeriesAttribute = v
        );

    protected IConvertHint<T> SeriesElementHint =>
        CreateSeriesHint(
            "elementSeries",
            "elementItem",
            m => m.SeriesElement,
            (m, v) => m.SeriesElement = v
        );

    protected BaseSeriesConvertHint()
    {
        SeriesAttribute = Tools.Randomizer.Create<TData>();
        SeriesElement = Tools.Randomizer.Create<TData>();
    }

    protected abstract ISeriesConvertHint<T> CreateSeriesHint(
        string? seriesName,
        string itemName,
        Func<T, TData?> getter,
        Action<T, TData?> setter
    );

    protected override IConvertHint<T> CreateHint(
        string name,
        Func<T, TData?> getter,
        Action<T, TData?> setter
    )
    {
        return CreateSeriesHint(null, name, getter, setter);
    }

    [Fact]
    internal override void RoundTripsDefaultsViaXml()
    {
        T original = new() { SeriesAttribute = default, SeriesElement = default };
        Tools.Tester.VerifyXmlSerialization(original);
    }

    [Fact]
    internal void ReadElement_IgnoresRandomNodes()
    {
        const string xml = "<elementSeries><a><b/></a><![CDATA[stuff]]><c/></elementSeries>";

        using StringReader text = new(xml);
        using XmlReader reader = XmlReader.Create(text);

        SeriesElementHint.ReadElement(reader, new T());
    }

    public override void ReadXml(XmlReader reader)
    {
        XmlHintConverter.FromXml(
            reader,
            (T)this,
            [AttributeHint, SeriesAttributeHint],
            [ElementHint, SeriesElementHint]
        );
    }

    public override void WriteXml(XmlWriter writer)
    {
        XmlHintConverter.ToXml(
            writer,
            (T)this,
            [AttributeHint, SeriesAttributeHint],
            [ElementHint, SeriesElementHint]
        );
    }
}
