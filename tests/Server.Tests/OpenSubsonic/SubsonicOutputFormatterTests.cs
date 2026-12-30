using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;
using Werecodent.JitterbugMusicSuite.Server.OpenSubsonic;
using Xunit;

namespace Werecodent.JitterbugMusicSuite.Server.Tests.OpenSubsonic;

public class SubsonicOutputFormatterTests
{
    [Theory, RandomData]
    internal void WriteResponseBodyAsync_NullObjectJustCompletes(
        [Stub] OutputFormatterWriteContext context
    )
    {
        new SubsonicOutputFormatter()
            .WriteResponseBodyAsync(context, Encoding.UTF8)
            .Assert()
            .Is(Task.CompletedTask);
    }
}
