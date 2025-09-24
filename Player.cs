using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3
{
    public sealed class Player
    {
        public Vector2 Position { get; set; }
        public float Rotation { get; set; }
        public bool IsDead { get; set; }
        public bool IsImmune { get; private set; }
        public float Radius => 16f;
        
        private Vector2 _velocity;
        private float _shootCooldown = 0f;
        private float _immunityTimer = 0f;
        private readonly List<Bullet> _newBullets;
        private readonly Texture2D _pixelTexture;
        
        private const float Speed = 350f;
        private const float ShootRate = 18f;
        private const float ImmunityTime = 3f;
        private const int StageMargin = 80;

        public Player(Vector2 position, Texture2D pixelTexture)
        {
            Position = position;
            _pixelTexture = pixelTexture;
            _newBullets = new List<Bullet>();
        }

        public void Update(GameTime gameTime, List<Enemy> enemies = null)
        {
            if (IsDead) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            UpdateImmunity(deltaTime);
            HandleInput(deltaTime, enemies);
            UpdatePosition(deltaTime);
        }

        private void UpdateImmunity(float deltaTime)
        {
            if (!IsImmune) return;
            
            _immunityTimer += deltaTime;
            if (_immunityTimer >= ImmunityTime)
            {
                IsImmune = false;
                _immunityTimer = 0f;
            }
        }

        private void HandleInput(float deltaTime, List<Enemy> enemies)
        {
            // movement
            Vector2 movementInput = InputManager.GetMovementInput();
            _velocity = movementInput * Speed;
            
            // aim
            Vector2 aimDirection = InputManager.GetAimInput(Position, enemies);
            if (aimDirection != Vector2.Zero)
            {
                Rotation = MathF.Atan2(aimDirection.Y, aimDirection.X);
            }
            
            HandleShooting(deltaTime);
        }

        private void HandleShooting(float deltaTime)
        {
            if (InputManager.IsShooting())
            {
                // vibration while shooting
                if (InputManager.IsGamePadConnected())
                {
                    InputManager.SetVibration(0.15f, 0.15f, 0.1f);
                }
                
                _shootCooldown -= deltaTime;
                if (_shootCooldown <= 0)
                {
                    Shoot();
                    _shootCooldown = 1f / ShootRate;
                }
            }
            else if (InputManager.IsGamePadConnected())
            {
                InputManager.StopVibration();
            }
        }

        private void UpdatePosition(float deltaTime)
        {
            Position += _velocity * deltaTime;
            
            // enforce border
            Position = new Vector2(
                MathHelper.Clamp(Position.X, Radius + StageMargin, GeometryWarsGame.ScreenWidth - Radius - StageMargin),
                MathHelper.Clamp(Position.Y, Radius + StageMargin, GeometryWarsGame.ScreenHeight - Radius - StageMargin)
            );
        }

        private void Shoot()
        {
            Vector2 bulletDirection = new(MathF.Cos(Rotation), MathF.Sin(Rotation));
            Vector2 bulletStart = Position + bulletDirection * (Radius + 3);
            
            _newBullets.Add(new Bullet(bulletStart, bulletDirection * 600f, _pixelTexture));
        }

        public List<Bullet> GetNewBullets()
        {
            var result = new List<Bullet>(_newBullets);
            _newBullets.Clear();
            return result;
        }

        public void TakeDamage()
        {
            if (!IsImmune)
            {
                IsDead = true;
            }
        }

        public void Respawn(Vector2 position)
        {
            Position = position;
            IsDead = false;
            IsImmune = true;
            _immunityTimer = 0f;
            _velocity = Vector2.Zero;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            
            // blip during immunity
            if (IsImmune && ((int)(_immunityTimer * 8)) % 2 == 0) return;
            
            DrawShip(spriteBatch, Position, Color.Cyan, 1f, Rotation);
        }

        private void DrawShip(SpriteBatch spriteBatch, Vector2 position, Color color, float scale, float rotation)
        {
            float shipScale = scale * 2.5f;
            
            Vector2[] vertices = {
                new(10 * shipScale, 0),
                new(-5 * shipScale, -5 * shipScale),
                new(-3 * shipScale, 0),
                new(-5 * shipScale, 5 * shipScale)
            };
            
            // transform vertices
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Vector2.Transform(vertices[i], Matrix.CreateRotationZ(rotation)) + position;
            }
            
            // ship outline
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 start = vertices[i];
                Vector2 end = vertices[(i + 1) % vertices.Length];
                DrawLine(spriteBatch, start, end, color, 3f);
            }
        }

        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 direction = end - start;
            float length = direction.Length();
            if (length < 0.1f) return;
            
            float angle = MathF.Atan2(direction.Y, direction.X);
            spriteBatch.Draw(_pixelTexture, start, null, color, angle, Vector2.Zero, 
                new Vector2(length, thickness), SpriteEffects.None, 0f);
        }
    }
}