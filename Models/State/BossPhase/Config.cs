using Avalonia.Platform;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GAMENGINE.Models.State.BossPhase
{
    public interface IGameConfig { }


    public class WaypointConfig
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int WaitFrames { get; set; } = 120;
    }

    public class PatternConfig
    {
        public int PatternArrays { get; set; } = 4;
        public int BulletsPerArray { get; set; } = 2;
        public float ArrayAngle { get; set; } = 15f;
        public float SpinRate { get; set; } = 3.5f;
        public float SpinModificator { get; set; } = 0.05f;
        public float MaxSpinRate { get; set; } = 10f;
        public bool InvertSpin { get; set; } = true;
        public bool IsTarget { get; set; } = false;
        public int FireRate { get; set; } = 4;
        public float BulletSpeed { get; set; } = 3f;
        public float BulletAcceleration { get; set; } = 0.01f;
        public float BulletCurve { get; set; } = 0.2f;

        public string SpritePattern { get; set; } = "bullet1";

        public float BulletSize { get; set; } = 1f;

        public float Radius { get; set; }

        public List<float> BulletDamage { get; set; } = new() { 10f, 0.5f}; //Первый параметр - урон по entity; второй параметр урон по пульке

        public List<float> Color { get; set; } = new();
 

    }

    public class BossPhaseConfig
    {
        public float TriggerHpPercent { get; set; }
        public float LerpFactor { get; set; } = 0.04f;
        public List<WaypointConfig> Waypoints { get; set; } = new();
        public PatternConfig Pattern { get; set; } = new();
    }

    public class PlayerPowerUpConfig 
    {
        public int BossPhase { get; set; }
        public PatternConfig Pattern { get; set; } = new(); 
    }
    public static class JSONReader<T>
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static T? LoadFromUri(Uri uri)
        {
            using Stream stream = AssetLoader.Open(uri);
            return JsonSerializer.Deserialize<T>(stream, Options);
        }
    }


    public class BossConfig : IGameConfig 
    {
        public string Name { get; set; } = "Boss";
        public float MaxHealth { get; set; } = 100f;
        public List<BossPhaseConfig> Phases { get; set; } = new();


    }

    public class PlayerConfig : IGameConfig
    {
        public List<PlayerPowerUpConfig> PowerUp { get; set; } = new();

    }


}
