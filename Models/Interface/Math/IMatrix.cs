using GAMENGINE.ViewModels.MathModel;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface.Math
{

    public interface  IMatrix 
    {
        Span<float> data { get; set; }
        void SetInverse(IMatrix m);

        IMatrix Inverse();

        void Invert();
    }

}
