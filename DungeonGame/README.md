# C# CLI Dungeon Game

A console-based dungeon crawler written in C#, built as a hands-on software architecture exercise focusing on **SOLID principles** and clean, decoupled design.

---

## Features

* **Turn-Based Combat System:** The `BattleSystem` supports encounters against multiple enemies simultaneously (`List<ICombatant>`) with targeted enemy selection (`IEnemySelector`).
* **Tactical Attacks & Status Effects:** Both the player and enemies can execute different attack types (`LightAttack`, `HeavyAttack`) and apply status effects such as stun (`IsStunned`).
* **Procedural Rooms:** The `RoomFactory` generates sequentially numbered rooms (`CombatRoom`, `BossRoom`) with a randomized number of enemies, including empty rooms.
* **Enemy & Loot System:** Defeated enemies (`Orc`, `OrcQueen`) drop gold via `ILootable`, which is automatically credited to the player (`IGoldHolder`).
* **Inventory & Healing:** Healing potions (`SmallHealingPotion`) can be used both during combat and between rooms via the `ItemUsageService`.
* **Centralized Game Balancing:** All core gameplay numbers and scaling parameters are maintained in `GameBalanceSettings`.
* **Clear Status Display:** `StatusDisplay` shows the player's name, health (`Health / MaxHealth`), current gold outside of combat, and a numbered list of enemies during battles.

---

## Architecture & Project Structure

The codebase strictly separates implementations from abstractions (`*.Interfaces`) to ensure loose coupling, testability, and easy extensibility:

* **`Core` / `Core.Interfaces`:** Contains `GameEngine`, `GameBalanceSettings`, and core control and display abstractions (`IGameLogger`, `IItemSelector`, `IDungeonActionSelector`, `IStatusDisplay`).
* **`Factories` / `Factories.Interfaces`:** Encapsulates object creation via `EnemyFactory` (`Orc`, `OrcQueen`) and `RoomFactory` (`CombatRoom`, `BossRoom`).
* **`Services` / `Services.Interfaces`:** Houses `ItemUsageService`, which coordinates item selection, execution (`Use()`), inventory removal, and logging.
* **`Combat` / `Combat.Interfaces`:** Manages combat flow through `BattleSystem`, `CombatAction`, and attack/selection abstractions (`IAttack`, `LightAttack`, `HeavyAttack`, `ICombatActionSelector`, `IEnemySelector`, `IAttackSelector`).
* **`Entities` / `Entities.Interfaces`:** Defines `Player`, `Orc`, and `OrcQueen` alongside fine-grained capability interfaces (`ICombatant`, `IDamageable`, `IHealable`, `IInventoryHolder`, `IGoldHolder`, `ILootable`).
* **`Items` / `Items.Interfaces`:** Models items such as `SmallHealingPotion` and their behavior contracts (`IItem`, `IConsumable`, `IThrowable`).
* **`World` / `World.Interfaces`:** Represents dungeon rooms (`IRoom`, `CombatRoom`, `BossRoom`).
* **`IO`:** Implements all console-specific input/output (`ConsoleLogger`, `StatusDisplay`, and all `Console*Selector` classes).

---

## Applied SOLID Principles

* **Single Responsibility Principle (SRP):** Game loop (`GameEngine`), combat resolution (`BattleSystem`), item handling (`ItemUsageService`), balancing (`GameBalanceSettings`), and console I/O (`IO`) each have a single, well-defined responsibility.
* **Open/Closed Principle (OCP):** New enemies, room types, attacks, or items can be added without modifying existing core logic.
* **Interface Segregation Principle (ISP):** Instead of bloated base interfaces, entities implement only the specific contracts they need (`IDamageable`, `IHealable`, `IGoldHolder`, `ILootable`).
* **Dependency Inversion Principle (DIP):** All high-level game logic depends strictly on abstractions (`IGameLogger`, `IEnemyFactory`, `IRoomFactory`, `IItemSelector`, etc.), keeping the domain completely decoupled from the console.

---

## Getting Started

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd <project-folder>
   ```
2. Build and run the application:
   ```bash
   dotnet run
   ```
