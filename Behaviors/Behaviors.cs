using MarkOfCain.Scripts;
using Godot;
using System.Collections.Generic;
using MarkOfCain.Resources;

namespace MarkOfCain.Behaviors
{
    public class BounceBullet : BulletBehavior
    {
        public override void AI(ref List<float> PositionsX, ref List<float> PositionsY,
            ref List<float> Rotations, ref List<float> Speeds, ref List<int> Int1s,
            ref List<int> Int2s, ref List<float> Float1s, ref List<float> Float2s,
            ref List<float> Float3s, ref List<float> SpritesRotations, int index, Player targetPlayer, 
            Rect2 boundaries, double delta)
        {
            //GD.Print($"Beginning AI Processing");
            if (Int1s[index] <= 0) return;

            //GD.Print($"Moving bullet in X: {PositionsX[index]} Y: {PositionsY[index]}");

            Vector2 direction = Vector2.FromAngle(Rotations[index]);
            if (PositionsX[index] <= boundaries.Position.X || PositionsX[index] >= boundaries.Size.X)
            {
                //GD.Print("X Bounce");
                /*GD.Print("Initial direction: " + direction);
                GD.Print("Initial direction (Angle): " + direction.Angle());
                GD.Print("Initial angle: " + Rotations[index]);*/
                direction.X *= -1;
                PositionsX[index] += direction.X * Speeds[index] * (float)delta;
                Int1s[index]--;
            }
            if (PositionsY[index] <= boundaries.Position.Y || PositionsY[index] >= boundaries.Size.Y)
            {
                //GD.Print("Y Bounce");
                /*GD.Print("Initial direction: " + direction);
                GD.Print("Initial direction (Angle): " + direction.Angle());
                GD.Print("Initial angle: " + Rotations[index]);*/
                direction.Y *= -1;
                PositionsY[index] += direction.Y * Speeds[index] * (float)delta;
                Int1s[index]--;
            }

            Rotations[index] = direction.Angle();
            SpritesRotations[index] = Rotations[index];
            /*GD.Print("Final direction: " + direction);
            GD.Print("Final direction (Angle): " + direction.Angle());
            GD.Print("Final angle: " + Rotations[index]);*/
        }
    }

    public class PlayerLaserBehavior : LaserBehavior
    {
        public override void AI(ref List<float> PositionsX, ref List<float> PositionsY,
            ref List<float> Rotations, ref List<float> Float1s, ref List<float> Float2s,
            ref List<float> Float3s, ref List<float> Thickness, ref List<float> MaxThickness,
            ref List<float> Times, ref List<float> MaxTimes, int index, Player targetPlayer,
            Rect2 boundaries, double delta)
        {
            PositionsX[index] = targetPlayer.Position.X;
            PositionsY[index] = targetPlayer.Position.Y;
            
            if (targetPlayer.IsUsingLaser())
            {
                //GD.Print("Extending laser.");
                Times[index] = 0;
            }

            if (MaxTimes[index] - Times[index] < GlobalVariables.frame * 15)
            {
                if (Thickness[index] > 0)
                {
                    Thickness[index] -= MaxThickness[index] * (float)delta * 4f;
                }
                else
                {
                    Thickness[index] = 0;
                }
            } else
            {
                Thickness[index] = MaxThickness[index];
            }
        }
    }

    public class Behavior : IBehavior
    {
        public void Setup(Enemy enemy)
        {
        }

        public void Movement(double delta, Enemy enemy)
        {
            // enemy.SetPosition(enemy.Position + (new Vector2(-30, 0) * (float)delta));
            if (enemy.time < 3)
            {
                enemy.MoveTo(-1, 0, 30, delta);
            }

            if (enemy.Position.X < -50 || enemy.Position.Y < -50 || 
                enemy.Position.X > GlobalVariables.vpWidth + 50 || 
                enemy.Position.Y > GlobalVariables.vpHeight + 50)
            {
                enemy.QueueFree();
            }
        }
    }

    public class BossBehavior : IBehavior
    {
        double timer = 0;

        public void Setup(Enemy enemy)
        {
            enemy.BehaviorSetModulate(new Color(1, 0, 0));
        }

        public void Movement(double delta, Enemy enemy)
        {
            // enemy.SetPosition(enemy.Position + (new Vector2(-30, 0) * (float)delta));
            if (enemy.time < 3)
            {
                enemy.MoveTo(-1, 0, 30, delta);
            }

            if (enemy.Position.X < -50 || enemy.Position.Y < -50 ||
                enemy.Position.X > GlobalVariables.vpWidth + 50 ||
                enemy.Position.Y > GlobalVariables.vpHeight + 50)
            {
                enemy.QueueFree();
            }

            if (timer >= 5)
            {
                Vector2 pos = StageScript.ToGlobalPosition(enemy.Position.X, enemy.Position.Y);
                EnemyData data = new EnemyData([0, 0], [0, 2, 0], 15, new Behavior(), new LaserPattern(), pos.X,
                    pos.Y, 0, (int)ItemType.None);
                enemy.spawnEnemyCallback(data);
                timer = 0;
            }

            timer += delta;
        }
    }

    public class Pattern : IPattern
    {
        double timer = 0;

        public void Setup(Enemy enemy)
        {
            enemy.NewManager();
            enemy.ManagerBulletAmount(0, 5, 3);
            enemy.ManagerSpeed(0, 50, 100);
            enemy.ManagerAngle(0, 0, Mathf.Pi/7);
            enemy.ManagerPoint(0, false);
            enemy.ManagerSprite(0, (int)Sprites.Normal, (int)ColorVar.Red);
        }

        public void Execution(double delta, Enemy enemy)
        {
            if (timer >= 2)
            {
                enemy.ManagerOn(0);
                timer = 0;
            } else
            {
                timer += delta;
            }
        }
    }

    public class LaserPattern : IPattern
    {
        double timer = 0;

        public void Setup(Enemy enemy)
        {
            enemy.NewManager();
            enemy.ManagerBulletAmount(0, 2, 1);
            enemy.ManagerSpeed(0, 10, 10);
            enemy.ManagerAngle(0, 0, Mathf.Pi / 4);
            enemy.ManagerPoint(0, false);
            enemy.ManagerLaser(0, true);
            enemy.ManagerThickness(0, 12);
            enemy.ManagerLaserTimer(0, 3);
            enemy.ManagerSprite(0, (int)Sprites.Laser, (int)ColorVar.Purple);
        }

        public void Execution(double delta, Enemy enemy)
        {
            if (timer >= 4)
            {
                enemy.ManagerOn(0);
                timer = 0;
            } else
            {
                timer += delta;
            }
        }
    }
}
