using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameProject3
{
    public enum GameState
    {
        Menu,
        Playing,
        Settings,
        Quit
    }

    public class MainController : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private GameState currentState = GameState.Menu;

        private MenuScreen menuScreen;
        private GameScene gameScene;

        public static int ScreenWidth = 1800;
        public static int ScreenHeight = 1000;

        public MainController()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            graphics.GraphicsProfile = GraphicsProfile.HiDef;
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = ScreenWidth;
            graphics.PreferredBackBufferHeight = ScreenHeight;
            graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            menuScreen = new MenuScreen();
            menuScreen.LoadContent(Content);

            gameScene = new GameScene();
            gameScene.LoadContent(this, Content);
        }

        protected override void Update(GameTime gameTime)
        {
            switch (currentState)
            {
                case GameState.Menu:
                    GameState? state = menuScreen.Update(gameTime);
                    if (state != null)
                        currentState = state.Value;
                    break;

                case GameState.Playing:
                    gameScene.Update(gameTime);
                    break;

                case GameState.Quit:
                    Exit();
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            switch (currentState)
            {
                case GameState.Menu:
                    menuScreen.Draw(gameTime, spriteBatch, GraphicsDevice);
                    break;

                case GameState.Playing:
                    gameScene.Draw(gameTime, spriteBatch, GraphicsDevice);
                    break;
            }

            base.Draw(gameTime);
        }
    }
}
