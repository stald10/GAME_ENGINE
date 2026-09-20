using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace GAMENGINE.Models.Math
{
    public interface IVector
    {
        float x { get; set; }
        float y { get; set; }
        float z { get; set; }
        extern private float pad { get; set; }

        Span<float> data { get; set; }
        void Invert();

        float Magnitude();
        float SquareMagnitude();
        void Normalize();
        void AddScaledVector(IVector vec, float scale);
        IVector ProductComponent(IVector vec);
        void UpdateProductComponent(IVector vec);
        float ScalarProduct(IVector vec);
        IVector VectorProduct(IVector vec);

    }
}
