using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PropertyManagerFL.Tests;

/// <summary>
/// Guards the localization conventions: all four UI resource files must stay in sync,
/// validators and UI code must reference existing resource keys (never hardcoded messages),
/// and translations must keep the same format placeholders.
/// </summary>
public class LocalizationConventionTests
{
    private static readonly string[] ResourceFiles =
    {
        "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx"
    };

    // Pre-existing UI color token intentionally empty in every culture.
    private static readonly HashSet<string> AllowedEmptyKeys = new(StringComparer.Ordinal) { "Color1" };

    [Fact]
    public void AllCultures_HaveSameKeys_WithoutDuplicatesOrEmptyValues()
    {
        var resources = ResourceFiles.ToDictionary(file => file, LoadEntries, StringComparer.Ordinal);

        var ptKeys = resources["App.resx"].Select(e => e.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var file in ResourceFiles)
        {
            var entries = resources[file];

            Assert.Empty(entries.GroupBy(e => e.Key, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key));

            var keys = entries.Select(e => e.Key).ToHashSet(StringComparer.Ordinal);
            var missing = ptKeys.Except(keys, StringComparer.Ordinal).ToList();
            var extra = keys.Except(ptKeys, StringComparer.Ordinal).ToList();
            Assert.True(missing.Count == 0, $"{file}: missing keys: {string.Join(", ", missing.Take(20))}");
            Assert.True(extra.Count == 0, $"{file}: extra keys not in App.resx: {string.Join(", ", extra.Take(20))}");

            var empty = entries
                .Where(e => string.IsNullOrWhiteSpace(e.Value) && !AllowedEmptyKeys.Contains(e.Key))
                .Select(e => e.Key)
                .ToList();
            Assert.True(empty.Count == 0, $"{file}: empty values: {string.Join(", ", empty.Take(20))}");
        }
    }

    [Fact]
    public void AllCultures_KeepSameFormatPlaceholders()
    {
        var resources = ResourceFiles.ToDictionary(file => file, LoadDictionary, StringComparer.Ordinal);
        var baseCulture = resources["App.resx"];

        foreach (var (key, ptValue) in baseCulture)
        {
            var expected = Placeholders(ptValue);
            foreach (var file in ResourceFiles.Skip(1))
            {
                var actual = Placeholders(resources[file][key]);
                Assert.True(expected.SetEquals(actual),
                    $"{file}: placeholders for '{key}' are {{{string.Join(",", actual.OrderBy(x => x))}}}; " +
                    $"App.resx expects {{{string.Join(",", expected.OrderBy(x => x))}}}");
            }
        }

        static HashSet<string> Placeholders(string value) =>
            Regex.Matches(value, @"\{(\d+)").Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
    }

    [Fact]
    public void ValidatorMessages_AreExistingResourceKeys()
    {
        var keys = Load("App.resx").Keys.ToHashSet(StringComparer.Ordinal);
        var validatorDirectory = Path.Combine(FindRepoRoot(), "PropertyManagerFL.Application", "Validator");
        Assert.True(Directory.Exists(validatorDirectory), $"Validator directory not found: {validatorDirectory}");

        var failures = new List<string>();
        foreach (var file in Directory.EnumerateFiles(validatorDirectory, "*.cs"))
        {
            var source = StripLineComments(File.ReadAllText(file));

            foreach (Match match in Regex.Matches(source, @"\.WithMessage\(\s*""([^""]+)""\s*\)"))
            {
                var key = match.Groups[1].Value;
                if (!keys.Contains(key))
                    failures.Add($"{Path.GetFileName(file)}: WithMessage key '{key}' not found in App.resx");
            }

            foreach (Match match in Regex.Matches(source, @"AddFailure\([^,]+,\s*""([^""]+)""\s*\)"))
            {
                var key = match.Groups[1].Value;
                if (!keys.Contains(key))
                    failures.Add($"{Path.GetFileName(file)}: AddFailure key '{key}' not found in App.resx");
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    [Fact]
    public void UiLiteralResourceKeys_ExistInResourceFiles()
    {
        var keys = Load("App.resx").Keys.ToHashSet(StringComparer.Ordinal);
        var uiRoot = Path.Combine(FindRepoRoot(), "PropertyManagerFL.UI");
        var keyPattern = new Regex(
            @"(?<![\w])(?:L|Loc|localizer|localizerApp|_localizer|Localizer)\s*\??\s*\[\s*""((?:[^""\\]|\\.)*)""\s*\]",
            RegexOptions.Compiled);

        var failures = new List<string>();
        foreach (var file in EnumerateSourceFiles(uiRoot))
        {
            var relative = Path.GetRelativePath(uiRoot, file).Replace('\\', '/');
            var lines = File.ReadAllLines(file);
            var inBlockComment = false;

            for (var index = 0; index < lines.Length; index++)
            {
                var line = lines[index];
                var trimmed = line.TrimStart();

                if (inBlockComment)
                {
                    if (trimmed.Contains("*/", StringComparison.Ordinal))
                        inBlockComment = false;
                    continue;
                }

                if (trimmed.StartsWith("/*", StringComparison.Ordinal))
                {
                    if (!trimmed.Contains("*/", StringComparison.Ordinal))
                        inBlockComment = true;
                    continue;
                }

                if (trimmed.StartsWith("//", StringComparison.Ordinal))
                    continue;

                foreach (Match match in keyPattern.Matches(line))
                {
                    string key;
                    try
                    {
                        key = Regex.Unescape(match.Groups[1].Value);
                    }
                    catch (ArgumentException)
                    {
                        key = match.Groups[1].Value;
                    }

                    if (!keys.Contains(key))
                        failures.Add($"{relative}:{index + 1}: key '{key}' not found in App.resx");
                }
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures.Take(50)));
    }

    [Fact]
    public void IdentityValidationResources_UseExistingKeys()
    {
        var keys = Load("App.resx").Keys.ToHashSet(StringComparer.Ordinal);
        var file = Path.Combine(FindRepoRoot(), "PropertyManagerFL.UI", "Services", "IdentityValidationResources.cs");
        Assert.True(File.Exists(file), $"File not found: {file}");

        var source = File.ReadAllText(file);
        var missing = Regex.Matches(source, @"Get\(""([^""]+)""\)")
            .Select(match => match.Groups[1].Value)
            .Where(key => !keys.Contains(key))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        Assert.True(missing.Count == 0, $"IdentityValidationResources.cs missing keys: {string.Join(", ", missing)}");
    }

    private static IEnumerable<string> EnumerateSourceFiles(string directory)
    {
        foreach (var entry in Directory.EnumerateFileSystemEntries(directory))
        {
            if (Directory.Exists(entry))
            {
                var name = Path.GetFileName(entry);
                if (name is "bin" or "obj" or "node_modules")
                    continue;

                foreach (var nested in EnumerateSourceFiles(entry))
                    yield return nested;
                continue;
            }

            var fileName = Path.GetFileName(entry);
            if (fileName.EndsWith("Designer.cs", StringComparison.OrdinalIgnoreCase))
                continue;

            if (fileName.EndsWith(".razor", StringComparison.OrdinalIgnoreCase) ||
                fileName.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase) ||
                fileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            {
                yield return entry;
            }
        }
    }

    private static string StripLineComments(string source) =>
        string.Join("\n", source
            .Split('\n')
            .Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal)));

    private static List<KeyValuePair<string, string>> LoadEntries(string fileName)
    {
        var path = FindResource(fileName);
        Assert.NotNull(path);

        var document = XDocument.Load(path!);
        return document.Descendants()
            .Where(element => element.Name.LocalName == "data")
            .Select(element => new KeyValuePair<string, string>(
                element.Attribute("name")?.Value ?? string.Empty,
                element.Elements().FirstOrDefault(child => child.Name.LocalName == "value")?.Value ?? string.Empty))
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Key))
            .ToList();
    }

    private static Dictionary<string, string> LoadDictionary(string fileName) =>
        LoadEntries(fileName).ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);

    private static Dictionary<string, string> Load(string fileName) => LoadDictionary(fileName);

    private static string FindResource(string fileName)
    {
        var roots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };

        foreach (var root in roots)
        {
            var directory = new DirectoryInfo(root);
            for (var depth = 0; directory is not null && depth < 8; depth++)
            {
                var candidate = Path.Combine(directory.FullName, "PropertyManagerFL.UI", "Resources", fileName);
                if (File.Exists(candidate))
                    return candidate;

                directory = directory.Parent;
            }
        }

        throw new FileNotFoundException($"Could not locate resource file '{fileName}'.");
    }

    private static string FindRepoRoot()
    {
        var roots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };

        foreach (var root in roots)
        {
            var directory = new DirectoryInfo(root);
            for (var depth = 0; directory is not null && depth < 8; depth++)
            {
                if (Directory.Exists(Path.Combine(directory.FullName, "PropertyManagerFL.UI")) &&
                    Directory.Exists(Path.Combine(directory.FullName, "PropertyManagerFL.Application")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not locate repository root.");
    }
}
