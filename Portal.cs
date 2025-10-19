using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.Direct2D1.Effects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject3
{
    public class Portal
    {
        public Vector2 Position;
        private Texture2D OpeningTexture;
        private Texture2D UnlockedTexture;

        private int totalOpeningFrames;
        private int totalUnlockedFrames;
        private double animationTimer;
        private int animationFrame;

        public bool IsUnlocked= false;
        public bool IsOpening = false;

        private List<Particle> particles = new List<Particle>();
        private Texture2D particleTexture;
        private Random r = new Random();
        private double particleTimer = 0;
        private const int maxParticles = 200;

        private Rectangle boundingBox;

        public Rectangle BoundingBox;

        public void LoadParticleTexture(Texture2D particle)
        {
            particleTexture = particle;
        }

        private void SpawnParticle()
        {
            Vector2 basePos = Position + new Vector2(310, 700);

            float offsetX = (float)(r.NextDouble() - 0.2) * 160f;

            Vector2 spawnPos = basePos + new Vector2(offsetX, 0);

            Vector2 velocity = new Vector2((float)(r.NextDouble() - 0.5) * 20f, -r.Next(30, 70));

            float rotationSpeed = (float)(r.NextDouble() - 0.5f) * 2f;
            float scale = (float)(r.NextDouble() * 0.4f + 0.1f);
            float lifetime = 8f;

            Color color = Color.WhiteSmoke;

            particles.Add(new Particle(spawnPos, velocity, rotationSpeed, scale, lifetime, color));
        }

        public Portal(Texture2D openingTexture, Texture2D unlockedTexture, Vector2 position)
        {
            this.OpeningTexture = openingTexture;
            this.UnlockedTexture = unlockedTexture;
            this.Position = position;

            totalOpeningFrames = 8;
            totalUnlockedFrames = 4;
            animationFrame = 1;
            animationTimer = 0f;

            boundingBox = new Rectangle((int)position.X + 240, (int)position.Y + 200, 240, 480);
            BoundingBox = boundingBox;
        }

        public void Update(GameTime gameTime, Rectangle playerBounds, int coinsCollected, int totalCoins, Character player)
        {
            if (IsOpening == false && coinsCollected >= totalCoins)
            {
                IsUnlocked = true;
            }

            if (IsUnlocked == true)
            {
                animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

                if (IsOpening == false && animationTimer > 0.25)
                {
                    animationFrame++;
                    animationTimer -= 0.25;
                    if (animationFrame >= totalOpeningFrames)
                    {
                        animationFrame = 1;
                        IsOpening = true;
                    }
                }
                if (IsOpening == true)
                {
                    animationTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (animationTimer > 0.25)
                    {
                        animationFrame++;
                        if (animationFrame >= totalUnlockedFrames)
                        {
                            animationFrame = 1;
                        }
                        animationTimer -= 0.25;
                    }
                }

                double time = gameTime.ElapsedGameTime.TotalSeconds;
                particleTimer += time;
                if(particleTimer >= 0.3)
                {
                    if(particles.Count < maxParticles)
                    {
                        SpawnParticle();
                    }
                    particleTimer = 0;
                }

                foreach (Particle p in particles)
                {
                    p.Update(gameTime);
                }
                particles.RemoveAll(p => p.IsDead);
            }

            if(IsUnlocked == true && playerBounds.Intersects(boundingBox) && player.IsInPortal == false)
            {
                player.StartPortal(Position + new Vector2(360, 440));
            }
        }

        public void Draw(SpriteBatch spriteBatch, float totalTime)
        {
            Texture2D texture;
            int frameCount;
            if(IsOpening == true)
            {
                texture = UnlockedTexture;
                frameCount = totalUnlockedFrames;
            }
            else
            {
                texture = OpeningTexture;
                frameCount = totalOpeningFrames;
            }

            Rectangle source = new Rectangle(animationFrame * 240 - 240, 0, 240, 240);

            Vector2 origin = new Vector2(120, 120);

            spriteBatch.Draw(texture, Position + origin * 3f, source, Color.White, 0f, origin, 3f, SpriteEffects.None, 0f);

            foreach (Particle p in particles)
            {
                p.Draw(spriteBatch, particleTexture);
            }
        }

        public bool PlayerEntered(Rectangle playerBounds)
        {
            return IsUnlocked && playerBounds.Intersects(boundingBox);
        }
    }
}
