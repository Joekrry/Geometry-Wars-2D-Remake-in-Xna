using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3
{
    public sealed class Bullet
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; }
        public bool IsDead { get; set; }
        public float Radius => 3f;
        
        private float _lifeTime = 3f;
        private readonly Texture2D _pixelTexture;
        private float _animationTime = 0f;

        public Bullet(Vector2 position, Vector2 velocity, Texture2D pixelTexture)
        {
            Position = position;
            Velocity = velocity;
            _pixelTexture = pixelTexture;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            Position += Velocity * deltaTime;
            _lifeTime -= deltaTime;
            _animationTime += deltaTime;
            
            if (_lifeTime <= 0 || IsOffScreen())
            {
                IsDead = true;
            }
        }

        private bool IsOffScreen() =>
            Position.X < 0 || Position.X > GeometryWarsGame.ScreenWidth ||
            Position.Y < 0 || Position.Y > GeometryWarsGame.ScreenHeight;

        public void Draw(SpriteBatch spriteBatch)
        {
            // draw bullets as glowing lines with length based on velocity
            float pulse = MathF.Sin(_animationTime * 8f) * 0.3f + 0.8f;
            
            Color coreColor = Color.Orange * pulse;
            Color glowColor = new Color(255, 200, 100) * (0.8f * pulse);
            
            // calculate line length and direction based on velocity
            Vector2 velocityDirection = Vector2.Normalize(Velocity);
            float bulletLength = 12f; // line length for the bullet trail
            
            Vector2 bulletStart = Position - velocityDirection * (bulletLength * 0.5f);
            Vector2 bulletEnd = Position + velocityDirection * (bulletLength * 0.5f);
            
            // draw glow layer
            DrawLine(spriteBatch, bulletStart, bulletEnd, glowColor, 3f);
            
            // draw main body
            DrawLine(spriteBatch, bulletStart, bulletEnd, coreColor, 2f);
            
            // draw bright center
            DrawLine(spriteBatch, bulletStart, bulletEnd, Color.White * (0.8f * pulse), 3f);
        }

        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 direction = end - start;
            float length = direction.Length();
            
            if (length > 0.1f)
            {
                float angle = MathF.Atan2(direction.Y, direction.X);
                spriteBatch.Draw(_pixelTexture, start, null, color, angle, Vector2.Zero, 
                    new Vector2(length, thickness), SpriteEffects.None, 0f);
            }
        }
    }
}