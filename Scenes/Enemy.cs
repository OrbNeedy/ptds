using Godot;
using MarkOfCain.Resources;
using MarkOfCain.Scripts;
using System;
using System.Collections.Generic;

public partial class Enemy : Area2D
{
    [Signal]
    public delegate void EnemyKilledEventHandler(Vector2 position, int points, int item);
    [Signal]
    public delegate void EnemyHitEventHandler(Rid area, int priority);

    public delegate void SpawnEnemy(EnemyData data);
    public SpawnEnemy spawnEnemyCallback = SomeThing;

    public int[] integers = { 0, 0 };
    public float[] floats = { 0, 0, 0 };
    public int life;
    public IBehavior behavior;
    public IPattern pattern;
    public int score;
    public int item;
    public double time;
    public bool boss;

    private List<BulletManager> managers = new();
    EventHandler<SpawnBullet> callback;
    EventHandler<SpawnLaser> laserCallback;

    List<Rid> areasInside = new();

    public void Initialize(EnemyData data, EventHandler<SpawnBullet> callback, EventHandler<SpawnLaser> laserCallback)
    {
        SetPosition(GlobalVariables.vpWidth + data.positionX, (GlobalVariables.vpHeight / 2) + data.positionY);
        integers = data.integers;
        floats = data.floats;
        life = data.life;
        behavior = data.behavior;
        pattern = data.pattern;
        score = data.score;
        item = data.item;
        time = data.time;
        boss = data.boss;
        this.callback = callback;
        this.laserCallback = laserCallback;

        behavior?.Setup(this);
        pattern?.Setup(this);
    }

    public static void SomeThing(EnemyData data)
    {
        //GD.Print("Callback invoked");
    }

    public override void _Ready()
    {
        BodyShapeEntered += OnBodyShapeEntered;
        BodyShapeExited += OnBodyShapeExited;
    }

    public override void _Process(double delta)
    {
        behavior?.Movement(delta, this);
        pattern?.Execution(delta, this);

        foreach (Rid area in areasInside)
        {
            life -= 1;
            EmitSignal(SignalName.EnemyHit, area, 0);
        }

        time += delta;

        if (life <= 0)
        {
            EmitSignal(SignalName.EnemyKilled, Position, score, item);
            QueueFree();
        }
    }

    public void BehaviorSetModulate(Color color)
    {
        Modulate = color;
    }

    public void InvokeSpawnEnemy(EnemyData data)
    {
        spawnEnemyCallback.Invoke(data);
    }

    public void MoveTo(float posX, float posY, float speed, double delta)
    {
        Position += new Vector2(posX, posY).Normalized() * speed * (float)delta;
    }

    public void SetPosition(float posX, float posY)
    {
        Position = new Vector2(posX, posY);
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

    public void NewManager()
    {
        BulletManager manager = new();
        manager.SpawnBulletRequest += callback;
        manager.SpawnLaserRequest += laserCallback;
        managers.Add(manager);
    }

    public void ManagerOn(int manager)
    {
        try
        {
            managers[manager].Spawn(Position);
        } catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to use a nonexistent manager.");
        }
    }

    public void ManagerSprite(int manager, int sprite, int color)
    {
        try
        {
            managers[manager].sprite = sprite;
            managers[manager].color = color;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerAim(int manager, int aimMode)
    {
        try
        {
            managers[manager].aimMode = aimMode;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerAngle(int manager, float aimAngle, float bulletAngle)
    {
        try
        {
            managers[manager].aimAngle = aimAngle;
            managers[manager].bulletAngle = bulletAngle;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerSpeed(int manager, float minSpeed, float maxSpeed)
    {
        try
        {
            managers[manager].minSpeed = minSpeed;
            managers[manager].maxSpeed = maxSpeed;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerBulletAmount(int manager, int amount, int layers)
    {
        try
        {
            managers[manager].amount = amount;
            managers[manager].layers = layers;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerShape(int manager, int shape)
    {
        try
        {
            managers[manager].shape = shape;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerInts(int manager, int int1, int int2)
    {
        try
        {
            managers[manager].int1 = int1;
            managers[manager].int2 = int2;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerFloats(int manager, float float1, float float2, float float3)
    {
        try
        {
            managers[manager].float1 = float1;
            managers[manager].float2 = float2;
            managers[manager].float3 = float3;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerPlayer(int manager, bool player)
    {
        try
        {
            managers[manager].player = player;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerPoint(int manager, bool point)
    {
        try
        {
            managers[manager].point = point;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerLaser(int manager, bool laser)
    {
        try
        {
            managers[manager].laser = laser;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerThickness(int manager, float thickness)
    {
        try
        {
            managers[manager].thickness = thickness;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }

    public void ManagerLaserTimer(int manager, float maxTime)
    {
        try
        {
            managers[manager].maxTime = maxTime;
        }
        catch (IndexOutOfRangeException)
        {
            GD.PrintErr("Tried to modify a nonexistent manager.");
        }
    }
}
