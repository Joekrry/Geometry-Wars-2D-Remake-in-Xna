using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3.Graphics
{
    public class GridRenderer
    {
        private readonly Texture2D _pixelTexture;
        private readonly List<GridDistortion> _distortions;
        private readonly Random _random;
        private float _gridAnimation;
        
        private const int BaseGridSize = 40;
        private const float PerspectiveDepth = 0.8f;
        private const float GridFadeDistance = 500f;
        private const int BorderWidth = 80; // increased from 60 to 80 to match background
        
        private static readonly Color BaseGridColor = new(0, 80, 150, 60);
        private static readonly Color BrightGridColor = new(100, 200, 255, 120);
        private static readonly Color BorderColor = Color.Cyan;
        private static readonly Color OuterBackgroundColor = new(15, 25, 40, 180);
        private static readonly Color OuterColor = new(15, 25, 40, 120);
        private static readonly Color InnerColor = new(5, 15, 30, 0);

        public GridRenderer(Texture2D pixelTexture)
        {
            _pixelTexture = pixelTexture;
            _distortions = new List<GridDistortion>();
            _random = new Random();
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _gridAnimation += deltaTime * 0.5f;
            
            for (int i = _distortions.Count - 1; i >= 0; i--)
            {
                _distortions[i].Update(deltaTime);
                if (_distortions[i].IsExpired)
                {
                    _distortions.RemoveAt(i);
                }
            }
        }

        public void AddDistortion(Vector2 position, float intensity, float duration = 2f)
        {
            _distortions.Add(new GridDistortion(position, intensity, duration));
        }

        public void Draw(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            DrawOuterBackground(spriteBatch, screenWidth, screenHeight);
            DrawPerspectiveGrid(spriteBatch, screenWidth, screenHeight);
            DrawBorder(spriteBatch, screenWidth, screenHeight);
            DrawMinimalAtmosphere(spriteBatch, screenWidth, screenHeight);
        }

        private void DrawOuterBackground(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            // outer border areas
            spriteBatch.Draw(_pixelTexture, new Rectangle(0, 0, screenWidth, BorderWidth), OuterBackgroundColor);
            spriteBatch.Draw(_pixelTexture, new Rectangle(0, screenHeight - BorderWidth, screenWidth, BorderWidth), OuterBackgroundColor);
            spriteBatch.Draw(_pixelTexture, new Rectangle(0, BorderWidth, BorderWidth, screenHeight - 2 * BorderWidth), OuterBackgroundColor);
            spriteBatch.Draw(_pixelTexture, new Rectangle(screenWidth - BorderWidth, BorderWidth, BorderWidth, screenHeight - 2 * BorderWidth), OuterBackgroundColor);

        }

        private void DrawPerspectiveGrid(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            Vector2 centerPoint = new(screenWidth * 0.5f, screenHeight * 0.5f);
            float pulse = MathF.Sin(_gridAnimation * 2) * 0.1f + 1.0f;
            
            // draw grid lines
            for (int y = -BaseGridSize; y <= screenHeight + BaseGridSize; y += BaseGridSize)
            {
                DrawPerspectiveLine(spriteBatch, screenWidth, screenHeight, y, true, pulse, centerPoint);
            }

            for (int x = -BaseGridSize; x <= screenWidth + BaseGridSize; x += BaseGridSize)
            {
                DrawPerspectiveLine(spriteBatch, screenWidth, screenHeight, x, false, pulse, centerPoint);
            }
        }

        private void DrawPerspectiveLine(SpriteBatch spriteBatch, int screenWidth, int screenHeight, 
            int linePos, bool isHorizontal, float pulse, Vector2 centerPoint)
        {
            const int segments = 50;
            
            for (int i = 0; i < segments; i++)
            {
                float t1 = (float)i / segments;
                float t2 = (float)(i + 1) / segments;
                
                Vector2 start = isHorizontal 
                    ? new Vector2(0, linePos) 
                    : new Vector2(linePos, 0);
                Vector2 end = isHorizontal 
                    ? new Vector2(screenWidth, linePos) 
                    : new Vector2(linePos, screenHeight);
                
                Vector2 point1 = Vector2.Lerp(start, end, t1);
                Vector2 point2 = Vector2.Lerp(start, end, t2);
                
                // Apply distortions
                point1 = ApplyPerspectiveAndDistortions(point1, centerPoint);
                point2 = ApplyPerspectiveAndDistortions(point2, centerPoint);
                
                // fade
                float avgDistance = (Vector2.Distance(point1, centerPoint) + Vector2.Distance(point2, centerPoint)) * 0.5f;
                float fade = Math.Max(0, 1.4f - avgDistance / GridFadeDistance);
                
                if (fade > 0.01f)
                {
                    Color lineColor = Color.Lerp(BaseGridColor, BrightGridColor, fade * pulse) * fade;
                    DrawLine(spriteBatch, point1, point2, lineColor, 1f + fade);
                }
            }
        }

        private Vector2 ApplyPerspectiveAndDistortions(Vector2 point, Vector2 center)
        {
            Vector2 direction = point - center;
            float distance = direction.Length();
            
            if (distance > 0)
            {
                float curveFactor = distance * 0.0015f;
                float curve = MathF.Sin(curveFactor) * PerspectiveDepth;
                direction = Vector2.Normalize(direction) * (distance + curve);
                point = center + direction;
            }
            
            // distortions
            foreach (var distortion in _distortions)
            {
                point = distortion.ApplyDistortion(point);
            }
            
            return point;
        }

        private void DrawBorder(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            float borderGlow = MathF.Sin(_gridAnimation * 6) * 0.3f + 0.7f;
            Color glowBorderColor = BorderColor * borderGlow;
            
            // inner stage border
            for (int i = 0; i < 4; i++)
            {
                float alpha = (4 - i) / 4f;
                float thickness = 1f + i * 0.8f;
                Color color = glowBorderColor * alpha;
                
                DrawBorderLines(spriteBatch, screenWidth, screenHeight, BorderWidth, i, color, thickness);
            }
            
            // outer screen border
            Color dimBorderColor = BorderColor * 0.3f;
            for (int i = 0; i < 2; i++)
            {
                float alpha = (2 - i) / 2f;
                float thickness = 1f + i * 0.5f;
                Color color = dimBorderColor * alpha;
                
                DrawBorderLines(spriteBatch, screenWidth, screenHeight, 0, -i, color, thickness);
            }
        }

        private void DrawBorderLines(SpriteBatch spriteBatch, int screenWidth, int screenHeight, int offset, int expansion, Color color, float thickness)
        {
            int left = offset - expansion;
            int right = screenWidth - offset + expansion;
            int top = offset - expansion;
            int bottom = screenHeight - offset + expansion;
            
            DrawLine(spriteBatch, new Vector2(left, top), new Vector2(right, top), color, thickness);
            DrawLine(spriteBatch, new Vector2(right, top), new Vector2(right, bottom), color, thickness);
            DrawLine(spriteBatch, new Vector2(right, bottom), new Vector2(left, bottom), color, thickness);
            DrawLine(spriteBatch, new Vector2(left, bottom), new Vector2(left, top), color, thickness);
        }

        private void DrawMinimalAtmosphere(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            // atmosphere effects
            for (int i = 0; i < 8; i++)
            {
                float x = (i * 137.5f) % screenWidth;
                float y = (i * 241.3f) % screenHeight;
                float brightness = MathF.Sin(_gridAnimation + i * 0.8f) * 0.2f + 0.3f;
                
                spriteBatch.Draw(_pixelTexture, new Rectangle((int)x, (int)y, 1, 1), 
                    Color.White * (brightness * 0.2f));
            }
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

    public sealed class GridDistortion
    {
        public Vector2 Position { get; }
        public float Intensity { get; }
        public float Duration { get; }
        public float TimeRemaining { get; private set; }
        public bool IsExpired => TimeRemaining <= 0;

        private readonly float _maxRadius;

        public GridDistortion(Vector2 position, float intensity, float duration)
        {
            Position = position;
            Intensity = intensity;
            Duration = duration;
            TimeRemaining = duration;
            _maxRadius = intensity * 100f;
        }

        public void Update(float deltaTime)
        {
            TimeRemaining -= deltaTime;
        }

        public Vector2 ApplyDistortion(Vector2 point)
        {
            if (IsExpired) return point;
            
            float distance = Vector2.Distance(point, Position);
            if (distance > _maxRadius) return point;
            
            float life = TimeRemaining / Duration;
            float falloff = MathF.Pow(1f - distance / _maxRadius, 2);
            float distortionAmount = Intensity * falloff * life * 25f;
            float ripple = MathF.Sin((1f - life) * MathHelper.TwoPi * 3f) * distortionAmount;
            
            Vector2 direction = point - Position;
            if (direction.LengthSquared() > 0.1f)
            {
                return point + Vector2.Normalize(direction) * ripple;
            }
            
            return point;
        }
    }
}