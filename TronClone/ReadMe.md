# TronClone

A classic 2-player console clone of the arcade game **Tron** (Light Cycles), built in **C# / .NET** with a clean, service-oriented architecture.

---

## Gameplay

Two players control their Light Cycles (`@` and `#`) simultaneously across a two-dimensional grid. Every move leaves behind a permanent trail.

**Objective:** Outlast your opponent. Crashing into the arena boundaries, your own trail, or your opponent's trail ends the round.

---

## Features

* **Local 2-Player Multiplayer:** Two players compete head-to-head on the same keyboard.
* **Flicker-Free Console Rendering:** Uses `StringBuilder` frame buffering and cursor positioning (`Console.SetCursorPosition`) for smooth updates without screen flicker.
* **Clean Architecture:** Strict separation of concerns across game logic (`Core`), models (`Entities`), console I/O (`IO`), and game services (`Services`) via interfaces.

---

## Controls

| Player | Symbol | Up | Down | Left | Right |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Player 1** | `@` | `W` | `S` | `A` | `D` |
| **Player 2** | `#` | `Up Arrow` | `Down Arrow` | `Left Arrow` | `Right Arrow` |

*(Note: Adjust the key bindings above if your `DirectionService` uses different keys.)*

---

## Project Structure

```text
TronClone/
├── CLI/                 # Playfield definitions & interfaces (e.g., IPlayField)
├── Core/                # Central GameEngine and main game loop
├── Entities/            # Domain models (Player, Direction enum)
├── IO/                  # Console input/output abstractions (Logger, ILogger)
├── Services/            # Game logic (movement, collision checks, rendering, input)
└── Program.cs           # Entry point & dependency setup
```

---

## Getting Started

### Prerequisites

* [.NET SDK](https://microsoft.com) (.NET 8.0 or newer)

### Running the Game

1. **Clone the repository:**
   ```bash
   git clone <your-repository-url>
   cd TronClone
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

---

## Future Improvements

* Start menu and instant round restart without closing the app
* Colored console rendering for players and trails
* Configurable tick speed and arena dimensions
* Multi-round score tracking

---

## License

This project is licensed under the **MIT License** – feel free to use, modify, and distribute it.
