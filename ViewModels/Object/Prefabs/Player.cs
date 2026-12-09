using GAMENGINE.ViewModels.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.OpenGL.Controls;
using R3;
using GAMENGINE.ViewModels.Graphics;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Microsoft.VisualBasic.FileIO;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.MathModel;
using Silk.NET.DXGI;
using GAMENGINE.ViewModels.Manager;

namespace GAMENGINE.ViewModels.Object.Prefabs
{


    public class Player : GameObject
    {
        public float Health { get => health; set; }
        public float Speed { get => speed; set => speed = value; }

        private float health = 100;
        private float speed = 15;

        public Player(GL gl) : base(gl)
        {
            TypeCollision = new Sphere(new Point(Position.X + 25f, Position.Y + 50f,0),3f);
        }

        public void Damage(float damage) 
        {
            health -= damage;
            System.Diagnostics.Debug.WriteLine(health);
            //PlayerDestroy();
        }

        public void PlayerDestroy() 
        {
            if (health <= 0) base.Dispose();
        }


        public void Move(PhysicalKey input, float dt) 
        {

            var dir = input switch
            {
                PhysicalKey.W => new Vector2D<float>(0, -1),
                PhysicalKey.A => new Vector2D<float>(-1,0),
                PhysicalKey.S => new Vector2D<float>(0,1),
                PhysicalKey.D => new Vector2D<float>(1,0),
                _ => new Vector2D<float>(0,0)
            };
            Position += dir * speed * dt;
            if (TypeCollision is Sphere Collision) 
            {
                Collision.c.x = Position.X;
                Collision.c.y = Position.Y;
                TypeCollision = Collision;
            }   
        }

    }
}
