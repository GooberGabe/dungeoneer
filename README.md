# Dungeoneer

Modular, sprite-based tower-defense game built with MonoGame. This repo currently focuses on the "Engine Foundations" slice: ECS core, deterministic tick loop, and a MonoGame host stub.

## Getting Started

1. **Prerequisites**
	- [.NET 8 SDK](https://dotnet.microsoft.com/download)
	- Desktop OpenGL dependencies (MonoGame automatically brings SDL/OpenAL via NuGet)
2. **Restore & Build**
	```bash
	dotnet restore
	dotnet build Dungeoneer.sln
	```
3. **Run the Game Host**
	```bash
	dotnet run --project src/Dungeoneer.Game
	```
	A placeholder window opens, with the ECS/tick loop printing heartbeat diagnostics to the console.
4. **Execute Tests**
	```bash
	dotnet test tests/Dungeoneer.Core.Tests
	```

## Repository Layout

| Path | Description |
| --- | --- |
| `src/Dungeoneer.Core` | Entity/component management, tick service, baseline systems |
| `src/Dungeoneer.Game` | MonoGame host that wires rendering/tick services together |
| `tests/Dungeoneer.Core.Tests` | xUnit tests covering ECS and timing primitives |

For architecture context and roadmap, see [ARCHITECTURE.md](ARCHITECTURE.md).
