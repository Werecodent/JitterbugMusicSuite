using System.Reflection;
using Werecodent.JitterbugMusicSuite.Models.OpenSubsonic;

namespace Werecodent.JitterbugMusicSuite.Models.Tests;

public sealed class ModelsTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(SubsonicError).Assembly;
}
