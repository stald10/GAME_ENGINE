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
using Silk.NET.OpenGL;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Bullet :  GameObject
    {
        public Bullet(GL _gl) : base(_gl)
        {
        }

        float Radius { get; set; }


    }
}
