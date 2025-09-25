using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeometryWars3.Graphics
{
    public class BackgroundRenderer
    {
        private readonly Texture2D _pixelTexture;
        private readonly List<Star> _stars;
        private readonly List<NebulaCloud> _nebulaClouds;
        private readonly Random _random;
        private float _time;
        
        // player glow effect (background morphing)
        private Vector2 _playerPosition;
        private const float PlayerGlowRadius = 180f;
        
        private const int StarCount = 500;
        private const int NebulaCloudCount = 20;
        private const int BorderWidth = 80; 
        
        private static readonly Color[] StarColors = {
            Color.White, Color.LightBlue, Color.LightYellow, 
            Color.LightPink, Color.LightGreen, Color.LightCyan
        };
        
        private static readonly Color[] NebulaColors = {
            new(40, 10, 80, 40),    // purple
            new(10, 40, 80, 35),    // blue
            new(80, 20, 40, 30),    // red/pink
            new(20, 80, 40, 35),    // green
            new(60, 40, 10, 30),    // orange
            new(50, 10, 50, 40),    // magenta
            new(10, 60, 60, 35)     // cyan
        };

        private static readonly Color TopColor = new(2, 15, 35, 255);
        private static readonly Color MiddleColor = new(8, 8, 25, 255);
        private static readonly Color BottomColor = new(15, 2, 20, 255);

        public BackgroundRenderer(Texture2D pixelTexture, int screenWidth, int screenHeight)
        {
            _pixelTexture = pixelTexture;
            _random = new Random();
            _stars = new List<Star>(StarCount);
            _nebulaClouds = new List<NebulaCloud>(NebulaCloudCount);
            
            // init player position at center
            _playerPosition = new Vector2(screenWidth / 2f, screenHeight / 2f);
            
            InitializeStars(screenWidth, screenHeight);
            InitializeNebulaClouds(screenWidth, screenHeight);
        }

        public void UpdatePlayerPosition(Vector2 playerPosition)
        {
            _playerPosition = playerPosition;
        }

        private void InitializeStars(int screenWidth, int screenHeight)
        {
            for (int i = 0; i < StarCount; i++)
            {
                _stars.Add(new Star
                {
                    Position = new Vector2(
                        (float)_random.NextDouble() * screenWidth,
                        (float)_random.NextDouble() * screenHeight),
                    Color = StarColors[_random.Next(StarColors.Length)],
                    BaseIntensity = 0.1f + (float)_random.NextDouble() * 0.5f,
                    TwinkleSpeed = 0.3f + (float)_random.NextDouble() * 2.5f,
                    Size = _random.Next(1, 4),
                    Phase = (float)_random.NextDouble() * MathHelper.TwoPi
                });
            }
        }

        private void InitializeNebulaClouds(int screenWidth, int screenHeight)
        {
            for (int i = 0; i < NebulaCloudCount; i++)
            {
                _nebulaClouds.Add(new NebulaCloud
                {
                    Position = new Vector2(
                        (float)_random.NextDouble() * screenWidth * 1.4f - screenWidth * 0.2f,
                        (float)_random.NextDouble() * screenHeight * 1.4f - screenHeight * 0.2f),
                    Color = NebulaColors[_random.Next(NebulaColors.Length)],
                    Size = new Vector2(
                        150 + (float)_random.NextDouble() * 400,
                        150 + (float)_random.NextDouble() * 400),
                    Rotation = (float)_random.NextDouble() * MathHelper.TwoPi,
                    RotationSpeed = ((float)_random.NextDouble() - 0.5f) * 0.15f,
                    PulseSpeed = 0.1f + (float)_random.NextDouble() * 0.4f,
                    Phase = (float)_random.NextDouble() * MathHelper.TwoPi,
                    DriftSpeed = new Vector2(
                        ((float)_random.NextDouble() - 0.5f) * 20f,
                        ((float)_random.NextDouble() - 0.5f) * 20f)
                });
            }
        }

        public void Update(GameTime gameTime)
        {
            _time += (float)gameTime.ElapsedGameTime.TotalSeconds;
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            foreach (var star in _stars)
            {
                star.Update(_time);
            }
            
            foreach (var cloud in _nebulaClouds)
            {
                cloud.Update(deltaTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            DrawMorphingBackground(spriteBatch, screenWidth, screenHeight);
            DrawNebulaEffect(spriteBatch);
            DrawFaintGeometricGrid(spriteBatch, screenWidth, screenHeight);
            DrawStars(spriteBatch);
        }

        private void DrawMorphingBackground(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            int innerWidth = screenWidth - 2 * BorderWidth;
            int innerHeight = screenHeight - 2 * BorderWidth;
            int halfHeight = innerHeight / 2;
            
            // background with player glow morphing effect
            for (int y = 0; y < innerHeight; y += 2) 
            {
                for (int x = 0; x < innerWidth; x += 2)
                {
                    Vector2 pixelPos = new Vector2(BorderWidth + x, BorderWidth + y);
                    float distanceToPlayer = Vector2.Distance(pixelPos, _playerPosition);
                    
                    // base background color
                    float yRatio = (float)y / innerHeight;
                    Color baseColor;
                    
                    if (y < halfHeight)
                    {
                        float topRatio = (float)y / halfHeight;
                        baseColor = Color.Lerp(TopColor, MiddleColor, topRatio);
                    }
                    else
                    {
                        float bottomRatio = (float)(y - halfHeight) / (innerHeight - halfHeight);
                        baseColor = Color.Lerp(MiddleColor, BottomColor, bottomRatio);
                    }
                }
            }
        }

        private void DrawNebulaEffect(SpriteBatch spriteBatch)
        {
            foreach (var cloud in _nebulaClouds)
            {
                DrawNebulaSegments(spriteBatch, cloud);
                DrawNebulaTendrils(spriteBatch, cloud);
            }
        }

        private void DrawNebulaSegments(SpriteBatch spriteBatch, NebulaCloud cloud)
        {
            const int segments = 20;
            for (int i = 0; i < segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi + cloud.Rotation;
                
                float wave1 = MathF.Sin(angle * 3 + cloud.Phase + _time * 0.3f) * 0.3f;
                float wave2 = MathF.Sin(angle * 5 + cloud.Phase + _time * 0.2f) * 0.2f;
                float wave3 = MathF.Sin(angle * 7 + cloud.Phase + _time * 0.1f) * 0.1f;
                float radius = 0.4f + wave1 + wave2 + wave3;
                
                Vector2 offset = new Vector2(
                    MathF.Cos(angle) * cloud.Size.X * radius * 0.6f,
                    MathF.Sin(angle) * cloud.Size.Y * radius * 0.6f);
                
                Vector2 position = cloud.Position + offset;
                float size = cloud.Size.X * 0.4f * (0.8f + radius * 0.5f);
                
                // player proximity effect to nebula
                float distanceToPlayer = Vector2.Distance(position, _playerPosition);
                float playerEffect = 1f;
                if (distanceToPlayer < PlayerGlowRadius * 1.5f)
                {
                    float influence = 1f - (distanceToPlayer / (PlayerGlowRadius * 1.5f));
                    playerEffect = 1f + influence * 0.4f; // Nebula gets brighter near player
                }
                
                Color coreColor = cloud.Color * cloud.CurrentIntensity * 0.8f * playerEffect;
                Color glowColor = cloud.Color * cloud.CurrentIntensity * 0.8f * playerEffect;
                
                DrawTexturedRectangle(spriteBatch, position, size * 1.4f, glowColor);
                DrawTexturedRectangle(spriteBatch, position, size * 0.8f, coreColor);
            }
        }

        private void DrawNebulaTendrils(SpriteBatch spriteBatch, NebulaCloud cloud)
        {
            const int tendrilCount = 8;
            const int tendrilSegments = 15;
            
            for (int i = 0; i < tendrilCount; i++)
            {
                float baseAngle = (float)i / tendrilCount * MathHelper.TwoPi + cloud.Rotation;
                
                for (int j = 0; j < tendrilSegments; j++)
                {
                    float progress = (float)j / tendrilSegments;
                    float angle = baseAngle + MathF.Sin(_time * 0.4f + i) * 0.8f * progress;
                    
                    float distance = cloud.Size.X * (0.2f + progress * 0.6f);
                    Vector2 tendrilPos = cloud.Position + new Vector2(
                        MathF.Cos(angle) * distance,
                        MathF.Sin(angle) * distance);
                    
                    // player proximity effect
                    float distanceToPlayer = Vector2.Distance(tendrilPos, _playerPosition);
                    float playerEffect = 1f;
                    if (distanceToPlayer < PlayerGlowRadius * 1.2f)
                    {
                        float influence = 1f - (distanceToPlayer / (PlayerGlowRadius * 1.2f));
                        playerEffect = 1f + influence * 0.3f;
                    }
                    
                    float intensity = cloud.CurrentIntensity * (1f - progress * 0.7f) * playerEffect;
                    Color tendrilColor = cloud.Color * intensity * 0.4f;
                    
                    int tendrilSize = (int)((1f - progress) * 8f + 2f);
                    DrawTexturedRectangle(spriteBatch, tendrilPos, tendrilSize, tendrilColor);
                }
            }
        }

        private void DrawStars(SpriteBatch spriteBatch)
        {
            foreach (var star in _stars)
            {
                // apply player proximity effect to stars
                float distanceToPlayer = Vector2.Distance(star.Position, _playerPosition);
                float playerEffect = 1f;
                if (distanceToPlayer < PlayerGlowRadius)
                {
                    float influence = 1f - (distanceToPlayer / PlayerGlowRadius);
                    playerEffect = 1f + influence * 0.8f; // stars get brighter near player
                }
                
                Color starColor = star.Color * star.CurrentIntensity * playerEffect;
                
                int glowSize = star.Size + 2;
                DrawTexturedRectangle(spriteBatch, star.Position, glowSize, starColor * 0.3f);
                
                DrawTexturedRectangle(spriteBatch, star.Position, star.Size, starColor);
                
                if (star.Size > 2 && star.CurrentIntensity > 0.4f)
                {
                    spriteBatch.Draw(_pixelTexture,
                        new Rectangle((int)star.Position.X, (int)star.Position.Y, 1, 1),
                        starColor * 1.8f);
                }
            }
        }

        private void DrawTexturedRectangle(SpriteBatch spriteBatch, Vector2 center, float size, Color color)
        {
            spriteBatch.Draw(_pixelTexture,
                new Rectangle(
                    (int)(center.X - size * 0.5f),
                    (int)(center.Y - size * 0.5f),
                    (int)size,
                    (int)size),
                color);
        }

        public void AddStarBurst(Vector2 position, Color color, int count = 5)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi;
                float distance = 20 + (float)_random.NextDouble() * 50;
                
                Vector2 starPosition = position + new Vector2(
                    MathF.Cos(angle) * distance,
                    MathF.Sin(angle) * distance);
                
                _stars.Add(new Star
                {
                    Position = starPosition,
                    Color = color,
                    BaseIntensity = 0.9f,
                    TwinkleSpeed = 6f,
                    Size = 3,
                    Phase = 0f,
                    LifeTime = 2.5f
                });
            }
        }

        private void DrawFaintGeometricGrid(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            int innerWidth = screenWidth - 2 * BorderWidth;
            int innerHeight = screenHeight - 2 * BorderWidth;
            
            // grid settings
            int gridSize = 50;
            Color gridColor = new Color(15, 25, 40, 25);
            
            //  grid opacity with time
            float pulseAlpha = MathF.Sin(_time * 0.1f) * 0.3f + 0.7f;
            gridColor = gridColor * pulseAlpha;
            
            // vertical lines
            for (int x = BorderWidth + gridSize; x < screenWidth - BorderWidth; x += gridSize)
            {
                //  symmetry effect
                float centerDistanceX = Math.Abs(x - screenWidth / 2f);
                float symmetryAlpha = 1f - (centerDistanceX / (innerWidth / 2f)) * 0.5f;
                Color verticalColor = gridColor * symmetryAlpha;
                
                DrawLine(spriteBatch, 
                    new Vector2(x, BorderWidth), 
                    new Vector2(x, screenHeight - BorderWidth), 
                    verticalColor, 1f);
            }
            
            // horizontal lines
            for (int y = BorderWidth + gridSize; y < screenHeight - BorderWidth; y += gridSize)
            {
                // 4way symmetry effect
                float centerDistanceY = Math.Abs(y - screenHeight / 2f);
                float symmetryAlpha = 1f - (centerDistanceY / (innerHeight / 2f)) * 0.5f;
                Color horizontalColor = gridColor * symmetryAlpha;
                
                DrawLine(spriteBatch, 
                    new Vector2(BorderWidth, y), 
                    new Vector2(screenWidth - BorderWidth, y), 
                    horizontalColor, 1f);
            }
            
            // center cross lines 
            Color centerColor = new Color(25, 35, 50, 40) * pulseAlpha;
            
            // vertical center line
            DrawLine(spriteBatch,
                new Vector2(screenWidth / 2f, BorderWidth),
                new Vector2(screenWidth / 2f, screenHeight - BorderWidth),
                centerColor, 1.5f);
            
            // horizontal center line
            DrawLine(spriteBatch,
                new Vector2(BorderWidth, screenHeight / 2f),
                new Vector2(screenWidth - BorderWidth, screenHeight / 2f),
                centerColor, 1.5f);
            
            // intersection points with glow
            for (int x = BorderWidth + gridSize; x < screenWidth - BorderWidth; x += gridSize)
            {
                for (int y = BorderWidth + gridSize; y < screenHeight - BorderWidth; y += gridSize)
                {
                    float distanceFromCenter = Vector2.Distance(new Vector2(x, y), new Vector2(screenWidth / 2f, screenHeight / 2f));
                    float maxDistance = MathF.Sqrt((innerWidth * innerWidth + innerHeight * innerHeight) / 6f);
                    float intersectionAlpha = 1f - (distanceFromCenter / maxDistance) * 0.7f;
                    
                    Color intersectionColor = new Color(30, 40, 60, 30) * intersectionAlpha * pulseAlpha;
                    
                    spriteBatch.Draw(_pixelTexture,
                        new Rectangle(x - 1, y - 1, 3, 3),
                        intersectionColor);
                }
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

    public class Star
    {
        public Vector2 Position;
        public Color Color;
        public float BaseIntensity;
        public float TwinkleSpeed;
        public int Size;
        public float Phase;
        public float LifeTime = -1f;
        
        public float CurrentIntensity { get; private set; }

        public void Update(float time)
        {
            if (LifeTime > 0)
            {
                LifeTime -= time;
                if (LifeTime <= 0)
                {
                    BaseIntensity = 0f;
                    return;
                }
            }
            
            float twinkle = MathF.Sin(time * TwinkleSpeed + Phase) * 0.4f + 0.6f;
            CurrentIntensity = BaseIntensity * twinkle;
            
            if (LifeTime > 0 && LifeTime < 0.4f)
            {
                CurrentIntensity *= LifeTime / 0.8f;
            }
        }
    }

    public class NebulaCloud
    {
        public Vector2 Position;
        public Color Color;
        public Vector2 Size;
        public float Rotation;
        public float RotationSpeed;
        public float PulseSpeed;
        public float Phase;
        public Vector2 DriftSpeed;
        
        public float CurrentIntensity { get; private set; }

        public void Update(float deltaTime)
        {
            Rotation += RotationSpeed * deltaTime;
            Phase += PulseSpeed * deltaTime;
            Position += DriftSpeed * deltaTime;
            
            CurrentIntensity = 
                MathF.Sin(Phase) * 0.3f + 
                MathF.Sin(Phase * 2.3f) * 0.2f + 
                MathF.Sin(Phase * 0.7f) * 0.15f + 
                0.6f;
        }
    }
}