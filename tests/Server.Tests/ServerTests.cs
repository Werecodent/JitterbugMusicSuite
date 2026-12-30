using System.Reflection;

namespace Werecodent.JitterbugMusicSuite.Server.Tests;

public sealed class ServerTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(Program).Assembly;
}
