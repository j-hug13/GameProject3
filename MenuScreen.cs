using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace GameProject3
{
    public class MenuScreen
    {
        private Texture2D backgroundTexture;
        private SpriteFont spriteFont;
        private Texture2D head;
        private Texture2D pupil1;
        private Texture2D pupil2;
        private Texture2D titleBanner;
        private Texture2D startButton;
        private Texture2D settingsButton;
        private Texture2D quitButton;

        private Vector2 eyePosition1 = new Vector2(797, 910);
        private Vector2 eyePosition2 = new Vector2(956, 910);
        private Vector2 leftPupil;
        private Vector2 rightPupil;
        private float pupilMaxDistance = 18f;

        private MouseState currentMouse;
        private MouseState previousMouse;

        private Rectangle startButtonBounds;
        private Rectangle settingsButtonBounds;
        private Rectangle quitButtonBounds;

        /// <summary>
        /// Loads all content required for the menu screen.
        /// </summary>
        public void LoadContent(ContentManager content)
        {
            backgroundTexture = content.Load<Texture2D>("MenuScreen/menuBackground");
            head = content.Load<Texture2D>("MenuScreen/head");
            pupil1 = content.Load<Texture2D>("MenuScreen/pupil");
            pupil2 = content.Load<Texture2D>("MenuScreen/pupil");

            titleBanner = content.Load<Texture2D>("MenuScreen/titleBaner");
            startButton = content.Load<Texture2D>("MenuScreen/button");
            startButtonBounds = new Rectangle(300, 425, startButton.Width, startButton.Height);
            settingsButton = content.Load<Texture2D>("MenuScreen/button");
            settingsButtonBounds = new Rectangle(737, 425, settingsButton.Width, settingsButton.Height);
            quitButton = content.Load<Texture2D>("MenuScreen/button");
            quitButtonBounds = new Rectangle(1175, 425, quitButton.Width, quitButton.Height);

            spriteFont = content.Load<SpriteFont>("bangers");
        }

        /// <summary>
        /// Updates menu logic. Returns true if player presses Enter to start the game.
        /// </summary>
        public GameState? Update(GameTime gameTime)
        {
            previousMouse = currentMouse;
            currentMouse = Mouse.GetState();
            Vector2 mousePosition = new Vector2(currentMouse.X, currentMouse.Y);

            Vector2 direction1 = mousePosition - eyePosition1;
            if (direction1 != Vector2.Zero)
            {
                direction1.Normalize();
            }
            leftPupil = direction1 * pupilMaxDistance;

            Vector2 direction2 = mousePosition - eyePosition2;
            if (direction2 != Vector2.Zero)
            {
                direction2.Normalize();
            }
            rightPupil = direction2 * pupilMaxDistance;

            if(currentMouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released && quitButtonBounds.Contains(currentMouse.Position))
            {
                return GameState.Quit;
            }
            if (currentMouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released && startButtonBounds.Contains(currentMouse.Position)) 
            {
                return GameState.Playing;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Draws the menu screen.
        /// </summary>
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch, GraphicsDevice graphics)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(backgroundTexture, graphics.Viewport.Bounds, Color.White);
            spriteBatch.Draw(head, new Vector2(650, 40), Color.White);

            spriteBatch.Draw(pupil1, eyePosition1 + leftPupil, Color.Black);
            spriteBatch.Draw(pupil2, eyePosition2 + rightPupil, Color.Black);

            spriteBatch.Draw(titleBanner, new Vector2(450, 50), Color.White);
            spriteBatch.Draw(startButton, new Vector2(300, 425), Color.White);
            spriteBatch.Draw(settingsButton, new Vector2(737, 425), Color.White);
            spriteBatch.Draw(quitButton, new Vector2(1175, 425), Color.White);

            Color startButtonColor;
            if (startButtonBounds.Contains(currentMouse.Position))
            {
                startButtonColor = Color.Gold;
            }
            else
            {
                startButtonColor = Color.LightGreen;
            }
            spriteBatch.DrawString(spriteFont, "Start", new Vector2(390, 460), startButtonColor);

            Color settingsButtonColor;
            if (settingsButtonBounds.Contains(currentMouse.Position))
            {
                settingsButtonColor = Color.Gold;
            }
            else
            {
                settingsButtonColor = Color.LightGreen;
            }
            spriteBatch.DrawString(spriteFont, "Settings", new Vector2(797, 460), settingsButtonColor);

            Color quitButtonColor;
            if (quitButtonBounds.Contains(currentMouse.Position))
            {
                quitButtonColor = Color.Gold;
            }
            else
            {
                quitButtonColor = Color.LightGreen;
            }
            spriteBatch.DrawString(spriteFont, "Quit", new Vector2(1285, 460), quitButtonColor);

            spriteBatch.End();
        }
    }
}
