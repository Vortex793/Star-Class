using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using System.Runtime.CompilerServices;

namespace Star_Class
{
    public class Star
    {

        private Rectangle _location;
        private Vector2 _speed;
        private Texture2D _texture;
        private Random _generator;

        public Star(Texture2D texture, Rectangle location, Vector2 speed)
        {
            _location = location;
            _speed = speed;
            _texture = texture;
            _generator = new Random();
        }


        public void Update(Rectangle window)
        {
            _location.Offset(_speed);
                        if (_location.Right < 0)
            {
                _location.X = window.Width;
                _location.Y = _generator.Next(window.Height);
            }
        }
        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
        }


        public int Y
        {
            get { return _location.Y; }
            set { _location.Y = value; }
        }


        public void Draw(SpriteBatch spriteBatch)
        {
           
            spriteBatch.Draw(_texture, _location, Color.White);

            
        }
    }
}
