using Godot;
using MarkOfCain.Scripts;
using System;
using System.Collections.Generic;

public enum ShotTypes
{
    Wide, 
    Focus, 
    Trick
}

public partial class Player : Area2D
{
    // Signals
    [Signal] 
    public delegate void PlayerHitEventHandler(bool miss, Rid area, int priority);
    [Signal]
    public delegate void PlayerGrazeEventHandler(Rid area);
    [Signal]
    public delegate void PlayerLaserGrazeEventHandler(Rid area);
    [Signal]
    public delegate void PlayerItemActivateEventHandler(Rid area);
    [Signal]
    public delegate void PlayerItemCollectEventHandler(Rid area);
    [Signal]
    public delegate void PlayerPowerChangeEventHandler(float newPower);
    [Signal]
    public delegate void PlayerDeathEventHandler();

    [Export]
    public bool PlayerControled = true;

    public EventHandler<SpawnBullet> callback;

    // Resources
    public const int maxPower = 100;
    public float oldPower = 0;
    public float power = 0;
    public int lives = 0;
    public int bombs = 0;

    // Stats
    int shotType = 0;
    const float speed = 300;
    public int hits = 0;
    double iframes = 0;
    float sineWaveCount = 0;
    int maxShootCooldown = 4;
    double shootCooldown = 0;
    bool focusing = false;
    public bool shooting = false;
    bool laserMode = false;
    bool usingLaser = false;
    bool trickRotation = false;
    BulletManager manager = new BulletManager();

    List<Rid> areasInside = new();
    List<Rid> grazeAreasInside = new();

    public override void _Ready()
    {
        /*GD.Print("Layer: " + GetNode<Area2D>("ActivateBox").CollisionLayer);
        GD.Print("Mask: " + GetNode<Area2D>("ActivateBox").CollisionMask);
        GD.Print("Layer 2: " + GetNode<Area2D>("CollectionBox").CollisionLayer);
        GD.Print("Mask 2: " + GetNode<Area2D>("CollectionBox").CollisionMask);
        GD.Print("Layer 3: " + GetNode<Area2D>("Grazebox").CollisionLayer);
        GD.Print("Mask 3: " + GetNode<Area2D>("Grazebox").CollisionMask);*/
    }

    public void Setup(int shotType, EventHandler<SpawnBullet> callback, EventHandler<SpawnLaser> laserCallback)
    {
        power = 0;
        lives = 2;
        bombs = 2;
        this.shotType = shotType;

        UpdatePower();

        manager.SpawnBulletRequest += callback;
        manager.SpawnLaserRequest += laserCallback;

        if (PlayerControled)
        {
            BodyShapeEntered += OnBodyShapeEntered;
            BodyShapeExited += OnBodyShapeExited;

            GetNode<Area2D>("Grazebox").BodyShapeEntered += OnBulletGraze;
            GetNode<Area2D>("Grazebox").BodyShapeExited += OnBulletGrazeExit;
            GetNode<Area2D>("ActivateBox").BodyShapeEntered += OnItemActivation;
            GetNode<Area2D>("CollectionBox").BodyShapeEntered += OnItemCollection;
        }
    }

    public void Deactivate(EventHandler<SpawnBullet> callback, EventHandler<SpawnLaser> laserCallback)
    {
        manager.SpawnBulletRequest -= callback;
        manager.SpawnLaserRequest -= laserCallback;

        if (PlayerControled)
        {
            BodyShapeEntered -= OnBodyShapeEntered;
            BodyShapeExited -= OnBodyShapeExited;

            GetNode<Area2D>("Grazebox").BodyShapeEntered -= OnBulletGraze;
            GetNode<Area2D>("Grazebox").BodyShapeExited -= OnBulletGrazeExit;
            GetNode<Area2D>("ActivateBox").BodyShapeEntered -= OnItemActivation;
            GetNode<Area2D>("CollectionBox").BodyShapeEntered -= OnItemCollection;
        }
    }

    public override void _Process(double delta)
    {
        shooting = false;
        sineWaveCount += (float)delta;

        //GD.Print("Life: " + lives);
        //GD.Print("Bomb: " + bombs);

        if (iframes > 0)
        {
            float sineResult = (Mathf.Sin(sineWaveCount * 8) * 0.3f) + 0.5f;
            GetNode<AnimatedSprite2D>("Sprite").SelfModulate = new Color(1f, 1f, 1f, sineResult);
            iframes--;
        } else
        {
            GetNode<AnimatedSprite2D>("Sprite").SelfModulate = new Color(1f, 1f, 1f, 1f);
        }

        foreach (Rid area in areasInside)
        {
            if (iframes <= 0)
            {
                iframes = 180;
                hits++;
                lives--;

                if (lives <= 0)
                {
                    EmitSignal(SignalName.PlayerDeath);
                }
            } 

            EmitSignal(SignalName.PlayerHit, iframes <= 0, area, 0);
        }

        foreach (Rid area in grazeAreasInside)
        {
            // Only gain graze when not invulnerable (i.e not hit, no bomb used)
            if (iframes <= 0)
            {
                EmitSignal(SignalName.PlayerGraze, area);
            }
        }

        Vector2 vel = Vector2.Zero;

        if (PlayerControled)
        {
            if (Input.IsActionPressed("right"))
            {
                vel.X += 1;
            }
            if (Input.IsActionPressed("left"))
            {
                vel.X -= 1;
            }
            if (Input.IsActionPressed("down"))
            {
                vel.Y += 1;
            }
            if (Input.IsActionPressed("up"))
            {
                vel.Y -= 1;
            }

            if (Input.IsActionJustPressed("focus"))
            {
                focusing = true;
                GetNode<Sprite2D>("Focus").Visible = true;
                GetNode<Sprite2D>("OutsideFocus").Visible = true;
                CircleShape2D circle = new CircleShape2D();
                circle.Radius = 60;
                GetNode<CollisionShape2D>("ActivateBox/CollisionShape2D").Shape = circle;
            }

            if (Input.IsActionJustReleased("focus"))
            {
                focusing = false;
                GetNode<Sprite2D>("Focus").Visible = false;
                GetNode<Sprite2D>("OutsideFocus").Visible = false;
                CircleShape2D circle = new CircleShape2D();
                circle.Radius = 30;
                GetNode<CollisionShape2D>("ActivateBox/CollisionShape2D").Shape = circle;
            }

            if (Input.IsActionPressed("shoot"))
            {
                shooting = true;
            }
        } else
        {
            shooting = true;
        }

        if (shooting)
        {
            if (shootCooldown <= 0 && !usingLaser)
            {
                //GD.Print("Creating something.");
                manager.Spawn(Position);
                shootCooldown = GlobalVariables.frame * maxShootCooldown;
            }
        }

        //GD.Print("Process laser state: " + usingLaser);
        //GD.Print("Process shooting state: " + shooting);

        if (usingLaser) usingLaser = false;

        if (vel.Length() > 0)
        {
            vel = vel.Normalized() * speed * (float)delta;
        }

        if (focusing || !PlayerControled)
        {
            vel *= 2f / 5f;
            GetNode<Sprite2D>("OutsideFocus").Rotate(0.03f);
        }

        if (trickRotation)
        {
            manager.aimAngle += Mathf.Tau * (float)delta * 0.3333f;
        }

        Position += vel;
        if (shootCooldown > 0) shootCooldown -= delta;

        power = Mathf.Clamp(power, 0, maxPower);

        if (oldPower != power)
        {
            oldPower = power;
            UpdatePower();
            EmitSignal(SignalName.PlayerPowerChange, power);
        }
        Position = Position.Clamp(new Vector2(10, 50), new Vector2(630, 370));
    }

    public bool IsUsingLaser()
    {
        if (!laserMode) return false;
        //GD.Print("Laser state: " + usingLaser);
        //GD.Print("Shooting state: " + shooting);
        usingLaser = true;
        return shooting;
    }

    public void UpdatePower()
    {
        manager.Restart();

        manager.player = true;
        manager.shape = (int)Shapes.PlayerProjectile;
        manager.aimAngle = Mathf.Pi;

        float percent = power / 100;
        int floorPercent = Mathf.FloorToInt(percent);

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
                maxShootCooldown = 4;
                trickRotation = false;
                laserMode = false;
                break;
            case ShotTypes.Focus:
                if (power >= 50)
                {
                    manager.bulletAngle = 0;
                    manager.amount = 1;
                    manager.minSpeed = manager.maxSpeed = 1000;
                    manager.sprite = (int)Sprites.Laser; //(int)Sprites.Fast;
                    manager.color = (int)ColorVar.Orange;
                    manager.transparency = 0.325f;
                    //manager.penetrate = 1;
                    maxShootCooldown = 1;
                    manager.behavior = (int)LaserAIs.Player;
                    manager.laser = true;
                    manager.thickness = 10;
                    manager.maxTime = (float)(GlobalVariables.frame * 16);
                    trickRotation = false;
                    laserMode = true;
                } else
                {
                    manager.bulletAngle = Mathf.Pi / 90f;
                    manager.amount = 3;
                    manager.minSpeed = manager.maxSpeed = 850;
                    manager.sprite = (int)Sprites.Normal; //(int)Sprites.Fast;
                    manager.color = (int)ColorVar.Red;
                    manager.transparency = 0.325f;
                    manager.penetrate = 1;
                    maxShootCooldown = 2;
                    trickRotation = false;
                    laserMode = false;
                }
                break;
            case ShotTypes.Trick:
            default:
                // Max Level Stats on comment
                manager.amount = 3; // 6
                manager.layers = 1 + Mathf.FloorToInt(2 * percent); // 2
                manager.bulletAngle = Mathf.Pi * 2 / (float)manager.amount; // Mathf.Pi * 2 / 6
                manager.minSpeed = 400 - Mathf.FloorToInt(100 * percent);
                manager.maxSpeed = 400 + Mathf.FloorToInt(200 * percent); // 400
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

    public void OnBulletGraze(Rid bodyRid, Node2D body, long areaShapeIndex, long localShapeIndex)
    {
        grazeAreasInside.Add(bodyRid);
    }

    private void OnBulletGrazeExit(Rid bodyRid, Node2D body, long bodyShapeIndex, long localShapeIndex)
    {
        if (grazeAreasInside.Contains(bodyRid))
        {
            grazeAreasInside.Remove(bodyRid);
        }
    }

    public void OnBodyShapeEntered(Rid bodyRid, Node2D body, long areaShapeIndex, long localShapeIndex)
    {
        areasInside.Add(bodyRid);
    }

    public void OnBodyShapeExited(Rid bodyRid, Node2D body, long areaShapeIndex, long localShapeIndex)
    {
        if (areasInside.Contains(bodyRid))
        {
            areasInside.Remove(bodyRid);
        }
    }

    private void OnItemActivation(Rid bodyRid, Node2D body, long bodyShapeIndex, long localShapeIndex)
    {
        // GD.Print("Item activated");
        EmitSignal(SignalName.PlayerItemActivate, bodyRid);
    }

    private void OnItemCollection(Rid bodyRid, Node2D body, long bodyShapeIndex, long localShapeIndex)
    {
        // GD.Print("Item collected");
        EmitSignal(SignalName.PlayerItemCollect, bodyRid);
    }
}
