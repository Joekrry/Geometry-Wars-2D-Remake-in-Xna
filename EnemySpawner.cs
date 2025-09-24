using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace GeometryWars3
{
    public class EnemySpawner
    {
        private float _spawnTimer = 0f;
        private float _totalTime = 0f;
        private float _formationTimer = 0f;
        private Random _random;
        private Texture2D _pixelTexture;
        private List<SpawningEnemy> _spawningEnemies;
        
        private float _baseSpawnRate = 2.5f;
        private float _formationSpawnRate = 3f;

        public EnemySpawner(Texture2D pixelTexture)
        {
            _pixelTexture = pixelTexture;
            _random = new Random();
            _spawningEnemies = new List<SpawningEnemy>();
        }

        public List<Enemy> Update(GameTime gameTime)
        {
            var newEnemies = new List<Enemy>();
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            _totalTime += deltaTime;
            _spawnTimer += deltaTime;
            _formationTimer += deltaTime;
            
            for (int i = _spawningEnemies.Count - 1; i >= 0; i--)
            {
                _spawningEnemies[i].Update(deltaTime);
                
                if (_spawningEnemies[i].IsReadyToSpawn)
                {
                    var enemy = _spawningEnemies[i].Enemy;
                    // make enemy vulnerable immediately when spawning animation completes
                    enemy.SetVulnerable();
                    newEnemies.Add(enemy);
                    _spawningEnemies.RemoveAt(i);
                }
            }
            
            // spawn geometric formations
            if (_formationTimer >= _formationSpawnRate)
            {
                _formationTimer = 0f;
                SpawnFormation();
            }
            

            float currentSpawnRate = _baseSpawnRate + (_totalTime * 0.05f);
            currentSpawnRate = Math.Min(currentSpawnRate, 2.5f);
            
            if (_spawnTimer >= 1f / currentSpawnRate && _spawningEnemies.Count < 5)
            {
                _spawnTimer = 0f;
                SpawnSingleEnemy();
            }
            
            return newEnemies;
        }

        public void DrawSpawningAnimations(SpriteBatch spriteBatch)
        {
            foreach (var spawningEnemy in _spawningEnemies)
            {
                spawningEnemy.Draw(spriteBatch, _pixelTexture);
            }
        }

        private void SpawnFormation()
        {
            var formations = new[]
            {
                FormationType.Line,
                FormationType.Circle
            };
            
            var formation = formations[_random.Next(formations.Length)];
            var positions = GetFormationPositions(formation);
            
            for (int i = 0; i < positions.Length; i++)
            {
                var enemy = CreateRandomEnemy(positions[i]);
                var spawningEnemy = new SpawningEnemy(enemy, positions[i], 1.5f);
                

                spawningEnemy.GetType().GetField("SpawnTime", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(spawningEnemy, -i * 0.2f);
                
                _spawningEnemies.Add(spawningEnemy);
            }
        }

        private void SpawnSingleEnemy()
        {
            var position = GetRandomSpawnPositionWithinBarrier();
            var enemy = CreateRandomEnemy(position);
            var spawningEnemy = new SpawningEnemy(enemy, position, 1.2f);
            _spawningEnemies.Add(spawningEnemy);
        }

        private Vector2[] GetFormationPositions(FormationType formation)
        {
            var center = GetRandomFormationCenterWithinBarrier();
            float spacing = 80f;
            
            return formation switch
            {
                FormationType.Line => CreateLineFormation(center, spacing, 4),
                FormationType.Circle => CreateCircleFormation(center, spacing * 0.8f, 5),
                _ => new[] { center }
            };
        }

        private Vector2 GetRandomFormationCenterWithinBarrier()
        {
            int stageMargin = 80;
            int formationMargin = 140;
            
            int minX = stageMargin + formationMargin;
            int maxX = GeometryWarsGame.ScreenWidth - stageMargin - formationMargin;
            int minY = stageMargin + formationMargin;
            int maxY = GeometryWarsGame.ScreenHeight - stageMargin - formationMargin;
            
            return new Vector2(
                _random.Next(minX, maxX),
                _random.Next(minY, maxY));
        }

        private Vector2 GetRandomSpawnPositionWithinBarrier()
        {
            int stageMargin = 80;
            int spawnMargin = 120;
            
            int minX = stageMargin + spawnMargin;
            int maxX = GeometryWarsGame.ScreenWidth - stageMargin - spawnMargin;
            int minY = stageMargin + spawnMargin;
            int maxY = GeometryWarsGame.ScreenHeight - stageMargin - spawnMargin;
            
            return new Vector2(
                _random.Next(minX, maxX),
                _random.Next(minY, maxY));
        }

        private Vector2[] CreateLineFormation(Vector2 center, float spacing, int count)
        {
            var positions = new Vector2[count];
            var random = new Random();
            float angle = (float)(random.NextDouble() * MathHelper.TwoPi);
            
            Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            float startOffset = -(count - 1) * spacing * 0.5f;
            
            for (int i = 0; i < count; i++)
            {
                positions[i] = center + direction * (startOffset + i * spacing);
            }
            
            return positions;
        }

        private Vector2[] CreateCircleFormation(Vector2 center, float radius, int count)
        {
            var positions = new Vector2[count];
            
            for (int i = 0; i < count; i++)
            {
                float angle = (float)i / count * MathHelper.TwoPi;
                positions[i] = center + new Vector2(
                    radius * (float)Math.Cos(angle),
                    radius * (float)Math.Sin(angle)
                );
            }
            
            return positions;
        }

        private Enemy CreateRandomEnemy(Vector2 position)
        {
            return _random.Next(4) switch
            {
                0 => new PinkSquare(position, _pixelTexture),
                1 => new BlueDiamond(position, _pixelTexture),
                2 => new GreenCircle(position, _pixelTexture),
                3 => new OrangeTriangle(position, _pixelTexture),
                _ => new PinkSquare(position, _pixelTexture)
            };
        }
    }

    public enum FormationType
    {
        Line,
        Circle
    }
}