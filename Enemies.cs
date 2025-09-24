using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace GeometryWars3
{
    public abstract class Enemy
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public float Rotation { get; set; }
        public float Radius { get; protected set; }
        public bool IsDead { get; set; }
        public Color Color { get; protected set; }
        public int ScoreValue { get; protected set; }
        public bool IsInvulnerable { get; protected set; }
        
        protected Texture2D _pixelTexture;
        protected float _speed;
        protected float _invulnerabilityTimer = 0f;
        
        // stage boundaries 
        protected const int StageMargin = 80;

        protected Enemy(Vector2 position, float radius, Color color, int scoreValue, float speed, Texture2D pixelTexture)
        {
            Position = position;
            Radius = radius;
            Color = color;
            ScoreValue = scoreValue;
            _speed = speed;
            _pixelTexture = pixelTexture;
            IsInvulnerable = true; // start invulnerable during spawn animation
        }

        public virtual void Update(GameTime gameTime, Vector2 playerPosition)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Velocity * deltaTime;
            
            // remove if too far off screen
            if (Position.X < -100 || Position.X > GeometryWarsGame.ScreenWidth + 100 ||
                Position.Y < -100 || Position.Y > GeometryWarsGame.ScreenHeight + 100)
            {
                IsDead = true;
            }
        }

        // make the enemy vulnerable to damage - called when spawn animation completes
        public void SetVulnerable()
        {
            IsInvulnerable = false;
        }

        public abstract void Draw(SpriteBatch spriteBatch);

        protected void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 direction = end - start;
            float length = direction.Length();
            float angle = (float)Math.Atan2(direction.Y, direction.X);
            
            spriteBatch.Draw(_pixelTexture, start, null, color, angle, Vector2.Zero, 
                new Vector2(length, thickness), SpriteEffects.None, 0f);
        }

        protected void DrawCircle(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, float thickness)
        {
            int segments = Math.Max(8, (int)(radius * 0.5f));
            Vector2[] vertices = new Vector2[segments];
            
            for (int i = 0; i < segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                vertices[i] = center + new Vector2(
                    radius * (float)Math.Cos(angle),
                    radius * (float)Math.Sin(angle)
                );
            }

            for (int i = 0; i < segments; i++)
            {
                Vector2 start = vertices[i];
                Vector2 end = vertices[(i + 1) % segments];
                DrawLine(spriteBatch, start, end, color, thickness);
            }
        }

        protected void DrawPolygon(SpriteBatch spriteBatch, Vector2[] vertices, Color color, float thickness)
        {
            // apply invulnerability flashing effect 
            if (IsInvulnerable)
            {
                float flashPhase = (float)DateTime.Now.Millisecond * 0.02f;
                if ((int)flashPhase % 2 == 0)
                {
                    color = color * 0.3f;
                }
            }
            
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 start = vertices[i];
                Vector2 end = vertices[(i + 1) % vertices.Length];
                DrawLine(spriteBatch, start, end, color, thickness);
            }
        }
        
        protected void DrawCircleWithFlash(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, float thickness)
        {
            if (IsInvulnerable)
            {
                // flash during spawn animation
                float flashPhase = (float)DateTime.Now.Millisecond * 0.02f;
                if ((int)flashPhase % 2 == 0)
                {
                    color = color * 0.3f; //enemy dim effect
                }
            }
            
            DrawCircle(spriteBatch, center, radius, color, thickness);
        }
    }

    // pink square
    public class PinkSquare : Enemy
    {
        public PinkSquare(Vector2 position, Texture2D pixelTexture) 
            : base(position, 16f, Color.HotPink, 10, 120f, pixelTexture)
        {
        }

        public override void Update(GameTime gameTime, Vector2 playerPosition)
        {
            // move towards player
            Vector2 direction = playerPosition - Position;
            if (direction.LengthSquared() > 0.01f)
            {
                direction.Normalize();
                Velocity = direction * _speed;
            }
            
            base.Update(gameTime, playerPosition);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2[] vertices = {
                Position + new Vector2(-Radius, -Radius),
                Position + new Vector2(Radius, -Radius),
                Position + new Vector2(Radius, Radius),
                Position + new Vector2(-Radius, Radius)
            };
            
            DrawPolygon(spriteBatch, vertices, Color, 2.5f);
        }
    }

    // blue diamond
    public class BlueDiamond : Enemy
    {
        private Vector2 _direction;

        public BlueDiamond(Vector2 position, Texture2D pixelTexture) 
            : base(position, 20f, Color.CornflowerBlue, 20, 180f, pixelTexture)
        {
            Random rand = new Random();
            float angle = (float)(rand.NextDouble() * MathHelper.TwoPi);
            _direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        public override void Update(GameTime gameTime, Vector2 playerPosition)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            Velocity = _direction * _speed;
            Rotation += 2f * deltaTime;
            
            // update position first
            Position += Velocity * deltaTime;
            
            // boundary collision with proper margins
            float boundaryMargin = StageMargin + Radius + 10f;
            
            // check and handle boundary collisions with proper positioning
            if (Position.X <= boundaryMargin)
            {
                Position = new Vector2(boundaryMargin, Position.Y);
                _direction.X = Math.Abs(_direction.X);
            }
            else if (Position.X >= GeometryWarsGame.ScreenWidth - boundaryMargin)
            {
                Position = new Vector2(GeometryWarsGame.ScreenWidth - boundaryMargin, Position.Y);
                _direction.X = -Math.Abs(_direction.X); // ensure moving left
            }
            
            if (Position.Y <= boundaryMargin)
            {
                Position = new Vector2(Position.X, boundaryMargin);
                _direction.Y = Math.Abs(_direction.Y);
            }
            else if (Position.Y >= GeometryWarsGame.ScreenHeight - boundaryMargin)
            {
                Position = new Vector2(Position.X, GeometryWarsGame.ScreenHeight - boundaryMargin);
                _direction.Y = -Math.Abs(_direction.Y); // ensure moving up
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2[] vertices = {
                new Vector2(0, -Radius),
                new Vector2(Radius, 0),
                new Vector2(0, Radius),
                new Vector2(-Radius, 0)
            };
            
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Vector2.Transform(vertices[i], Matrix.CreateRotationZ(Rotation));
                vertices[i] += Position;
            }
            
            DrawPolygon(spriteBatch, vertices, Color, 2.5f);
        }
    }

    // green circle
    public class GreenCircle : Enemy
    {
        public GreenCircle(Vector2 position, Texture2D pixelTexture) 
            : base(position, 15f, Color.LimeGreen, 5, 90f, pixelTexture)
        {
        }

        public override void Update(GameTime gameTime, Vector2 playerPosition)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // move towards player
            Vector2 direction = playerPosition - Position;
            if (direction.LengthSquared() > 0.01f)
            {
                direction.Normalize();
                Velocity = direction * _speed;
            }
            
            // update position
            Position += Velocity * deltaTime;
            
            // wrap inner stage boundaries
            int stageLeft = StageMargin;
            int stageRight = GeometryWarsGame.ScreenWidth - StageMargin;
            int stageTop = StageMargin;
            int stageBottom = GeometryWarsGame.ScreenHeight - StageMargin;
            
            if (Position.X < stageLeft) Position = new Vector2(stageRight, Position.Y);
            if (Position.X > stageRight) Position = new Vector2(stageLeft, Position.Y);
            if (Position.Y < stageTop) Position = new Vector2(Position.X, stageBottom);
            if (Position.Y > stageBottom) Position = new Vector2(Position.X, stageTop);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            DrawCircleWithFlash(spriteBatch, Position, Radius, Color, 2.5f);
        }
    }

    // orange triangle - aggressive when close
    public class OrangeTriangle : Enemy
    {
        private bool _isAggressive = false;

        public OrangeTriangle(Vector2 position, Texture2D pixelTexture) 
            : base(position, 24f, Color.Orange, 50, 150f, pixelTexture)
        {
        }

        public override void Update(GameTime gameTime, Vector2 playerPosition)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float distance = Vector2.Distance(Position, playerPosition);
            
            _isAggressive = distance < 250f;
            float currentSpeed = _isAggressive ? _speed * 2f : _speed;
            
            Vector2 direction = playerPosition - Position;
            if (direction.LengthSquared() > 0.01f)
            {
                direction.Normalize();
                Velocity = direction * currentSpeed;
                Rotation = (float)Math.Atan2(direction.Y, direction.X);
            }
            
            base.Update(gameTime, playerPosition);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2[] vertices = {
                new Vector2(Radius, 0),
                new Vector2(-Radius/2, -Radius),
                new Vector2(-Radius/2, Radius)
            };
            
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Vector2.Transform(vertices[i], Matrix.CreateRotationZ(Rotation));
                vertices[i] += Position;
            }
            
            Color drawColor = _isAggressive ? Color.Red : Color;
            DrawPolygon(spriteBatch, vertices, drawColor, 2.5f);
        }
    }
}