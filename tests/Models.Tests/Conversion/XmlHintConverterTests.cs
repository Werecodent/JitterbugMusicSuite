using System.Xml;
using System.Xml.Serialization;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Models.Tests.Conversion;

public class XmlHintConverterTests
{
    [Fact]
    internal void FromXml_IgnoresRandomNodes()
    {
        XmlSerializer serializer = new(typeof(LicenseDto));

        const string xml = "<LicenseDto><a><b/></a><![CDATA[stuff]]><c/></LicenseDto>";

        using StringReader text = new(xml);
        using XmlReader reader = XmlReader.Create(text);

        serializer.Deserialize(reader).Assert().IsNot(null);
    }
}
