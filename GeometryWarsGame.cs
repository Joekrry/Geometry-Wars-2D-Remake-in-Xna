using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GeometryWars3.Graphics;

namespace GeometryWars3
{
    public class GeometryWarsGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        
        // rendering systems
        private GridRenderer _gridRenderer;
        private BackgroundRenderer _backgroundRenderer;
        
        // game objects
        private Player _player;
        private List<Enemy> _enemies;
        private List<Bullet> _bullets;
        private List<Particle> _particles;
        private EnemySpawner _enemySpawner;
        
        // game state
        private int _score = 0;
        private int _lives = 3;
        private int _multiplier = 1;
        private float _multiplierTimer = 0f;
        private const float MultiplierDecayTime = 5f;
        private GameState _gameState = GameState.Playing;
        
        // player wake effect
        private float _wakeTimer = 0f;
        private const float WakeInterval = 0.01f;
        private Vector2 _lastPlayerPosition;
        private const float MinMovementDistance = 30f;
        
        // graphics
        private Texture2D _pixelTexture;
        
        public static int ScreenWidth = 1920;
        public static int ScreenHeight = 1080;

        public GeometryWarsGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            _graphics.PreferredBackBufferWidth = ScreenWidth;
            _graphics.PreferredBackBufferHeight = ScreenHeight;
            _graphics.IsFullScreen = false;
            
            // high frame rate (240 fps)
            _graphics.SynchronizeWithVerticalRetrace = false;
            IsFixedTimeStep = false;
            
            _graphics.ApplyChanges();
            
            _enemies = new List<Enemy>();
            _bullets = new List<Bullet>();
            _particles = new List<Particle>();
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // create 1x1 white texture for drawing primitives
            _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            _pixelTexture.SetData(new[] { Color.White });
            
            // initialize rendering systems
            _gridRenderer = new GridRenderer(_pixelTexture);
            _backgroundRenderer = new BackgroundRenderer(_pixelTexture, ScreenWidth, ScreenHeight);
            
            // initialize game objects
            _player = new Player(new Vector2(ScreenWidth / 2, ScreenHeight / 2), _pixelTexture);
            _enemySpawner = new EnemySpawner(_pixelTexture);
            
            // initialize player wake tracking
            _lastPlayerPosition = _player.Position;
        }

        protected override void Update(GameTime gameTime)
        {
            // update input manager first
            InputManager.Update();
            
            if (InputManager.IsExitPressed())
                Exit();

            if (_gameState == GameState.Playing)
            {
                UpdatePlaying(gameTime);
            }
            else if (_gameState == GameState.GameOver)
            {
                if (InputManager.WasRestartJustPressed())
                {
                    RestartGame();
                }
            }
            
            // update rendering systems
            _gridRenderer.Update(gameTime);
            _backgroundRenderer.Update(gameTime);

            base.Update(gameTime);
        }

        private void UpdatePlaying(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // update player (pass enemies for auto-aim)
            _player.Update(gameTime, _enemies);
            
            // update background renderer with player position for void tracking
            _backgroundRenderer.UpdatePlayerPosition(_player.Position);
            
            // update player wake effect
            UpdatePlayerWake(deltaTime);
            
            // get new bullets from player
            _bullets.AddRange(_player.GetNewBullets());
            
            // spawn enemies
            _enemies.AddRange(_enemySpawner.Update(gameTime));
            
            // update enemies
            foreach (var enemy in _enemies)
            {
                enemy.Update(gameTime, _player.Position);
            }
            
            // update bullets
            foreach (var bullet in _bullets)
            {
                bullet.Update(gameTime);
            }
            
            // update particles
            foreach (var particle in _particles)
            {
                particle.Update(deltaTime);
            }
            
            // check collisions
            CheckCollisions();
            
            // update multiplier
            _multiplierTimer += deltaTime;
            if (_multiplierTimer >= MultiplierDecayTime && _multiplier > 1)
            {
                _multiplier--;
                _multiplierTimer = 0f;
            }
            
            // remove dead objects
            _enemies.RemoveAll(e => e.IsDead);
            _bullets.RemoveAll(b => b.IsDead);
            _particles.RemoveAll(p => p.IsDead);
            
            // check player death
            if (_player.IsDead)
            {
                _lives--;
                
                // grid distortion when player dies
                _gridRenderer.AddDistortion(_player.Position, 2.0f, 3.0f);
                
                if (_lives <= 0)
                {
                    _gameState = GameState.GameOver;
                }
                else
                {
                    _player.Respawn(new Vector2(ScreenWidth / 2, ScreenHeight / 2));
                    _multiplier = 1;
                    _multiplierTimer = 0f;
                    
                    // reset wake tracking for respawned player
                    _lastPlayerPosition = _player.Position;
                    _wakeTimer = 0f;
                }
            }
        }

        private void UpdatePlayerWake(float deltaTime)

        {
            // only create wake effects during normal gameplay (not when immune/respawning)
            if (_player.IsImmune || _player.IsDead) return;
            
            _wakeTimer += deltaTime;
            
            // check if enough time has passed and player has moved sufficient distance
            if (_wakeTimer >= WakeInterval)
            {
                float distanceMoved = Vector2.Distance(_player.Position, _lastPlayerPosition);
                
                if (distanceMoved >= MinMovementDistance)
                {
                    // create wake distortion behind the player
                    CreatePlayerWake();
                    _wakeTimer = 0f;
                    _lastPlayerPosition = _player.Position;
                }
                else
                {
                    // reset timer if player hasn't moved enough (stationary)
                    _wakeTimer = WakeInterval * 0.7f; // reduced timer for stationary check
                }
            }
        }

        private void CreatePlayerWake()
        {
            // calculate wake position based on player's recent movement
            Vector2 currentPos = _player.Position;
            Vector2 lastPos = _lastPlayerPosition;
            
            // calculate movement direction to place wake behind player
            Vector2 movementDirection = Vector2.Normalize(currentPos - lastPos);
            
            // place wake distortion behind the player
            float wakeDistance = 60f; // distance behind player to create wake
            Vector2 wakePosition = currentPos - (movementDirection * wakeDistance);
            
            // ensure wake position is within screen bounds
            wakePosition.X = MathHelper.Clamp(wakePosition.X, 100, ScreenWidth - 100);
            wakePosition.Y = MathHelper.Clamp(wakePosition.Y, 100, ScreenHeight - 100);
            
            // create subtle wake distortion
            _gridRenderer.AddDistortion(wakePosition, 0.8f, 2.5f);
            
            // optional: create smaller secondary wake for enhanced effect
            Vector2 secondaryWakePos = currentPos - (movementDirection * (wakeDistance * 0.6f));
            secondaryWakePos.X = MathHelper.Clamp(secondaryWakePos.X, 100, ScreenWidth - 100);
            secondaryWakePos.Y = MathHelper.Clamp(secondaryWakePos.Y, 100, ScreenHeight - 100);
            
            _gridRenderer.AddDistortion(secondaryWakePos, 0.4f, 1.8f);
        }

        private void CheckCollisions()
        {
            // player vs enemies (only if not immune)
            if (!_player.IsImmune)
            {
                foreach (var enemy in _enemies)
                {
                    if (!enemy.IsInvulnerable && Vector2.Distance(_player.Position, enemy.Position) < (_player.Radius + enemy.Radius))
                    {
                        _player.TakeDamage();
                        break;
                    }
                }
            }
            
            // bullets vs enemies
            foreach (var bullet in _bullets.ToList())
            {
                foreach (var enemy in _enemies.ToList())
                {
                    if (!enemy.IsInvulnerable && Vector2.Distance(bullet.Position, enemy.Position) < (bullet.Radius + enemy.Radius))
                    {
                        bullet.IsDead = true;
                        enemy.IsDead = true;
                        
                        // add score
                        _score += enemy.ScoreValue * _multiplier;
                        if (_multiplier < 150) _multiplier++;
                        _multiplierTimer = 0f;
                        
                        // create explosion
                        CreateExplosion(enemy.Position, enemy.Color);
                        
                        // add grid distortion and background effects
                        _gridRenderer.AddDistortion(enemy.Position, 0.5f, 1.5f);
                        _backgroundRenderer.AddStarBurst(enemy.Position, enemy.Color, 3);
                        
                        break;
                    }
                }
            }
        }

        private void CreateExplosion(Vector2 position, Color color)
        {
            Random rand = new Random();
            for (int i = 0; i < 12; i++)
            {
                float angle = (float)(rand.NextDouble() * MathHelper.TwoPi);
                float speed = 50 + (float)(rand.NextDouble() * 100);
                Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * speed;
                
                _particles.Add(new Particle(position, velocity, color, 1.5f, _pixelTexture));
            }
        }

        private void RestartGame()
        {
            _gameState = GameState.Playing;
            _score = 0;
            _lives = 3;
            _multiplier = 1;
            _multiplierTimer = 0f;
            
            _player.Respawn(new Vector2(ScreenWidth / 2, ScreenHeight / 2));
            _enemies.Clear();
            _bullets.Clear();
            _particles.Clear();
            _enemySpawner = new EnemySpawner(_pixelTexture);
            
            // reset wake tracking
            _lastPlayerPosition = _player.Position;
            _wakeTimer = 0f;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // draw background layers
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);
            _backgroundRenderer.Draw(_spriteBatch, ScreenWidth, ScreenHeight);
            _spriteBatch.End();
            
            // draw grid with additive blending for glow effect (includes wake distortions)
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);
            _gridRenderer.Draw(_spriteBatch, ScreenWidth, ScreenHeight);
            _spriteBatch.End();
            
            // draw game objects with additive blending for glow effect
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);
            
            // draw spawning enemy animations
            _enemySpawner.DrawSpawningAnimations(_spriteBatch);
            
            _player.Draw(_spriteBatch);
            
            foreach (var enemy in _enemies)
                enemy.Draw(_spriteBatch);
                
            foreach (var bullet in _bullets)
                bullet.Draw(_spriteBatch);
                
            foreach (var particle in _particles)
                particle.Draw(_spriteBatch);
            
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }

    public enum GameState
    {
        Playing,
        GameOver
    }
}