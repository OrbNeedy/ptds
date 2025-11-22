using Godot;
using MarkOfCain.Scripts;
using System;

public partial class Option : Node2D
{
    [Export]
    public Vector2 targetPosition = Vector2.Zero;
    public float directionFromSource = 0;
    public int shotType = 0;
    public float power = 0;
    public bool focus = false;
    public bool shooting = false;

    int maxShootCooldown = 4;
    double shootCooldown = 0;
    bool trickRotation = false;
    bool laserMode = false;
    BulletManager manager = new BulletManager();

    public void ConnectCallbacks(EventHandler<SpawnBullet> callback, EventHandler<SpawnLaser> laserCallback)
    {
        manager.SpawnBulletRequest += callback;
        manager.SpawnLaserRequest += laserCallback;
    }

    public override void _Process(double delta)
    {
        Position += Position.DirectionTo(targetPosition) * 300 * (float)delta;
        if (Position.DistanceTo(targetPosition) <= 10)
        {
            Position = targetPosition;
        }

        if ((ShotTypes)shotType == ShotTypes.Trick)
        {
            manager.aimAngle = directionFromSource + Mathf.Pi;
            //GD.Print("Some");
        }

        //GD.Print("Shooting: " + shooting);

        if (shooting)
        {
            if (shootCooldown <= 0)
            {
                //GD.Print("Creating something.");
                manager.Spawn(Position);
                shootCooldown = GlobalVariables.frame * maxShootCooldown;
            }
        }

        shootCooldown -= delta;
    }

    public void UpdatePower(int shotType, float power)
    {
        manager.Restart();

        manager.player = true;
        manager.shape = (int)Shapes.PlayerProjectile;
        manager.aimAngle = Mathf.Pi;

        float percent = power / 100f;
        int floorPercent = Mathf.FloorToInt(percent);

        this.shotType = shotType;
        this.power = power;

        switch ((ShotTypes)shotType)
        {
            case ShotTypes.Wide:
                manager.bulletAngle = Mathf.Pi / (20f + (30f * percent));
                manager.amount = 3 + Mathf.FloorToInt(3 * percent);
                manager.minSpeed = manager.maxSpeed = 600;
                manager.point = true;
                manager.sprite = (int)Sprites.Bullet;
                manager.transparency = 0.325f;
                manager.penetrate = 0;
                maxShootCooldown = 6;
                trickRotation = false;
                laserMode = false;
                break;
            case ShotTypes.Focus:
                manager.bulletAngle = Mathf.Pi / 90f;
                manager.amount = 5;
                manager.minSpeed = manager.maxSpeed = 900;
                manager.sprite = (int)Sprites.Normal; //(int)Sprites.Fast;
                manager.color = (int)ColorVar.Red;
                manager.transparency = 0.325f;
                manager.penetrate = 0;
                maxShootCooldown = 2;
                trickRotation = false;
                laserMode = false;
                break;
            case ShotTypes.Trick:
            default:
                // Max Level Stats on comment
                manager.amount = 1 + Mathf.FloorToInt(2 * percent); // 6
                manager.layers = 1; // 2
                manager.bulletAngle = Mathf.Pi / 45; // Mathf.Pi * 2 / 6
                manager.maxSpeed = manager.minSpeed = 400;
                manager.point = true;
                manager.sprite = (int)Sprites.Diamond;
                manager.transparency = 0.325f;
                manager.penetrate = 0;
                manager.behavior = (int)BulletAIs.Bounce;
                manager.int1 = 2 + Mathf.FloorToInt(2 * percent);
                maxShootCooldown = 6 + (3 * floorPercent); // 9
                laserMode = false;
                trickRotation = true;
                break;
        }
    }
}
