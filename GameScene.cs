using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject3
{
    public class GameScene
    {
        private Texture2D backgroundTexture;

        private Texture2D groundTexture;
        private Character player;

        private List<Coin> coins = new List<Coin>();
        private Texture2D coinTexture;

        private Texture2D openingPortalTexture;
        private Texture2D unlockedPortalTexture;
        private Portal portal;

        private Texture2D particleTexture;

        private SpriteFont spriteFont;

        private Camera camera;

        private bool isEnding = false;

        public void LoadContent(Game game, ContentManager content)
        {
            spriteFont = content.Load<SpriteFont>("bangers");

            groundTexture = content.Load<Texture2D>("GameScene/ground");

            Texture2D idle = content.Load<Texture2D>("GameScene/idle");
            Texture2D run = content.Load<Texture2D>("GameScene/run");
            Texture2D jump = content.Load<Texture2D>("GameScene/jump");

            coinTexture = content.Load<Texture2D>("GameScene/coin");

            openingPortalTexture = content.Load<Texture2D>("GameScene/portalOpening");
            unlockedPortalTexture = content.Load<Texture2D>("GameScene/portalUnlocked");

            portal = new Portal(openingPortalTexture, unlockedPortalTexture, new Vector2(17150, 125));

            particleTexture = content.Load<Texture2D>("GameScene/star");
            portal.LoadParticleTexture(particleTexture);

            camera = new Camera
            {
                LevelWidth = 18000,
                LevelHeight = 1000
            };

            player = new Character(game, idle, run, jump);

            backgroundTexture = CreateGradient(game.GraphicsDevice, Color.Yellow, Color.DarkOrange);

            Random r = new Random();
            for(int i=0; i<9; i++)
            {
                int x = r.Next(1275, 1326) + i * 1750;
                int y = r.Next(325, 701);
                coins.Add(new Coin(coinTexture, new Vector2(x, y)));
            }
            coins.Add(new Coin(coinTexture, new Vector2(16950, r.Next(325, 701))));
        }

        private Texture2D CreateGradient(GraphicsDevice graphics, Color top, Color bottom)
        {
            Texture2D texture = new Texture2D(graphics, 1, 2);

            Color[] data = new Color[2];
            data[0] = top;
            data[1] = bottom;

            texture.SetData(data);
            return texture;
        }

        public void Update(GameTime gameTime)
        {
            Rectangle playerBounds = player.GetBoundingBox();
            
            if(isEnding == false)
            {
                player.Update(gameTime);

                foreach (Coin c in coins)
                {
                    c.Update(gameTime, playerBounds);
                }

                int coinsCollected = coins.Count(c => c.Collected);
                int totalCoins = coins.Count;
                portal.Update(gameTime, playerBounds, coinsCollected, totalCoins, player);

                if(portal.PlayerEntered(playerBounds) == true)
                {
                    isEnding = true;
                    camera.Shake(1f, 15f);
                }

                camera.Target = player.Position + new Vector2(192, 192);
                camera.Zoom = MathHelper.Lerp(camera.Zoom, 1.1f, 0.05f);
            }
            else
            {
                portal.Update(gameTime, playerBounds, 10, 10, player);
                player.Update(gameTime);
                camera.Target = portal.Position + new Vector2(360, 360);
                camera.Zoom = MathHelper.Lerp(camera.Zoom, 2.0f, 0.05f);
            }

            camera.Update(gameTime);
        }

        public void Draw(GameTime gameTime, SpriteBatch spriteBatch, GraphicsDevice graphics)
        {
            graphics.Clear(Color.Black);

            spriteBatch.Begin();
            spriteBatch.Draw(backgroundTexture, graphics.Viewport.Bounds, Color.White);
            spriteBatch.End();

            spriteBatch.Begin(transformMatrix: camera.GetViewMatrix());
            for (int i = 0; i < 10; i++)
            {
                spriteBatch.Draw(groundTexture, new Vector2(i * groundTexture.Width, 800), Color.White);
            }

            foreach (Coin c in coins)
            {
                c.Draw(spriteBatch);
            }

            portal.Draw(spriteBatch, (float)gameTime.TotalGameTime.TotalSeconds);

            player.Draw(gameTime, spriteBatch);

            spriteBatch.End();

            spriteBatch.Begin();
            int collected = coins.Count(c => c.Collected);
            spriteBatch.DrawString(spriteFont, $"Coins Collected   {collected} / 10", new Vector2(20, 20), Color.Black);
            spriteBatch.End();
        }
    }
}
