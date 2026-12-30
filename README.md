# <img src="docs/images/JitterbugMusicLogo.svg" height=24px title="Logo" alt="" /> Jitterbug Music Suite

[![[Documentation]](https://img.shields.io/website?url=https%3A%2F%2Fwerecodent.github.io%2FJitterbugMusicSuite&logo=githubactions&label=documentation)](https://werecodent.github.io/JitterbugMusicSuite)
[![[Build]](https://github.com/Werecodent/JitterbugMusicSuite/actions/workflows/integration.yml/badge.svg?branch=main)](https://github.com/Werecodent/JitterbugMusicSuite/actions/workflows/integration.yml)
[![[Coverage]](https://codecov.io/gh/Werecodent/JitterbugMusicSuite/branch/main/graph/badge.svg)](https://codecov.io/gh/Werecodent/JitterbugMusicSuite/branch/main)
[![[Sponsors]](https://img.shields.io/github/sponsors/Werecodent?logo=githubsponsors)](https://github.com/sponsors/Werecodent)

(This project is under active construction at the moment.)

Self-hosted server to host personally owned music libraries and players to play that music.

dotnet run --project src/Server --launch-profile https
/swagger

## Documentation

Visit the [documentation site](https://werecodent.github.io/JitterbugMusicSuite/) for more information and how to get started.

A local site can be built from the source code using the terminal command "./build/run.sh serveDocs".

## Sponsors

<a href="https://github.com/Werecodent"><img src="https://github.com/Werecodent.png" width="40px" title="Werecodent" alt="Werecodent" /></a>
<a href="https://github.com/Werebunny"><img src="https://github.com/Werebunny.png" width="40px" title="Werebunny" alt="Werebunny" /></a>

## Contributing

If you're looking to contribute, thanks for your interest. Feel free to submit reports for any issues you can find, or request potential features you'd like to see [here](../../issues). If you wish to contribute code to the project, refer to the contributing guidelines [here](.github/CONTRIBUTING.md) which also include instructions for environment setup. Please follow the [code of conduct](.github/CODE_OF_CONDUCT.md) when contributing.

## License

Copyright (C) 2027 Werecodent LLC

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published
by the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program. If not, see <https://www.gnu.org/licenses/>.

View the [license](LICENSE.txt) file for more details.

## Acknowledgments

- [CreateAndFake](https://github.com/Werecodent/CreateAndFake): For testing behavior.
- [xUnit](https://github.com/xunit/xunit) + [bUnit](https://bunit.dev): For running tests.
- [Coverlet](https://github.com/tonerdo/coverlet) + [ReportGenerator](https://danielpalme.github.io/ReportGenerator) + [CodeCov](https://codecov.io): For test coverage.
- [Bullseye](https://github.com/adamralph/bullseye) + [SimpleExec](https://github.com/adamralph/simple-exec) + [MinVer](https://github.com/adamralph/minver): For project building.
- [AsyncFixer](https://github.com/semihokur/AsyncFixer) + [MissingAwaitWarning](https://github.com/ykoksen/unused-task-warning) + [Meziantou.Analyzer](https://github.com/meziantou/Meziantou.Analyzer) + [Sonar](https://github.com/SonarSource/sonar-dotnet): For code analyzers.
- [DocFX](https://github.com/dotnet/docfx): For building the documentation site.
- [CSharpier](https://github.com/belav/csharpier): For formatting code.
- [GitHub](https://github.com): For hosting code.
- [Microsoft](https://visualstudio.microsoft.com/vs/features/net-development): For C# and editors.
