using Silk.NET.OpenGL;
using SixLabors.ImageSharp.ColorProfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface
{
    public interface ITexture
    {
        uint ID { get; }
        uint Width { get; set; }
        uint Height {get; set;}

        GLEnum InternalFormat { get; set; }

        GLEnum ImageFormat { get; set; }

        GLEnum WrapS { get; set; }
        GLEnum WrapT { get; set; }

        GLEnum FilterMin { get; set; }
        GLEnum FilterMax { get; set; }

        void Generate(uint width, uint height, byte[] data);
        void Bind();

    }
}
