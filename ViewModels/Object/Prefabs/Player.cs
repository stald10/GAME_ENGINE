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
        private int _damageTimer = 0;

        private bool _damage = false;

        public Player(GL gl) : base(gl)
        {
            TypeCollision = new Sphere(new Point(Position.X + 25f, Position.Y + 50f,0),3f);
        }

        public void Damage(float damage) 
        {
            health -= damage;
            System.Diagnostics.Debug.WriteLine(health);
            _damage = true;
            Color = new Vector3D<float>(1.0f, 0.0f, 0.0f);
            //PlayerDestroy();
        }

        public void PlayerDestroy() 
        {
            if (health <= 0) base.Dispose();
        }

        public void Update() 
        {
            if (_damage)
            {
                _damageTimer++;
                if (_damageTimer >= 50)
                {
                    Color = new Vector3D<float>(1.0f, 1.0f, 1.0f);
                    _damage = false;
                    _damageTimer = 0;
                }
            }
        }

        public void Move(PhysicalKey input, bool shift ,float dt) 
        {

            var dir = input switch
            {
                PhysicalKey.W => new Vector2D<float>(0, -1),
                PhysicalKey.A => new Vector2D<float>(-1, 0),
                PhysicalKey.S => new Vector2D<float>(0, 1),
                PhysicalKey.D => new Vector2D<float>(1, 0),
                _ => new Vector2D<float>(0,0)
            };

            if (dir.LengthSquared > 0)
            {
                dir = Vector2D.Normalize(dir);
            }

            float curSpeed = shift ? (speed / 4.0f) : speed;

            System.Diagnostics.Debug.WriteLine(curSpeed);

            Position += dir * curSpeed * dt ;

            if (TypeCollision is Sphere Collision) 
            {
                Collision.c.x = Position.X + Size.X / 2;
                Collision.c.y = Position.Y + Size.Y /2;
                TypeCollision = Collision;
            }   
        }

    }
}
