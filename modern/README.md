# TemTemSimulator, modern version

Battle sim for 2v2 Temtem fights. You give it your team and the enemies, it figures out what each of
your tems should do this turn and tells you why.

You can't see an enemy's real stats in game, just the species, level and health %. So it tries the
stats the enemy could have and counts how often it lives. If a move 1 shots it every time, great, use
that.

This is the battle logic from the [original project](../README.md), rewritten so it runs by itself.

## Running it

Needs the .NET 10 SDK. Run these from this folder.

```
dotnet run --project src/TemTemSimulator.Cli
dotnet test
```

You get something like this:

```
Turn 1: Saku L30 (Capture, 100 % health)
  Momo: Double Edge on Saku
    Why: Weakens Saku, which survives in 100 % of simulated cases.
    Result: 34 damage, Saku has 66 % health left.
  Yowlar: Clinch on Saku
    Why: Weakens Saku, which survives in 100 % of simulated cases.
    Result: 37 damage, Saku has 29 % health left.
```

Tems and moves are in `sample-data.json` in the Cli folder. I saved the numbers in 2022 and 2023, so
some are probably out of date.

## How it picks moves

Killing both enemies:
1. Can we always kill both? Do that.
2. Can one tem always 1 shot something? Do that, and the other tem is free to hit the other enemy.
3. Can we always kill one if we both hit it? Do that.
4. Otherwise just do the most dmg.

Capturing: get it under 40% health without killing it, then throw cards. It only uses moves the enemy
lives through more than 80% of the time. If you're catching two, it also checks the catch rate and
might try to sleep or trap one first.

Both of those numbers can be changed in `PlannerSettings`.

## The hidden stats part

Each stat has a hidden value (SV) from 0 to 50, and I assume they're all equally likely.

If two moves both hit DEF, or both hit SPDEF, it's the same SV for both, so the dmg gets added up one
SV at a time. If it's one of each, it has to check every combo.

There's also `HiddenStatAnalysis`, which runs all 50 x 50 health/defense combos for a single move.

## Stuff it doesn't do

- Only looks at the current turn
- No idea what the enemy will do to you. In the demo they just stand there
- Doesn't use the dmg you did to narrow down the enemy's stats
- No traits, gear, healing or self buffs
- Moves that also hit your own tem only count the enemy

Known bugs:
- Catch rate can go a little over 100%, and it uses different health SVs for current and max health
- Stamina can go over max
- Alerted never wears off after sleep
- When both tems attack, it can get the speed order wrong

Not affiliated with Temtem or its devs.
