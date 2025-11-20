using Godot;
using System.Collections.Generic;

namespace MarkOfCain.Scripts
{
    public interface IBehavior
    {
        public void Setup(Enemy enemy);

        public void Movement(double delta, Enemy enemy);
    }

    public interface IPattern
    {
        public void Setup(Enemy enemy);

        public void Execution(double delta, Enemy enemy);
    }

    public class BulletBehavior
    {
        public virtual void AI(ref List<float> PositionsX, ref List<float> PositionsY,
            ref List<float> Rotations, ref List<float> Speeds, ref List<int> Int1s,
            ref List<int> Int2s, ref List<float> Float1s, ref List<float> Float2s,
            ref List<float> Float3s, ref List<float> SpritesRotations, int index, 
            Player targetPlayer, Rect2 boundaries, double delta)
        {
        }
    }

    public class LaserBehavior
    {
        public virtual void AI(ref List<float> PositionsX, ref List<float> PositionsY,
            ref List<float> Rotations, ref List<float> Float1s, ref List<float> Float2s,
            ref List<float> Float3s, ref List<float> Thickness, ref List<float> MaxThickness, 
            ref List<float> Times, ref List<float> MaxTimes, int index, Player targetPlayer, 
            Rect2 boundaries, double delta)
        {
            if (MaxTimes[index] - Times[index] > 1 && Times[index] > 1)
            {
                if (Thickness[index] < MaxThickness[index])
                {
                    Thickness[index] += MaxThickness[index] * (float)delta;
                } else
                {
                    Thickness[index] = MaxThickness[index];
                }
            } else
            {
                if (Thickness[index] > 0)
                {
                    Thickness[index] -= MaxThickness[index] * (float)delta;
                } else
                {
                    Thickness[index] = 0;
                }
            }
        }
    }
}
