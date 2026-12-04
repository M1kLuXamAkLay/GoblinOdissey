# GoblinOdissey

A garden tower-defense prototype where you place defenders and villagers to stop waves of goblins. Everything happens in a single `Garden` level.

## What's inside

- `Assets/Scenes/Garden.unity` — the only playable level.
- `Assets/Scripts` — 21 gameplay scripts: `Level` and `LevelManager` for wave flow, `Entity` and `Bullet` for combat, `Defender` / `RangeDefender` for placed units, `Villager`, `Bomb`, and the `LawnMower` / `LawnMowerCreator` last-resort defense.
- `Assets/Animations`, `Models`, `Prefabs`, `Resourses` — goblin and garden content.

## Tech

- Unity **2023.2.20f1**
- C#
- 1920x1080 reference resolution

## Running

1. Open the project in **Unity Hub** with Unity 2023.2.20f1.
2. Open `Assets/Scenes/Garden.unity`.
3. Press **Play**.

## Status

Prototype. The script set is deliberately flat: wave logic, unit behavior and combat live in small MonoBehaviours rather than a framework.
