using System.Text.Json;
using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class SampleDataTests
{
    [Fact]
    public void Every_listed_move_exists_and_every_creature_can_battle()
    {
        var data = BattleData.Load(Path.Combine(AppContext.BaseDirectory, "sample-data.json"));

        Assert.Equal(8, data.Creatures.Count);
        Assert.Equal(28, data.Moves.Count);
        Assert.All(data.Creatures, entry =>
            Assert.NotEmpty(data.CreateAlly(entry.Species.Name, 20, hidden: 25, training: 100).GetUsableAttacks()));
    }

    [Fact]
    public void Misspelled_properties_are_rejected()
    {
        Assert.Throws<JsonException>(() => BattleData.Parse("""{ "moves": [], "creatures": [], "creaturs": [] }"""));
    }
}
