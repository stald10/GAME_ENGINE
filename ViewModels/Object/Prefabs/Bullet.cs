using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAMENGINE.ViewModels.Graphics;
using System.Reflection.PortableExecutable;
using GAMENGINE.Models.MathModel;
using GAMENGINE.ViewModels.Object;
using GAMENGINE.Models.PhysModel;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Bullet : GameObject, IDisposable
    {

        float Radius { get; set; }

        public Bullet() : base()
        {
            Radius = 1.0f;
        }

        public Bullet(Vector2 pos, float rad, Vector2 velocity, Texture2D sprite) :
            base(pos,new Vector2(rad*2.0f,rad*2.0f),velocity,new Vector3(1,1,1),0,sprite,true,false, new Sphere(new Point(0,0,0),1))
        {
            Radius = rad;
        }

        public Vector2 Move(float x, float y) 
        {
            this.Position.x = this.Velocity.x*x;
            this.Position.y = this.Velocity.y*y;
            return this.Position;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
