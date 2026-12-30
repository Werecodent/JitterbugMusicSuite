using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests;

public class ProgramTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    internal async Task Program_SwaggerEndpointWorks()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync(new Uri("/swagger"), TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response.Content.Headers.ContentType!.ToString().Assert().Is("text/html; charset=utf-8");
    }

    [Fact]
    internal async Task Program_PingWorksWithXmlResult()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync("/rest/ping?f=xml", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response
            .Content.Headers.ContentType!.ToString()
            .Assert()
            .Is("application/xml; charset=utf-8");

        using XmlReader reader = XmlReader.Create(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken)
        );

        object? result = new XmlSerializer(typeof(SubsonicDataResponse<NoContentDto>)).Deserialize(
            reader
        );
        (result as SubsonicDataResponse<NoContentDto>).Assert().IsNot(null);
    }

    [Fact]
    internal async Task Program_PingWorksWithJsonResult()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync("/rest/ping?f=json", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response
            .Content.Headers.ContentType!.ToString()
            .Assert()
            .Is("application/json; charset=utf-8");

        object? result = JsonSerializer.Deserialize(
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken),
            typeof(SubsonicDataResponse<NoContentDto>)
        );

        (result as SubsonicDataResponse<NoContentDto>).Assert().IsNot(null);
    }

    [Fact]
    internal async Task Program_PingWorksWithJsonpResult()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync("/rest/ping?f=jsonp&callback=myFunc", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response
            .Content.Headers.ContentType!.ToString()
            .Assert()
            .Is("text/javascript; charset=utf-8");

        string result = await response.Content.ReadAsStringAsync(
            TestContext.Current.CancellationToken
        );
        result.Assert().Contains("myFunc");
    }

    [Fact]
    internal async Task Program_PingDefaultIsXmlResult()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync(new Uri("/rest/ping"), TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response
            .Content.Headers.ContentType!.ToString()
            .Assert()
            .Is("application/xml; charset=utf-8");

        using XmlReader reader = XmlReader.Create(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken)
        );

        object? result = new XmlSerializer(typeof(SubsonicDataResponse<NoContentDto>)).Deserialize(
            reader
        );
        (result as SubsonicDataResponse<NoContentDto>).Assert().IsNot(null);
    }

    [Fact]
    internal async Task Program_PingMissingCallbackWithJsonpEmpty()
    {
        HttpResponseMessage response = await factory
            .CreateClient()
            .GetAsync("/rest/ping?f=jsonp", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        response
            .Content.Headers.ContentType!.ToString()
            .Assert()
            .Is("text/javascript; charset=utf-8");

        string result = await response.Content.ReadAsStringAsync(
            TestContext.Current.CancellationToken
        );
        result.Assert().Contains(";");
    }
}
