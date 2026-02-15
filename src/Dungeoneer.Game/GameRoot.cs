using System;
using Dungeoneer.Core.Components;
using Dungeoneer.Core.Diagnostics;
using Dungeoneer.Core.ECS;
using Dungeoneer.Core.Systems;
using Dungeoneer.Core.Timing;
using Dungeoneer.Core.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using NumericsVector2 = System.Numerics.Vector2;

namespace Dungeoneer.Game;

public sealed class GameRoot : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch? _spriteBatch;
    private readonly TickService _tickService;
    private readonly EntityManager _entityManager = new();
    private readonly WorldContext _worldContext;
    private readonly SystemRegistry _systemRegistry;

    public GameRoot(IDiagnosticSink diagnosticSink)
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1600,
            PreferredBackBufferHeight = 900,
            SynchronizeWithVerticalRetrace = true
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        IsFixedTimeStep = false;

        _worldContext = new WorldContext(_entityManager);
        _systemRegistry = new SystemRegistry(_worldContext);
        _tickService = new TickService(TimeSpan.FromSeconds(1d / 60d));

        _systemRegistry.Register(new TransformSystem(_entityManager), order: 10);
        _systemRegistry.Register(new HeartbeatSystem(diagnosticSink), order: 1000);

        _tickService.TickProcessed += OnTickProcessed;

        SeedTestEntity();
    }

    private void SeedTestEntity()
    {
        var entity = _entityManager.CreateEntity();
        _entityManager.AddComponent(entity, new TransformComponent
        {
            Position = NumericsVector2.Zero,
            Velocity = new NumericsVector2(16, 4)
        });
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        _tickService.Advance(gameTime.ElapsedGameTime);

        base.Update(gameTime);
    }

    private void OnTickProcessed(Tick tick)
    {
        _systemRegistry.UpdateAll(tick);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch?.Begin();
        // TODO: draw placeholder geometry once renderer is implemented.
        _spriteBatch?.End();

        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tickService.TickProcessed -= OnTickProcessed;
            _spriteBatch?.Dispose();
        }

        base.Dispose(disposing);
    }
}
