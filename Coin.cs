using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject3
{
    public class Coin
    {
        public Vector2 Position;
        private Texture2D Texture;

        private int totalFrames;
        private double animationTimer;
        private int animationFrame;

        public bool Collected = false;
        private Rectangle boundingBox;

        public Coin(Texture2D texture, Vector2 position)
        {
            this.Texture = texture;
            this.Position = position;

            totalFrames = 8;
            animationFrame = 1;
            animationTimer = 0f;

            boundingBox = new Rectangle((int)position.X, (int)position.Y, 48, 48);
        }

        public void Update(GameTime gameTime, Rectangle playerBounds)
        {
            if (Collected)
            {
                return;
            }

            animationTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if (animationTimer > 0.1)
            {
                animationFrame++;
                if (animationFrame > totalFrames)
                {
                    animationFrame = 1;
                }
                animationTimer -= 0.1;
            }

            boundingBox.X = (int)Position.X;
            boundingBox.Y = (int)Position.Y;

            if (boundingBox.Intersects(playerBounds))
            {
                Collected = true;
                // You can add sound effects or increment score here
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (Collected)
            {
                return;
            }

            Rectangle sourceRect = new Rectangle((animationFrame - 1) * 16, 0, 16, 16);

            spriteBatch.Draw(Texture, Position, sourceRect, Color.White, 0, new Vector2(0, 0), 3f, SpriteEffects.None, 0);
        }
    }
}
