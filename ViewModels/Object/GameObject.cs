using GAMENGINE.Models.Math;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.MathModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object
{
    public class GameObject
    {
        IVector Position    { get; set; }
        IVector Size        { get; set; }
        IVector Velocity    { get; set; }
        IVector Color       { get; set; }

        float Rotation { get; set; }
        bool IsSolid { get; set; }
        bool IsDestroy { get; set; }

        Texture2D Sprite;

        public GameObject() 
        {
            Position    = new Vector2();   
            Size        = new Vector2(1,1);
            Velocity    = new Vector2();
            Color       = new Vector3(1,1,1);
            Rotation    = 0;
            IsSolid     = false;
            IsDestroy   = false;
            //Sprite = new();
        }
        public GameObject(
            IVector     _position,
            IVector     _size,
            IVector     _velocity,
            IVector     _color,
            float       _rotation,
            bool        _isSolid,
            bool        _isDestroy,
            Texture2D   _sprite
            ) 
        {
            Position    = _position;
            Size        = _size;
            Velocity    = _velocity;
            Color       = _color;
            Rotation    = _rotation;
            IsSolid     = _isSolid;
            IsDestroy   = _isDestroy;
            Sprite      = _sprite;
        }

        public void Draw(SpriteRender renderer) => renderer.DrawSprite(Sprite,Position,Size,Rotation,Color);

    }
}
