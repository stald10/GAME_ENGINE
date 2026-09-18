using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Phys
{
    public interface IAABB 
    {
        static abstract bool IntersectAABB(IAABB a);
    }

    public interface ICollision
    {

    }
}
