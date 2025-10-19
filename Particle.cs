using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameProject3
{
    public class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Rotation;
        public float RotationSpeed;
        public float Scale;
        public float Lifetime;
        public Color Color;
        public float Alpha;

        public Particle(Vector2 position, Vector2 velocity, float rotationSpeed, float scale, float lifetime, Color color)
        {
            Position = position;
            Velocity = velocity;
            Rotation = 0f;
            RotationSpeed = rotationSpeed;
            Scale = scale;
            Lifetime = lifetime;
            Color = color;
            Alpha = 1f;
        }

        public void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Velocity * dt;
            Rotation += RotationSpeed * dt;
            Lifetime -= dt;

            Alpha = MathHelper.Clamp(Lifetime / 1.5f, 0f, 1f);
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            spriteBatch.Draw(texture, Position, null, Color * Alpha, Rotation, new Vector2(texture.Width / 2, texture.Height / 2), Scale, SpriteEffects.None, 0f);
        }

        public bool IsDead => Lifetime <= 0f;
    }
}
