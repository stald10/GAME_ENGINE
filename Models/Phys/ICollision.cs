using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Phys
{
    public interface IAABB : ICollision
    {
        static abstract bool IntersectAABB(IAABB a);
    }

    public interface ISphere : ICollision
    {
        static abstract bool IntersectSphere(ISphere a);
    }

    public interface ICollision
    {

    }
}
