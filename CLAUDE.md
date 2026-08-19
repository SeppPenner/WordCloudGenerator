# Project rules for Claude

## What this is

WordCloudGenerator is a Windows Forms application that reads text files, counts the words in them
and draws them into a word cloud image. The generator classes and the user interface live in the
same project, there is no separate library and the repository is **not** published as a NuGet
package: no `GeneratePackageOnBuild`, no push script. What ships is an Inno Setup installer,
`Setup/WordCloudGenerator-Setup.exe`, and that file is **not** tracked in git. `.gitignore` excludes
`*.exe`, the compiled installer is uploaded as an asset of the GitHub release of its tag. Up to
version 1.0.8 it was committed with `git add -f`, so the history keeps those blobs, the self
contained one of 1.0.8 alone weighs 35 MB.

One solution `src/WordCloudGenerator.sln` with two projects:

- `src/WordCloudGenerator/WordCloudGenerator.csproj`, `OutputType` `WinExe`, the application.
  `StartupObject` is not set, the entry point is `Program.Main`.
- `src/WordCloudGenerator.Tests/WordCloudGenerator.Tests.csproj`, MSTest, added in version
  1.0.8.0.

Layout inside `src/WordCloudGenerator`:

- `Program.cs`: the entry point, `Main.cs` plus `Main.Designer.cs` and `Main.resx`: the main form
  (choose files, choose the target image, pick a blacklist, pick a language, generate).
  `BlacklistDialog.cs` plus its designer and resx: the grid to edit the blacklists.
- `Models/WordCloud/WordCloudGenerator.cs`: the generator. `Generate` starts a `BackgroundWorker`
  which reads the files, filters, orders, arranges and saves the image. Keep new logic in the shape
  of the existing private helpers, each of them does one thing.
- `Models/FileOperations`: `FileReader` (text file to words with occurrence counts),
  `FileListFactory`. `Models/TextOperations`: `TextFilter` (blacklist), `Orderer` (by occurrences
  descending), `UpperFirst`. `Models/Layout`: `BaseLayout` with `SpiralLayout` and
  `TypewriterLayout`, `LayoutFactory`, `LayoutItem`. `Models/Graphical`: `GdiGraphicEngine` (font
  size from the word weight, color from the palette) and `QuadTree` plus `QuadTreeNode` for the
  overlap check. `Models/ImportExport`: the `Blacklist.xml` handling. `Models/TransferObjects`,
  `Models/Enumerations`, `Models/UIThreadInvoke`, `Models/WordCloud/Word.cs`.
- `Interfaces/...`: one interface per model folder, same names with an `I` prefix.
- `GlobalUsings.cs`: all usings of the project, including the aliases `ILanguageManager`,
  `LanguageManager` and `TheWordCloudGenerator`.
- `languages/de-DE.xml` and `languages/en-US.xml`: the UI texts, copied to the output directory with
  `CopyToOutputDirectory=Always`, same for `License.txt`.
- `ExampleUsage.cs`: dead code that mirrors the usage sample of the `README.md`.

Layout inside `src/WordCloudGenerator.Tests`:

- `FileReaderTests.cs`: the word counting of one and of several files, case sensitive and with case
  ignore, and a file whose lines end with a single line feed.
- `TextFilterTests.cs`: the blacklist, including two blacklisted words that follow each other and a
  fully blacklisted list, both of which the old filter got wrong.
- `TextOperationsTests.cs`: the orderer, the upper first converter and the file list factory.
- `ImportExportTests.cs`: the roundtrip of `Blacklist.xml`, its format and a missing file.
- `LayoutTests.cs`: both layouts, an empty word list, a word larger than the surface, the overlap
  check and the quad tree. It uses `FakeGraphicEngine.cs`, which measures every word with the same
  size and records what it was asked to draw.
- `WordCloudImageTests.cs`: the way from a text file to the written PNG file with the real
  `GdiGraphicEngine`. The generator itself cannot be tested, it reports its result in a message box.
- `LanguageFileTests.cs`: both language files hold the same keys and every key the forms ask for.
- `TestDataProvider.cs`: the sample texts and the words both of the text tests use.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation, with the usage sample and the three
screenshots `ExampleImage.png`, `ExampleImageBlacklist.png`, `ExampleImageSoftware.png`),
`Changelog.md`, `License.txt` (MIT), `.gitattributes`, `.gitignore` and the `Setup` folder with the
Inno Setup script and the build batch. The installer that `ISCC.exe` writes next to them stays out
of git. There is no `Updating.md` and no `HowToUse.md`.

## Build

```powershell
dotnet build src/WordCloudGenerator.sln -c Release
```

```powershell
dotnet test src/WordCloudGenerator.sln
```

- Single target framework `net10.0-windows`, `UseWindowsForms`, `RuntimeIdentifiers win-x64`, no
  multi-targeting.
- All build properties live directly in `WordCloudGenerator.csproj`. There is **no**
  `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand. The
  window title shows that version, it is `Application.ProductName` plus
  `Application.ProductVersion`.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/WordCloudGenerator.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/WordCloudGenerator.Tests`, which follows the
  same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 31
  tests, they need no network and no fixture outside the repository. Every test that writes a file
  writes it into its own directory below `Path.GetTempPath()` and deletes it afterwards, so a test
  run leaves the working tree untouched. Never claim a test run happened without running it.
- The test project targets `net10.0-windows` with `UseWindowsForms` as well, because it draws with
  `System.Drawing` and references the application project.
- Beyond the tests, a behaviour change of the user interface is verified by running the application:
  start it, generate a cloud from a text file and look at the written image.

## Code conventions

Follow the surrounding code, it is consistent throughout every file except `ExampleUsage.cs`:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is
  German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- The designer files and the resx files are generated by Visual Studio, they do not follow the
  conventions above and are not reformatted by hand.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The `TheWordCloudGenerator` alias.** The class `WordCloudGenerator.Models.WordCloud
  .WordCloudGenerator` has the same name as the root namespace, so `new WordCloudGenerator()` does
  not resolve inside the project. `GlobalUsings.cs` therefore aliases it, and `Main.cs` uses
  `new TheWordCloudGenerator(...)`. The same collision is the reason why the generator itself spells
  out `global::WordCloudGenerator.Interfaces.WordCloud.IWord` in its signatures.
- **`Blacklist.xml` sits next to the executable.** Both forms build the path with
  `AppDomain.CurrentDomain.BaseDirectory`. The installer puts the application into `{commonpf}`, so
  saving a blacklist from an installed copy needs write access to Program Files. A copy started from
  the publish folder writes without a problem.
- **The language key `BlacklistSavedTest`.** A typo for `Text`, present in both language files and
  read by `BlacklistDialog.ExportBlacklists`. Renaming one side alone gives an empty message box,
  because a missing key returns `null` and there is no fallback to another language.
- **Two language managers.** `Main` and `BlacklistDialog` each create their own `LanguageManager`,
  so the language chosen in the dialog does not follow into the main form. Both start at `de-DE`
  and both then set `SelectedIndex = 0` on their combo box, which fires the change event, so the
  order of the calls in `Main.Initialize` matters.
- **`Main` always generates case sensitive.** `ButtonGenerateClick` sets
  `CompareType = StringCompareType.CaseSensitive` and the user interface has no switch for it. The
  `IgnoreCase` path exists, is reachable through the classes and puts every word into upper case,
  because `FileReader` and `TextFilter` compare with `ToUpper`.
- **`IsEmptyEnumerable` returns `true` when the enumerable is not empty.** The name of the private
  helper in `QuadTreeNode` says the opposite of what it does. Its only caller `HasContent` passes
  the result straight through and is therefore correct. Flipping the name means flipping the caller
  in the same commit.
- **`QuadTreeNode.IsEmpty` means "has no sub nodes".** `CreateSubNodes` bails out for an area of 10
  or less, so such a leaf keeps its items in `Contents` while `IsEmpty` is `true`, and `Query` skips
  it. Words that small overlap without being noticed.
- **`SpiralLayout.GetPseudoRandomStartAngle`** returns `width * height` of the word, there is no
  random number involved. The name is aspirational.
- **The resolution of the image.** `SetResolution(Size.Width / 6, Size.Height / 6)` gives 283 dpi
  for the default size of 1700 by 1700, which is what makes the exported image look sharp when it is
  printed.
- **`MinimumFontSize` and `MaxFontSize`.** The two properties of the generator are named
  asymmetrically. The `Readme.md` documents them as `MinFontSize` and `MaxFontSize`, so both names
  in the sample are wrong. Renaming a property is a breaking change for anyone who copied the class.
- **`ExampleUsage.cs` is dead code on purpose.** Nothing calls it, it exists so that the sample of
  the `README.md` is compiled by the build. If the sample changes, change both.
- **Words that all occur equally often are drawn at the maximum font size.** `GdiGraphicEngine`
  divides by the difference of the highest and the lowest weight, which is zero for such a list, so
  the computed size is `NaN`. The comparison against the last used size is false for `NaN`, which
  means the font of the constructor survives, and that one is the maximum size. It looks
  intentional, it is not, but it does not throw either.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/Words.ico` and `src/WordCloudGenerator/Words.ico`** are the same 177 KB file, and
  `src/WordCloudGenerator/License.txt` is a copy of the root `License.txt`. Only the copies inside
  the project folder are used, by `ApplicationIcon` and by the installer.
- **`src/WordCloudGenerator.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`Deutsch`, `H_00E4mmer`, `Spital`). Leave it alone.
- **`.gitattributes` sets `* text=auto`**, every other rule of the Visual Studio template below it
  is commented out.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-18)** : Short description.`
3. Set `MyAppVersion` in `Setup/WordCloudGenerator-Setup.iss` to the same four part version. The
   file is UTF-8 **with** BOM and CRLF, keep both.
4. Commit that.
5. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way. The tag has to exist **before** the
   installer is built, otherwise GitVersion burns a prerelease version into the shipped
   executable.
6. Run `Setup/build-setup-files.bat`, which cleans `bin` and `obj`, publishes self contained for
   `win-x64` into `src/WordCloudGenerator/bin/publish` and deletes the `*.pdb` files. The published
   folder is about 118 MB and the installer around 35 MB, because the runtime is part of it.
7. Compile the installer with `ISCC.exe` on `Setup/WordCloudGenerator-Setup.iss`, which writes
   `Setup/WordCloudGenerator-Setup.exe`. The compile is warning free, keep it that way.
8. Push the commits and the tag.
9. Attach the installer to the GitHub release of that tag, it does not belong into a commit:
   `gh release create 1.0.9 Setup/WordCloudGenerator-Setup.exe --title 1.0.9 --notes "..."`. If the
   GitHub CLI is not installed on the machine, the REST API endpoints `releases` and
   `releases/{id}/assets` do the same with a token from the Windows Credential Manager, and the
   release page in the browser does it by hand.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
