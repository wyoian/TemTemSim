using System.Text.Json;
using System.Text.Json.Serialization;

namespace TemTemSimulator.Core;

public sealed record CreatureEntry(Species Species, IReadOnlyList<string> Moves);

public sealed record BattleData(IReadOnlyList<Move> Moves, IReadOnlyList<CreatureEntry> Creatures)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static BattleData Parse(string json) =>
        JsonSerializer.Deserialize<BattleData>(json, Options)
        ?? throw new JsonException("The battle data is empty.");

    public static BattleData Load(string path) => Parse(File.ReadAllText(path));

    public Species FindSpecies(string name) => FindEntry(name).Species;

    public Creature CreateWild(string name, int level) => new(FindSpecies(name), level);

    public Creature CreateAlly(string name, int level, int hidden, int training)
    {
        var entry = FindEntry(name);
        var stats = StatFormulas.All(entry.Species, level, hidden, training);
        var ally = new Creature(entry.Species, level, entry.Moves.Select(FindMove), stats);
        ally.ResetForBattle();
        return ally;
    }

    public Move FindMove(string name) =>
        Moves.FirstOrDefault(move => move.Name == name)
        ?? throw new KeyNotFoundException($"Unknown move: {name}");

    private CreatureEntry FindEntry(string name) =>
        Creatures.FirstOrDefault(entry => entry.Species.Name == name)
        ?? throw new KeyNotFoundException($"Unknown creature: {name}");
}
