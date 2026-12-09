using GAMENGINE.ViewModels.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.MathModel;
using Silk.NET.OpenGL;
using Silk.NET.Maths;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Enemy : GameObject
    {
        public float Health { get => health; set; }
        private float health = 100f; 

        public Enemy(GL gl) : base(gl) 
        {
            TypeCollision = new Sphere(new Point(Position.X+50, Position.Y+20, 0), 10f);
        }

        public void Damage(float damage) 
        {
            health -= damage;
            System.Diagnostics.Debug.WriteLine(health);
        }

        public void Move(Vector2D<float> newPos) 
        {
            //Position = Vector2D.Lerp(Position,newPos,0.5f);
            if (TypeCollision is Sphere Collision)
            {
                Collision.c.x = Position.X + 50;
                Collision.c.y = Position.Y + 20;
                TypeCollision = Collision;
            }
        }

        


    }
}
