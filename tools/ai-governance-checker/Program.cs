using System.Text.Json;
using System.Text.Json.Serialization;

var workspaceRoot = FindWorkspaceRoot(Directory.GetCurrentDirectory());
var isDefaultRun = args.Length == 0;
var snapshotArg = isDefaultRun
    ? "snapshots/ai_generated_change"
    : args[0];
var snapshotPath = ResolvePath(snapshotArg, workspaceRoot);
var rulesPath = Path.Combine(workspaceRoot, "rules.json");

if (isDefaultRun)
{
    Console.WriteLine("No snapshot argument provided. Using snapshots/ai_generated_change.");
}

if (!Directory.Exists(snapshotPath))
{
    Console.WriteLine($"Snapshot folder not found: {snapshotArg}");
    return 1;
}

if (!File.Exists(rulesPath))
{
    Console.WriteLine("rules.json not found in the current workspace.");
    return 1;
}

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true
};

var configText = File.ReadAllText(rulesPath);
var config = JsonSerializer.Deserialize<RulesConfig>(configText, options) ?? new RulesConfig([]);
var findings = new List<Finding>();

var files = Directory
    .GetFiles(snapshotPath, "*.*", SearchOption.AllDirectories)
    .Where(x =>
        x.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
        x.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) ||
        x.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase))
    .ToList();

foreach (var file in files)
{
    var relative = Path.GetRelativePath(snapshotPath, file).Replace('\\', '/');
    var content = File.ReadAllText(file);

    foreach (var rule in config.Rules)
    {
        if (!relative.Contains(rule.TargetContains, StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        if (!relative.Contains(rule.FileNameContains, StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        if (!content.Contains(rule.ContainsText, StringComparison.Ordinal))
        {
            continue;
        }

        findings.Add(new Finding(
            rule.RuleId,
            rule.Severity,
            relative,
            rule.Message,
            rule.Recommendation));
    }
}

var errors = findings.Count(x =>
    x.Severity.Equals("ERROR", StringComparison.OrdinalIgnoreCase));
var warnings = findings.Count(x =>
    x.Severity.Equals("WARNING", StringComparison.OrdinalIgnoreCase));
var decision = errors > 0
    ? "FAIL"
    : warnings > 0
        ? "WARN"
        : "PASS";

Console.WriteLine($"Snapshot: {snapshotArg}");
Console.WriteLine($"Files scanned: {files.Count}");
Console.WriteLine(new string('-', 80));

if (findings.Count == 0)
{
    Console.WriteLine("No findings.");
}
else
{
    foreach (var finding in findings)
    {
        Console.WriteLine($"[{finding.Severity}] {finding.RuleId} :: {finding.File}");
        Console.WriteLine($"Message: {finding.Message}");
        Console.WriteLine($"Recommendation: {finding.Recommendation}");
    }
}

Console.WriteLine(new string('-', 80));
Console.WriteLine($"Totals -> ERROR: {errors}, WARNING: {warnings}");
Console.WriteLine($"Gate decision: {decision}");

return decision == "FAIL" && !isDefaultRun ? 2 : 0;

static string FindWorkspaceRoot(string start)
{
    var directory = new DirectoryInfo(start);

    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "rules.json")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return start;
}

static string ResolvePath(string path, string workspaceRoot)
{
    if (Path.IsPathRooted(path))
    {
        return path;
    }

    var currentDirectoryPath = Path.GetFullPath(path);
    if (Directory.Exists(currentDirectoryPath))
    {
        return currentDirectoryPath;
    }

    return Path.GetFullPath(Path.Combine(workspaceRoot, path));
}

public sealed record RulesConfig(List<Rule> Rules);

public sealed record Rule(
    [property: JsonPropertyName("ruleId")] string RuleId,
    [property: JsonPropertyName("severity")] string Severity,
    [property: JsonPropertyName("targetContains")] string TargetContains,
    [property: JsonPropertyName("fileNameContains")] string FileNameContains,
    [property: JsonPropertyName("containsText")] string ContainsText,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("recommendation")] string Recommendation);

public sealed record Finding(
    string RuleId,
    string Severity,
    string File,
    string Message,
    string Recommendation);
