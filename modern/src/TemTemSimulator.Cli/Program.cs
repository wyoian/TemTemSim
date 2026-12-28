using TemTemSimulator.Cli;
using TemTemSimulator.Core;

const int AllyHidden = 25;
const int AllyTraining = 100;
const int EnemyHidden = 20;

var data = BattleData.Load(Path.Combine(AppContext.BaseDirectory, "sample-data.json"));

Console.WriteLine("Enemies do not act in these examples; the point is how each turn is chosen.");

RunBattle(
    "1. Knock out two enemies",
    [Ally("Scaravolt", 52), Ally("Rhoulder", 52)],
    [new Enemy(data.CreateWild("Saku", 34), Goal.Knockout), new Enemy(data.CreateWild("Volarend", 34), Goal.Knockout)]);

RunBattle(
    "2. Capture one enemy",
    [Ally("Momo", 30), Ally("Yowlar", 30)],
    [new Enemy(data.CreateWild("Saku", 30), Goal.Capture)]);

RunBattle(
    "3. Capture two enemies",
    [Ally("Kinu", 28), Ally("Arachnyte", 28)],
    [new Enemy(data.CreateWild("Rhoulder", 30), Goal.Capture), new Enemy(data.CreateWild("Momo", 30), Goal.Capture)]);

PrintAnalysis(Ally("Scaravolt", 40), data.FindMove("Thunder Strike"), data.FindSpecies("Volarend"), level: 32);

Creature Ally(string name, int level) => data.CreateAlly(name, level, AllyHidden, AllyTraining);

static void RunBattle(string title, IReadOnlyList<Creature> allies, IReadOnlyList<Enemy> enemies)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    new DemoBattle(allies, enemies, EnemyHidden).Run();
}

static void PrintAnalysis(Creature attacker, Move move, Species defender, int level)
{
    var report = HiddenStatAnalysis.Run(attacker, move, defender, level, level);
    Console.WriteLine();
    Console.WriteLine("=== Hidden stat analysis ===");
    Console.WriteLine($"{attacker.Name} L{attacker.Level} uses {move.Name} on {defender.Name} L{level}");
    Console.WriteLine($"  Combinations tried: {report.Combinations}");
    Console.WriteLine($"  Knockouts:          {report.Knockouts} ({report.KnockoutShare:P1})");
    Console.WriteLine($"  Average damage:     {report.AverageDamage:F1}");
    Console.WriteLine(report.AverageHealthLeft is { } healthLeft
        ? $"  Survivors keep:     {healthLeft:P1} health on average"
        : "  Survivors keep:     nothing, every combination is a knockout");
}
