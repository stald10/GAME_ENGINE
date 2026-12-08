using GAMENGINE.Models.Interface.Phys;
using GAMENGINE.Models.Interface.Math;
using GAMENGINE.Models.MathModel;
using GAMENGINE.ViewModels.Graphics;
using Silk.NET.OpenGL;
using Silk.NET.Maths;
using GAMENGINE.Models.PhysModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;

namespace GAMENGINE.ViewModels.Object
{
    public class GameObject : IDisposable
    {

        public Vector2D<float> Position    { get; set; }
        public Vector2D<float> Size        { get; set; }
        public Vector2D<float> Velocity    { get; set; }
        public Vector3D<float> Color       { get; set; }
        public float Rotation { get; set; }
        public bool IsSolid { get; set; }
        public bool IsDestroy { get; set; }
        public ICollider TypeCollision { get; set; }
        public Texture2D Sprite { get; set; }
        public GameObject(GL _gl) 
        {
            Position        = new Vector2D<float>();   
            Size            = new Vector2D<float>(1,1);
            Velocity        = new Vector2D<float>();
            Color           = new Vector3D<float>(1,1,1);
            Rotation        = 0;
            IsSolid         = false;
            IsDestroy       = false;
            TypeCollision   = null;
            Sprite = new(_gl);
        }
        public GameObject(
            Vector2D<float>     _position,
            Vector2D<float>     _size,
            Vector2D<float>     _velocity,
            Vector3D<float>     _color,
            float               _rotation,
            Texture2D           _sprite,
            bool                _isSolid,
            bool                _isDestroy,
            ICollider           _collision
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

        public void Dispose()
        {
            Sprite.Dispose();
            Position = new(0,0);
            Size = new(0, 0);
            Velocity = new(0, 0);
            Color = new(0, 0, 0);
            Rotation = 0;
            IsSolid = false;
            IsDestroy = false;
            TypeCollision = null;
        }
    }
}
