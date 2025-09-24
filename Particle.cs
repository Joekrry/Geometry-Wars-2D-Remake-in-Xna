using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3
{
    public class Particle
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public Color Color { get; set; }
        public float Life { get; set; }
        public float MaxLife { get; set; }
        public bool IsDead => Life <= 0;
        
        private readonly Texture2D _pixelTexture;
        private readonly float _initialLife;

        public Particle(Vector2 position, Vector2 velocity, Color color, float life, Texture2D pixelTexture)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            Life = life;
            MaxLife = life;
            _initialLife = life;
            _pixelTexture = pixelTexture;
        }

        public void Update(float deltaTime)
        {
            Position += Velocity * deltaTime;
            Life -= deltaTime;
            
            // fade over time
            float lifeRatio = Life / MaxLife;
            Color = Color * lifeRatio;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            
            // draw particle with varying size based on life
            float lifeRatio = Life / MaxLife;
            int size = Math.Max(1, (int)(3 * lifeRatio));
            
            spriteBatch.Draw(_pixelTexture,
                new Rectangle((int)(Position.X - size / 2), (int)(Position.Y - size / 2), size, size),
                Color);
        }
    }
}