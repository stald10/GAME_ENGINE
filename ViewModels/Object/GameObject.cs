using GAMENGINE.Models.Interface.Phys;
using GAMENGINE.Models.Interface.Math;
using GAMENGINE.Models.MathModel;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.Models.PhysModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object
{
    public class GameObject
    {
        public Vector2 Position    { get; set; }
        public Vector2 Size        { get; set; }
        public Vector2 Velocity    { get; set; }
        public Vector3 Color       { get; set; }
        public float Rotation { get; set; }
        public bool IsSolid { get; set; }
        public bool IsDestroy { get; set; }
        ICollider TypeCollision { get; set; }
        Texture2D Sprite;
        public GameObject() 
        {
            Position        = new Vector2();   
            Size            = new Vector2(1,1);
            Velocity        = new Vector2();
            Color           = new Vector3(1,1,1);
            Rotation        = 0;
            IsSolid         = false;
            IsDestroy       = false;
            TypeCollision   = null;
            //Sprite = new();
        }
        public GameObject(
            Vector2     _position,
            Vector2     _size,
            Vector2     _velocity,
            Vector3     _color,
            float       _rotation,
            Texture2D   _sprite,
            bool        _isSolid,
            bool        _isDestroy,
            ICollider  _collision
            ) 
        {
            Position        = _position;
            Size            = _size;
            Velocity        = _velocity;
            Color           = _color;
            Rotation        = _rotation;
            IsSolid         = _isSolid;
            IsDestroy       = _isDestroy;
            Sprite          = _sprite;
            TypeCollision   = _collision;
        }

        public void Draw(SpriteRender renderer) => renderer.DrawSprite(Sprite,Position,Size,Rotation,Color);

    }
}
