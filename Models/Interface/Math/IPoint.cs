using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface.Math
{
    public interface IPoint
    {
        float x { get; set; }
        float y { get; set; }
        float z { get; set; }

        Span<float> data { get; set; }
    }
}
