# TemTemSimulator

My old Temtem helper project, plus a modern version of the battle sim that you can run by itself.

## If you just want to run something

Go to [`modern`](modern). It's a working proof of concept of the battle logic, rewritten in .NET 10
with tests and a console demo. Doesn't need the game, a UI or any setup.

```
cd modern
dotnet run --project src/TemTemSimulator.Cli
```

It plays out a few example fights and tells you why it picked each move. More about how it works in the
[readme there](modern/README.md).

## The original

This is the WinForms app I worked on from 2020 to 2023. The core of it is simulating the moves you have
against what you're fighting and picking the best turn.

- `TTHelper` is the main app. The battle logic is in `TemTem.cs`, `FightSimulationResult.cs` and
  `HandleCurrentBattle` in `Form1.cs`. It also has the team editor and `DamageSim`, which charts dmg
  against every hidden stat combo
- `BreedingSim` is a small console app for working out breeding

It's here to read more than to run. The code is how I left it, except `DiscordBot.cs` is a stand-in
since the real one had private info in it. The game data, images and saved teams aren't included
either, and it won't work without them.

It does still build. Open `TTHelper.sln` in Visual Studio and restore the NuGet packages. It targets
.NET Framework 4.6 and 4.5.2, so you might need to retarget it to something newer like 4.7.2.

## What changed in the modern version

- Just the battle sim and turn planning, no UI
- The decision rules came out of one huge method in `Form1.cs` into something you can test
- Fixed some bugs that are still in the original, like cooldowns leaking between copies of a tem and
  turns getting skipped when it picked a status move
- Teams aren't saved, the demo just makes the ones it needs

Not affiliated with Temtem or its devs.
