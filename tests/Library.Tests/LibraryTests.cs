using System.Reflection;

namespace Werecodent.JitterbugMusicSuite.Library.Tests;

public sealed class LibraryTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(TextChecker).Assembly;
}
