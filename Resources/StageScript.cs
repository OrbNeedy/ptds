using Godot;
using MarkOfCain.Behaviors;
using MarkOfCain.Scripts;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MarkOfCain.Resources;

public struct EnemyData
{
    public int[] integers = { 0, 0 };
    public float[] floats = { 0, 0, 0 };
    public int life;
    public IBehavior behavior;
    public IPattern pattern;
    public float positionX;
    public float positionY;
    public int score;
    public int item;
    public double time;
    public bool boss;

    public EnemyData(int life, IBehavior behavior, IPattern pattern, float positionX, float positionY, int score, 
        int item, double time = 0, bool boss = false)
    {
        this.life = life;
        this.behavior = behavior;
        this.pattern = pattern;
        this.positionX = positionX;
        this.positionY = positionY;
        this.score = score;
        this.item = item;
        this.time = time;
        this.boss = boss;
    }

    public EnemyData(int[] integers, float[] floats, int life, IBehavior behavior, IPattern pattern, float positionX, 
        float positionY, int score, int item, double time = 0, bool boss = false)
    {
        this.integers = integers;
        this.floats = floats;
        this.life = life;
        this.behavior = behavior;
        this.pattern = pattern;
        this.positionX = positionX;
        this.positionY = positionY;
        this.score = score;
        this.item = item;
        this.time = time;
        this.boss = boss;
    }
}

public class StageScript
{
    public Dictionary<double, EnemyData[]> spawnData = new() {
        [GlobalVariables.frame * 60] = [
            new EnemyData([0, 0], [1, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 1, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.LifeItem),
            new EnemyData([0, 0], [0, 0, 1], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.BombItem)],
        [GlobalVariables.frame * 90] = [
            new EnemyData([0, 0], [2, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.LifeItem),
            new EnemyData([0, 0], [0, 2, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 0, 2], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.PowerItem)],
        [GlobalVariables.frame * 120] = [
            new EnemyData([0, 0], [3, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 3, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.BombItem),
            new EnemyData([0, 0], [0, 0, 3], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.PointItem)],
        [GlobalVariables.frame * 150] = [
            new EnemyData([0, 0], [3, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 3, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.PowerItem),
            new EnemyData([0, 0], [0, 0, 3], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.PointItem)],
        [GlobalVariables.frame * 180] = [
            new EnemyData([0, 0], [3, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 3, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 0, 3], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.PointItem)],
        [GlobalVariables.frame * 210] = [
            new EnemyData([0, 0], [3, 0, 0], 15, new Behavior(), new LaserPattern(), 0, -150, 2000, (int)ItemType.PointItem),
            new EnemyData([0, 0], [0, 3, 0], 15, new Behavior(), new LaserPattern(), 0, 0, 2000, (int)ItemType.PowerItem),
            new EnemyData([0, 0], [0, 0, 3], 15, new Behavior(), new LaserPattern(), 0, 150, 2000, (int)ItemType.PointItem)],
        [GlobalVariables.frame * 600] = [
            new EnemyData([0, 0], [3, 0, 0], 600, new BossBehavior(), new LaserPattern(), 0, 0, 10000, 
                (int)ItemType.PointItem, 0, true)]
    };

    public static Vector2 GetSpawnPosition(float X, float Y)
    {
        return new Vector2(GlobalVariables.vpWidth + X, (GlobalVariables.vpHeight / 2) + Y);
    }

    public static Vector2 ToGlobalPosition(float X, float Y)
    {
        return new Vector2(X - GlobalVariables.vpWidth, (Y - GlobalVariables.vpHeight / 2));
    }

    public void StageUpdate(int stage)
    {
        GD.Print("Stage update message");
    }
}