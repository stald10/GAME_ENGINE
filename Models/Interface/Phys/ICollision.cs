using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface.Phys
{
    public interface ICollider
    {
        abstract bool Intersect(ICollider a);
    }

}
