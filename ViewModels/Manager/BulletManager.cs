using GAMENGINE.Models.PhysModel;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Object.Prefabs;
using Silk.NET.Input;
using Silk.NET.Maths;
using System;
using System.Collections.Generic;
using GAMENGINE.Models.MathModel;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Object;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Manager
{
    public class BulletManager
    {

        public int PatternArrays { get; set; } = 2;      // Кол-во лучей спирали
        public int BulletsPerArray { get; set; } = 1;    // Пуль в одном луче
        public float ArrayAngle { get; set; } = 30f;     // Угол между пулями в луче
        public float SpinRate { get; set; } = 2.5f;      // Скорость вращения спавнера
        public float SpinModificator { get; set; } = 0.05f; // Ускорение вращения
        public float MaxSpinRate { get; set; } = 10f;    // Лимит для маятника
        public bool InvertSpin { get; set; } = true;     // Включить эффект маятника
        public int FireRate { get; set; } = 7;           // Выстрел каждые N кадров

        public float StartAngle { get; set; } = 0;
        public float DefaultAngle { get; set; } = 0;
        public float ObjectWidth { get; set; } = 20;
        public float ObjectHeight { get; set; } = 20;
        public float BulletSpeed { get; set; } = 3f;
        public float BulletTTL { get; set; } = 500f;
        public float BulletAcceleration { get; set; } = 0.01f;
        public float BulletCurve { get; set; } = 0.2f;
        public List<float> BulletDamage { get; set; } = new() {10f,0.5f };

        public float Radius { get; set; } = 5f;

        public bool IsTarget { get; set; } = false;

        public bool IsFiltr { get; set; } = true;

        public Texture2D Sprite { get; set; }
        public Vector2D<float> Offset { get; set; } = new(400, 300);

        public float BulletSize { get; set; } = 16f;

        public List<float> Color { get; set; } = new() { 1f, 1f, 1f };


        public List<Bullet> bulletArray = new();
        private int _frameTimer = 0;

        public float dirX(float dist, float angle) => dist * MathF.Cos(angle * MathF.PI / 180f);
        public float dirY(float dist, float angle) => dist * MathF.Sin(angle * MathF.PI / 180f);

        public void Update()
        {
            _frameTimer++;
            if (IsFiltr && _frameTimer >= FireRate)
            {
                _frameTimer = 0;
                float bulletAngle = 360f / PatternArrays;

                for (int i = 0; i < PatternArrays; i++)
                {
                    for (int j = 0; j < BulletsPerArray; j++)
                    {
                        SpawnSingleBullet(i, j, ArrayAngle, bulletAngle);
                    }
                }

                if (!IsTarget)
                {
                    StartAngle += SpinRate;
                    SpinRate += SpinModificator;

                    if (InvertSpin && MathF.Abs(SpinRate) >= MaxSpinRate)
                    {
                        SpinModificator = -SpinModificator;
                    }
                }
            }

            for (int i = bulletArray.Count - 1; i >= 0; i--)
            {
                bulletArray[i].MoveUpdate();
                if (!bulletArray[i].IsActive)
                {
                    bulletArray.RemoveAt(i);
                }
            }
        }

        private void SpawnSingleBullet(int i, int j, float arrAngle, float bulletAngle)
        {
            float baseAngle = IsTarget ? DefaultAngle : (DefaultAngle + StartAngle);
            float spreadOffset = (PatternArrays == 1 && BulletsPerArray > 1)
                ? -((BulletsPerArray - 1) * arrAngle) / 2f
                : 0f;

            float ang = baseAngle + spreadOffset + (bulletAngle * i) + (arrAngle * j);
            var pos = new Vector2D<float>(Offset.X + dirX(ObjectWidth, ang), Offset.Y + dirY(ObjectHeight, ang));

            float halfSize = BulletSize / 2f;
            var sphere = new Sphere(new Point(pos.X + halfSize, pos.Y + halfSize, 0), Radius);

            bulletArray.Add(new Bullet(pos, ang, BulletSpeed, BulletAcceleration, BulletCurve, BulletTTL, sphere));
        }
    }
}
