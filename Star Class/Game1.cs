using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Star_Class
{
    public class Game1 : Game
    {
        //CURTIS APFELBECK
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        Rectangle window;

        Rectangle shipRect;

        Texture2D shipTexture;
        Texture2D starTexture;
        Star star1;
        List<Star> stars;
        Random generator;

        int shipSpeed = 5;

        SpriteFont font;
        
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            shipRect = new Rectangle(50, 250, 150, 40);
            generator = new Random();
            base.Initialize();

            stars = new List<Star>();
            for (int i = 0; i < 150; i++)
            {
                int x, y;
                x = generator.Next(window.Width);
                y = generator.Next(window.Height);
                Rectangle star = new Rectangle(x, y, 3, 3);
                stars.Add(new Star(starTexture, star, new Vector2(-2, 0)));
            }
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            shipTexture = Content.Load<Texture2D>("enterprise");
            starTexture = Content.Load<Texture2D>("circle");
            star1 = new Star(starTexture, new Rectangle(100, 100, 2, 2), new Vector2(-2, 0));
            font = Content.Load<SpriteFont>("font");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            KeyboardState keyboardState = Keyboard.GetState();

            // TODO: Add your update logic here
            star1.Update(window);
            foreach (Star star in stars)
                star.Update(window);

            if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(Keys.W))
                shipRect.Y -= shipSpeed;

            if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(Keys.S))
                shipRect.Y += shipSpeed;

            shipRect.Y = MathHelper.Clamp(shipRect.Y, 0, window.Height - shipRect.Height);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();
            star1.Draw(_spriteBatch);
            foreach (var star in stars)
                star.Draw(_spriteBatch);
            _spriteBatch.Draw(shipTexture, shipRect, Color.White);
            _spriteBatch.DrawString(font, "Press Up and Down to Move", new Vector2(10, 10), Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
