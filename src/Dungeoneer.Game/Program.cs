using Dungeoneer.Core.Diagnostics;
using Dungeoneer.Game;
using Dungeoneer.Game.Diagnostics;

using var game = new GameRoot(new ConsoleDiagnosticSink());
game.Run();
