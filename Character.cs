using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject3
{
    public enum Direction
    {
        Left = 0,
        Right = 1
    }

    public class Character
    {
        public Game game;
        public Vector2 Position;
        public Direction CurrentDirection;
        public bool IsRunning;
        public bool onGround = true;
        public bool IsInPortal = false;

        private Rectangle ground = new Rectangle(0, 850, 18000, 150);

        private Texture2D currentTexture;
        private Texture2D idle;
        private Texture2D run;
        private Texture2D jump;

        private const float speed = 10f;
        private const float gravity = 2300f;
        private const float jumpPower = 1000f;
        private Vector2 velocity;

        private int totalFrames;
        private double animationTimer;
        private int animationFrame;

        private float portalRotation = 0f;
        private float portalScale = 1f;
        private float portalSpeed = 300f;
        private Vector2 portalPosition;

        public Character(Game game, Texture2D idle, Texture2D run, Texture2D jump)
        {
            this.game = game;
            this.idle = idle;
            this.run = run;
            this.jump = jump;

            this.Position = new Vector2(850, 725);
            this.CurrentDirection = Direction.Right; 
            this.IsRunning = false;

            totalFrames = 8;
            animationFrame = 1;
        }

        public Rectangle GetBoundingBox()
        {
            return new Rectangle((int)Position.X, (int)Position.Y, 128, 128);
        }

        public void UpdatePosition(GameTime gameTime)
        {
            Vector2 newPos = Position + (velocity * (float)gameTime.ElapsedGameTime.TotalSeconds);

            Rectangle newRect = new Rectangle((int)Position.X, (int)newPos.Y, 32, 130);
            if(newRect.Intersects(ground))
            { 
                if(velocity.Y > 0)
                {
                    newPos.Y = ground.Top - 130;
                    onGround = true;
                    velocity.Y = 0;
                }
                
            }
            Position = newPos;
        }

        public void UpdateVelocity(GameTime gameTime)
        {
            KeyboardState keyState = Keyboard.GetState();

            IsRunning = keyState.IsKeyDown(Keys.Left) || keyState.IsKeyDown(Keys.Right) || keyState.IsKeyDown(Keys.A) || keyState.IsKeyDown(Keys.D);

            if (keyState.IsKeyDown(Keys.Left) || keyState.IsKeyDown(Keys.A))
            {
                CurrentDirection = Direction.Left;
                Position.X -= speed;
                if(keyState.IsKeyDown(Keys.LeftShift))
                {
                    Position.X -= (speed - 4);
                }
            }
            else if (keyState.IsKeyDown(Keys.Right) || keyState.IsKeyDown(Keys.D))
            {
                CurrentDirection = Direction.Right;
                Position.X += speed;
                if (keyState.IsKeyDown(Keys.LeftShift))
                {
                    Position.X += (speed - 4);
                }
            }

            if (onGround == false)
            {
                velocity.Y += gravity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            if (keyState.IsKeyDown(Keys.Space) && onGround)
            {
                velocity.Y = -jumpPower;
                onGround = false;
            }

            if (Position.X < 0)
            {
                Position.X = 0;
            }
            if (Position.X > ground.Width - 70)
            {
                Position.X = ground.Width - 70;
            }
        }

        public void StartPortal(Vector2 position)
        {
            IsInPortal = true;
            portalPosition = position;
            portalRotation = 0f;
            portalScale = 1f;
            velocity = new Vector2(0, 0);
        }

        public void UpdatePortal(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 toTarget = portalPosition - Position;
            if (toTarget.Length() > 3f)
            {
                toTarget.Normalize();
                Position += toTarget * portalSpeed * dt;
            }

            portalRotation += 3f * dt;
            portalScale -= 0.2f * dt;
            if (portalScale < 0.1f)
            {
                portalScale = 0f;
            }
        }

        public void Update(GameTime gameTime)
        {
            if(IsInPortal == true)
            {
                UpdatePortal(gameTime);
            }
            else
            {
                UpdateVelocity(gameTime);
                UpdatePosition(gameTime);
                Position += velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
        }

        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            if (IsInPortal == false)
            {
                animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

                if (animationTimer > 0.1)
                {
                    animationFrame++;
                    if (animationFrame > totalFrames) animationFrame = 1;
                    animationTimer -= 0.1;
                }

                if (onGround == false)
                {
                    currentTexture = jump;
                }
                else
                {
                    if (IsRunning)
                    {
                        currentTexture = run;
                    }
                    else
                    {
                        currentTexture = idle;
                    }
                }
            }
            else
            {
                currentTexture = idle;
                animationFrame = 1;
            }

            Rectangle source = new Rectangle((animationFrame - 1) * 32, (int)CurrentDirection * 32, 32, 32);

            float finalScale;
            float finalRotation;
            if (IsInPortal == true)
            {
                finalScale = portalScale * 4f;
                finalRotation = portalRotation;
            }
            else
            {
                finalScale = 4f;
                finalRotation = 0;
            }

            spriteBatch.Draw(currentTexture, Position, source, Color.White, finalRotation, new Vector2(0, 0), finalScale, SpriteEffects.None, 0f);
        }
    }
}
