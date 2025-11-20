using Godot;
using MarkOfCain.Behaviors;
using System;

namespace MarkOfCain.Scripts
{
    public record BulletRecord
    {
        public float posX;
        public float posY;
        public float rotation;
        public float speed;
        public int int1;
        public int int2;
        public float float1;
        public float float2;
        public float float3;
        public float spriteRotation;

        public BulletRecord(float posX, float posY, float rotation, float speed,
            int int1, int int2, float float1, float float2, float float3,
            float spriteRotation)
        {
            this.posX = posX;
            this.posY = posY;
            this.rotation = rotation;
            this.speed = speed;
            this.int1 = int1;
            this.int2 = int2;
            this.float1 = float1;
            this.float2 = float2;
            this.float3 = float3;
            this.spriteRotation = spriteRotation;
        }
    }

    public class BulletManager
    {
        public int aimMode = 0;
        public int sprite = (int)Sprites.Bullet;
        public int color = (int)ColorVar.White;
        public float aimAngle = 0; // Base aim angle
        public float bulletAngle = 0; // Angle between bullets of this manager
        public float minSpeed = 100;
        public float maxSpeed = 100;
        public int amount = 1;
        public int layers = 1;
        public int shape = (int)Shapes.Circle;
        public int behavior = (int)BulletAIs.None;
        public int int1 = 0;
        public int int2 = 0;
        public float float1 = 0;
        public float float2 = 0;
        public float float3 = 0;
        public bool player = false;
        public bool point = false;
        public float transparency = 1;
        public int penetrate = 0;
        public bool laser = false;
        public float thickness = 0;
        public float maxTime = 0;

        public event EventHandler<SpawnBullet> SpawnBulletRequest;
        public event EventHandler<SpawnLaser> SpawnLaserRequest;

        public void Restart()
        {
            aimMode = 0;
            sprite = (int)Sprites.Bullet;
            color = (int)ColorVar.White;
            aimAngle = 0; // Base aim angle
            bulletAngle = 0; // Angle between bullets of this manager
            minSpeed = 100;
            maxSpeed = 100;
            amount = 1;
            layers = 1;
            shape = (int)Shapes.Circle;
            behavior = (int)BulletAIs.None;
            int1 = 0;
            int2 = 0;
            float1 = 0;
            float2 = 0;
            float3 = 0;
            player = false;
            point = false;
            transparency = 1;
            penetrate = 0;
            laser = false;
            thickness = 0;
            maxTime = 0;
        }

        public void Spawn(Vector2 position)
        {
            float difference = maxSpeed - minSpeed;
            float angle = aimAngle;
            float separation = (amount - 1) / 2f;
            for (int i = 0; i < layers; i++)
            {
                float layerSpeed = minSpeed + (i * difference);
                for (int k = 0; k < amount; k++)
                {
                    angle = aimAngle + (bulletAngle * (-separation + k));
                    float sAngle = point ? angle : 0;
                    //GD.Print($"K: {k}, Angle: {angle}, Amount: {amount}");
                    if (laser)
                    {
                        //GD.Print("Making laser.");
                        SpawnLaserRequest?.Invoke(this, new SpawnLaser(position.X, position.Y, angle, 
                            sprite, behavior, float1, float2, float3, color, player, transparency, 
                            thickness, maxTime));
                    } else
                    {
                        SpawnBulletRequest?.Invoke(this, new SpawnBullet(position.X, position.Y, angle,
                            sprite, shape, layerSpeed, behavior, int1, int2, float1, float2, float3,
                            color, sAngle, player, transparency, penetrate));
                    }
                }
            }
        }
    }
}
