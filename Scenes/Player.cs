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
    public EventHandler<SpawnLaser> laserCallback;

    // Resources
    public const int maxPower = 100;
    public float OldPower { get; set; } = 0;
    public float Power { get; set; } = 0;
    public int Lives { get; set; } = 0;
    public int Bombs { get; set; } = 0;

    // Stats
    public int ShotType { get; set; } = 0;
    public const float speed = 300;
    public int Hits { get; set; } = 0;
    public double Iframes { get; set; } = 0;
    public float SineWaveCount { get; set; } = 0;
    public int MaxShootCooldown { get; set; } = 4;
    public double ShootCooldown { get; set; } = 0;
    public bool Focusing { get; set; } = false;
    public bool Shooting { get; set; } = false;
    public bool LaserMode { get; set; } = false;
    public bool UsingLaser { get; set; } = false;
    public bool TrickRotation { get; private set; } = false;
    BulletManager manager = new BulletManager();

    List<Rid> areasInside = new();
    List<Rid> grazeAreasInside = new();
    List<Option> options = new();

    public override void _Ready()
    {
    }

    public void Setup(int shotType, EventHandler<SpawnBullet> callback, EventHandler<SpawnLaser> laserCallback)
    {
        Power = 0;
        Lives = 2;
        Bombs = 2;
        ShotType = shotType;

        this.callback = callback;
        this.laserCallback = laserCallback;

        manager.SpawnBulletRequest += this.callback;
        manager.SpawnLaserRequest += this.laserCallback;

        UpdatePower();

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
        manager.SpawnBulletRequest -= this.callback;
        manager.SpawnLaserRequest -= this.laserCallback;
        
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
        Shooting = false;
        SineWaveCount += (float)delta;

        //GD.Print("Life: " + lives);
        //GD.Print("Bomb: " + bombs);

        if (Iframes > 0)
        {
            float sineResult = (Mathf.Sin(SineWaveCount * 8) * 0.3f) + 0.5f;
            GetNode<AnimatedSprite2D>("Sprite").SelfModulate = new Color(1f, 1f, 1f, sineResult);
            Iframes--;
        } else
        {
            GetNode<AnimatedSprite2D>("Sprite").SelfModulate = new Color(1f, 1f, 1f, 1f);
        }

        foreach (Rid area in areasInside)
        {
            if (Iframes <= 0)
            {
                Iframes = 180;
                Hits++;
                Lives--;

                if (Lives <= 0)
                {
                    EmitSignal(SignalName.PlayerDeath);
                }
            } 

            EmitSignal(SignalName.PlayerHit, Iframes <= 0, area, 0);
        }

        foreach (Rid area in grazeAreasInside)
        {
            // Only gain graze when not invulnerable (i.e not hit, no bomb used)
            if (Iframes <= 0)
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
                Focusing = true;
                GetNode<Sprite2D>("Focus").Visible = true;
                GetNode<Sprite2D>("OutsideFocus").Visible = true;
                CircleShape2D circle = new CircleShape2D();
                circle.Radius = 60;
                GetNode<CollisionShape2D>("ActivateBox/CollisionShape2D").Shape = circle;
            }

            if (Input.IsActionJustReleased("focus"))
            {
                Focusing = false;
                GetNode<Sprite2D>("Focus").Visible = false;
                GetNode<Sprite2D>("OutsideFocus").Visible = false;
                CircleShape2D circle = new CircleShape2D();
                circle.Radius = 30;
                GetNode<CollisionShape2D>("ActivateBox/CollisionShape2D").Shape = circle;
            }

            if (Input.IsActionPressed("shoot"))
            {
                Shooting = true;
            }
        } else
        {
            Shooting = true;
        }

        if (Shooting)
        {
            if (ShootCooldown <= 0 && !UsingLaser)
            {
                //GD.Print("Creating something.");
                manager.Spawn(Position);
                ShootCooldown = GlobalVariables.frame * MaxShootCooldown;
            }
        }

        //GD.Print("Process laser state: " + usingLaser);
        //GD.Print("Process shooting state: " + shooting);

        if (UsingLaser) UsingLaser = false;

        if (vel.Length() > 0)
        {
            vel = vel.Normalized() * speed * (float)delta;
        }

        if (Focusing || !PlayerControled)
        {
            vel *= 2f / 5f;
            GetNode<Sprite2D>("OutsideFocus").Rotate(0.03f);
        }

        if (TrickRotation)
        {
            manager.aimAngle += Mathf.Tau * (float)delta * 0.3333f;
        }

        Position += vel;
        if (ShootCooldown > 0) ShootCooldown -= delta;

        Power = Mathf.Clamp(Power, 0, maxPower);

        if (OldPower != Power)
        {
            OldPower = Power;
            UpdatePower();
            EmitSignal(SignalName.PlayerPowerChange, Power);
        }
        
        Position = Position.Clamp(new Vector2(10, 50), new Vector2(630, 370));
        
        UpdateOptions(ShotType, Power);
    }

    public bool IsUsingLaser()
    {
        if (!LaserMode) return false;
        //GD.Print("Laser state: " + usingLaser);
        //GD.Print("Shooting state: " + shooting);
        UsingLaser = true;
        return Shooting;
    }

    public void UpdatePower()
    {
        manager.Restart();

        manager.player = true;
        manager.shape = (int)Shapes.PlayerProjectile;
        manager.aimAngle = Mathf.Pi;

        float percent = Power / 100f;
        int floorPercent = Mathf.FloorToInt(percent);

        int optionAmount = 0;

        switch ((ShotTypes)ShotType)
        {
            case ShotTypes.Wide:
                manager.bulletAngle = Mathf.Pi / (20f + (30f * percent));
                manager.amount = 3 + Mathf.FloorToInt(3 * percent);
                manager.minSpeed = manager.maxSpeed = 600;
                manager.point = true;
                manager.sprite = (int)Sprites.Bullet;
                manager.transparency = 0.325f;
                manager.penetrate = 0;
                MaxShootCooldown = 6;
                TrickRotation = false;
                LaserMode = false;

                if (Power >= 20)
                {
                    optionAmount = 2;
                }
                break;
            case ShotTypes.Focus:
                if (Power >= 50)
                {
                    manager.bulletAngle = 0;
                    manager.amount = 1;
                    manager.minSpeed = manager.maxSpeed = 1000;
                    manager.sprite = (int)Sprites.Laser; //(int)Sprites.Fast;
                    manager.color = (int)ColorVar.Orange;
                    manager.transparency = 0.325f;
                    //manager.penetrate = 1;
                    MaxShootCooldown = 1;
                    manager.behavior = (int)LaserAIs.Player;
                    manager.laser = true;
                    manager.thickness = 10;
                    manager.maxTime = (float)(GlobalVariables.frame * 16);
                    TrickRotation = false;
                    LaserMode = true;
                } else
                {
                    manager.bulletAngle = Mathf.Pi / 90f;
                    manager.amount = 3;
                    manager.minSpeed = manager.maxSpeed = 850;
                    manager.sprite = (int)Sprites.Normal; //(int)Sprites.Fast;
                    manager.color = (int)ColorVar.Red;
                    manager.transparency = 0.325f;
                    manager.penetrate = 1;
                    MaxShootCooldown = 2;
                    TrickRotation = false;
                    LaserMode = false;
                }

                if (Power >= 20)
                {
                    optionAmount = 2;
                }
                break;
            case ShotTypes.Trick:
            default:
                // Max Level Stats on comment
                manager.amount = 0; // 6
                manager.layers = 0; // 2

                optionAmount = Mathf.Clamp(Mathf.CeilToInt(3 * Power / (float)maxPower), 1, 3);
                /*manager.bulletAngle = Mathf.Pi * 2 / (float)manager.amount; // Mathf.Pi * 2 / 6
                manager.maxSpeed = manager.minSpeed = 400;
                manager.point = true;
                manager.sprite = (int)Sprites.Diamond;
                manager.transparency = 0.325f;
                manager.penetrate = 0;
                manager.behavior = (int)BulletAIs.Bounce;
                manager.int1 = 2 + Mathf.FloorToInt(2 * percent);
                MaxShootCooldown = 6 + (3 * floorPercent); // 9
                LaserMode = false;
                TrickRotation = true;*/
                break;
        }
        ModifyOptions(optionAmount, ShotType, Power);
    }

    public void UpdateOptions(int newShotType, float newPower)
    {
        Vector2 baseOffset = new Vector2(0, -1);
        baseOffset *= Focusing ? 20 : 40;
        for (int i = 0; i < options.Count; i++)
        {
            Vector2 newOffset = baseOffset.Rotated(Mathf.Pi * i);
            if ((ShotTypes)ShotType == ShotTypes.Trick)
            {
                newOffset = baseOffset.Rotated((2 * SineWaveCount) + (i * Mathf.Tau / options.Count));
            }

            options[i].targetPosition = Position + newOffset;
            options[i].directionFromSource = Position.DirectionTo(Position + newOffset).Angle();
            //GD.Print("Shooting is set to " + Shooting);
            options[i].shooting = Shooting;
            //GD.Print("Options shooting: " + options[i].shooting);
            options[i].UpdatePower(newShotType, newPower);
        }
    }

    public void ModifyOptions(int newAmount, int newShotType, float newPower)
    {
        if (newAmount == 0)
        {
            for (int i = 0; i < options.Count; i++)
            {
                RemoveChild(options[i]);
                options[i].QueueFree();
            }

            options.Clear();
            return;
        }

        if (newAmount != options.Count)
        {
            for (int i = 0; i < options.Count; i++)
            {
                RemoveChild(options[i]);
                options[i].QueueFree();
            }
            options.Clear();

            for (int i = 0; i < newAmount; i++)
            {
                Option optionInstance = (Option)GD.Load<PackedScene>("res://Scenes/Option.tscn").Instantiate();
                optionInstance.TopLevel = true;
                optionInstance.Position = Position;
                optionInstance.ConnectCallbacks(callback, laserCallback);
                optionInstance.UpdatePower(newShotType, newPower);

                AddChild(optionInstance);
                options.Add(optionInstance);
                //GD.Print("Adding option N° " + i);
            }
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
