using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3
{
    public class SpawningEnemy
    {
        public Enemy Enemy { get; private set; }
        public Vector2 Position { get; private set; }
        public float SpawnTime { get; private set; }
        public float SpawnDuration { get; private set; }
        public bool IsReadyToSpawn => SpawnTime >= SpawnDuration;

        public SpawningEnemy(Enemy enemy, Vector2 position, float spawnDuration)
        {
            Enemy = enemy;
            Position = position;
            SpawnDuration = spawnDuration;
            SpawnTime = 0f;
        }

        public void Update(float deltaTime)
        {
            SpawnTime += deltaTime;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (IsReadyToSpawn) return;
            
            float progress = SpawnTime / SpawnDuration;
            
            // teleport animation effects
            Color glowColor = Enemy.Color;
            
            // draw teleport rings expanding outward
            for (int i = 0; i < 5; i++)
            {
                float ringDelay = i * 0.2f; // stagger ring appearances
                float ringProgress = Math.Max(0, progress - ringDelay);
                
                if (ringProgress > 0)
                {
                    float radius = (15f + i * 8f) * (ringProgress * 2f); // rings expand quickly
                    float alpha = (1f - ringProgress) * (5 - i) / 5f;
                    
                    Color ringColor = glowColor * alpha * 0.8f;
                    DrawCircle(spriteBatch, Position, radius, ringColor, pixelTexture);
                }
            }
            
            // draw energy particles swirling inward
            int particleCount = 12;
            for (int i = 0; i < particleCount; i++)
            {
                float particleAngle = (float)i / particleCount * MathHelper.TwoPi + SpawnTime * 3f;
                float spiralRadius = 40f * (1f - progress);
                
                Vector2 particlePos = Position + new Vector2(
                    MathF.Cos(particleAngle) * spiralRadius,
                    MathF.Sin(particleAngle) * spiralRadius
                );
                
                float particleAlpha = progress * 0.7f;
                Color particleColor = Color.White * particleAlpha;
                
                spriteBatch.Draw(pixelTexture, 
                    new Rectangle((int)(particlePos.X - 1), (int)(particlePos.Y - 1), 3, 3), 
                    particleColor);
            }
            
            if (progress > 0.3f)
            {
                float enemyScale = (progress - 0.3f) / 0.7f;
                enemyScale = MathF.Pow(enemyScale, 0.5f);
                
                DrawScaledEnemyPreview(spriteBatch, pixelTexture, enemyScale);
            }
        }
        
        private void DrawScaledEnemyPreview(SpriteBatch spriteBatch, Texture2D pixelTexture, float scale)
        {
            Color enemyColor = Enemy.Color * scale;
            float radius = Enemy.Radius * scale;
            
            if (Enemy is GeometryWars3.PinkSquare)
            {
                DrawSquare(spriteBatch, Position, radius, enemyColor, pixelTexture);
            }
            else if (Enemy is GeometryWars3.BlueDiamond)
            {
                DrawDiamond(spriteBatch, Position, radius, enemyColor, pixelTexture);
            }
            else if (Enemy is GeometryWars3.GreenCircle)
            {
                DrawCircle(spriteBatch, Position, radius, enemyColor, pixelTexture);
            }
            else if (Enemy is GeometryWars3.OrangeTriangle)
            {
                DrawTriangle(spriteBatch, Position, radius, enemyColor, pixelTexture);
            }
        }
        
        private void DrawSquare(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, Texture2D pixelTexture)
        {
            spriteBatch.Draw(pixelTexture,
                new Rectangle((int)(center.X - radius), (int)(center.Y - radius), (int)(radius * 2), (int)(radius * 2)),
                null, color, 0f, Vector2.Zero, SpriteEffects.None, 0f);
        }
        
        private void DrawDiamond(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, Texture2D pixelTexture)
        {
            Vector2[] points = {
                center + new Vector2(0, -radius),
                center + new Vector2(radius, 0),
                center + new Vector2(0, radius),
                center + new Vector2(-radius, 0)
            };
            
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 start = points[i];
                Vector2 end = points[(i + 1) % points.Length];
                DrawLine(spriteBatch, start, end, color, pixelTexture);
            }
        }
        
        private void DrawTriangle(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, Texture2D pixelTexture)
        {
            Vector2[] points = {
                center + new Vector2(radius, 0),
                center + new Vector2(-radius/2, -radius),
                center + new Vector2(-radius/2, radius)
            };
            
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 start = points[i];
                Vector2 end = points[(i + 1) % points.Length];
                DrawLine(spriteBatch, start, end, color, pixelTexture);
            }
        }
        
        private void DrawCircle(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, Texture2D pixelTexture)
        {
            int segments = Math.Max(8, (int)(radius * 0.5f));
            
            for (int i = 0; i < segments; i++)
            {
                float angle1 = (float)i / segments * MathHelper.TwoPi;
                float angle2 = (float)(i + 1) / segments * MathHelper.TwoPi;
                
                Vector2 point1 = center + new Vector2(MathF.Cos(angle1) * radius, MathF.Sin(angle1) * radius);
                Vector2 point2 = center + new Vector2(MathF.Cos(angle2) * radius, MathF.Sin(angle2) * radius);
                
                DrawLine(spriteBatch, point1, point2, color, pixelTexture);
            }
        }
        
        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, Texture2D pixelTexture)
        {
            Vector2 direction = end - start;
            float length = direction.Length();
            
            if (length > 0.1f)
            {
                float angle = MathF.Atan2(direction.Y, direction.X);
                spriteBatch.Draw(pixelTexture, start, null, color, angle, Vector2.Zero, 
                    new Vector2(length, 1.5f), SpriteEffects.None, 0f);
            }
        }
    }
}