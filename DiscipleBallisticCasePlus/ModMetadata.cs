using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace DiscipleBallisticCasePlus;

public record ModMetadata : IModMetadata

{
    public string ModGuid { get; init; } = "com.disciples.ballisticcaseplus";
    public string Name { get; init; }  = "DiscipleBallisticCasePlus";
    public string Author { get; init; }  = "RepublicanJesus";
    public List<string>? Contributors { get; init; } = ["Avehulian"];
    public Version Version { get; init; } = new("1.5.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/Avehulian/DiscipleBallisticCasePlus";
    public string License { get; init; } = "MIT";
}