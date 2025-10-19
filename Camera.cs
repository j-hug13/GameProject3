using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace GameProject3
{
    public class Camera
    {
        public Vector2 Position = Vector2.Zero;
        public Vector2 Target { get; set; } = Vector2.Zero;

        public float Zoom { get; set; } = 1f;
        public Vector2 ShakeOffset { get; private set; } = Vector2.Zero;

        public int LevelWidth { get; set; } = 18000;
        public int LevelHeight { get; set; } = 1000;

        private float shakeTime = 0f;
        private float shakeMagnitude = 0f;

        public void Update(GameTime gameTime)
        {
            // Smoothly follow target
            Vector2 toTarget = Target - Position;
            Position += toTarget * 0.1f; // smoothing factor

            // Apply screen shake
            if (shakeTime > 0)
            {
                shakeTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                float shakeX = (float)(Random.Shared.NextDouble() * 2 - 1) * shakeMagnitude;
                float shakeY = (float)(Random.Shared.NextDouble() * 2 - 1) * shakeMagnitude;
                ShakeOffset = new Vector2(shakeX, shakeY);
            }
            else
            {
                ShakeOffset = Vector2.Zero;
            }

            // Clamp camera to level bounds
            float viewportHalfWidth = MainController.ScreenWidth / (2f * Zoom);
            float viewportHalfHeight = MainController.ScreenHeight / (2f * Zoom);

            Position.X = MathHelper.Clamp(Position.X, viewportHalfWidth, LevelWidth - viewportHalfWidth);
            Position.Y = MathHelper.Clamp(Position.Y, viewportHalfHeight, LevelHeight - viewportHalfHeight);
        }

        public Matrix GetViewMatrix()
        {
            return Matrix.CreateTranslation(new Vector3 (-Position + ShakeOffset, 0f)) * Matrix.CreateScale(Zoom, Zoom, 1f) * Matrix.CreateTranslation(MainController.ScreenWidth / 2f, MainController.ScreenHeight / 2f, 0f);
        }

        public void Shake(float duration, float magnitude)
        {
            shakeTime = duration;
            shakeMagnitude = magnitude;
        }
    }
}
