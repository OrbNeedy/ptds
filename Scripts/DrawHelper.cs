using Godot;
using System;

namespace MarkOfCain.Scripts
{
    public enum Sprites
    {
        ArrowHead,
        Big,
        Bullet,
        Diamond,
        Explosion,
        Fast, 
        Normal, 
        Small, 
        Laser, 
        LaserStart
    }

    public enum ItemType
    {
        None, 
        BombItem, 
        FullItem, 
        LifeItem, 
        PointItem, 
        PowerItem
    }

    public enum ColorVar
    {
        White, 
        Red, 
        Orange, 
        Yellow, 
        Green, 
        Blue, 
        Indigo, 
        Purple, 
        Black
    }

    public class DrawHelper
    {
        private static AtlasTexture[][] BulletTextures;
        private static Vector2[] BulletTexturesOffset;

        private static AtlasTexture[] ItemTextures;

        public void Init()
        {
            string resPath = "res://Resources/Bullets/";
            AtlasTexture[] arrowHead = [GD.Load<AtlasTexture>(resPath + "ArrowHeadBullet_0.tres")];
            AtlasTexture[] big = [GD.Load<AtlasTexture>(resPath + "BigBullet_0.tres")];
            AtlasTexture[] bullet = [GD.Load<AtlasTexture>(resPath + "Bullet_0.tres")];
            AtlasTexture[] diamond = [GD.Load<AtlasTexture>(resPath + "DiamondBullet_0.tres")];
            AtlasTexture[] explosion = [GD.Load<AtlasTexture>(resPath + "Explosion_0.tres")];
            AtlasTexture[] fast = [GD.Load<AtlasTexture>(resPath + "FastBullet_0.tres")];
            AtlasTexture[] normal = [
                GD.Load<AtlasTexture>(resPath + "NormalBullet_0.tres"), GD.Load<AtlasTexture>(resPath + "NormalBullet_1.tres")
                ];
            AtlasTexture[] small = [GD.Load<AtlasTexture>(resPath + "SmallBullet_0.tres")];
            AtlasTexture[] laser = [
                GD.Load<AtlasTexture>(resPath + "LaserBullet_0.tres"), GD.Load<AtlasTexture>(resPath + "LaserBullet_1.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBullet_2.tres"), GD.Load<AtlasTexture>(resPath + "LaserBullet_3.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBullet_4.tres"), GD.Load<AtlasTexture>(resPath + "LaserBullet_5.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBullet_6.tres"), GD.Load<AtlasTexture>(resPath + "LaserBullet_7.tres"), 
                GD.Load<AtlasTexture>(resPath + "LaserBullet_8.tres")
                ];
            AtlasTexture[] laserStart = [
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_0.tres"), 
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_1.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_2.tres"), 
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_3.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_4.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_5.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_6.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_7.tres"),
                GD.Load<AtlasTexture>(resPath + "LaserBulletStart_8.tres")
                ];

            BulletTextures = [arrowHead, big, bullet, diamond, explosion, fast, normal, small, laser, laserStart];
            BulletTexturesOffset = [
                arrowHead[0].GetSize() * 0.5f, big[0].GetSize() * 0.5f,
                bullet[0].GetSize() * 0.5f, diamond[0].GetSize() * 0.5f, 
                explosion[0].GetSize() * 0.5f, fast[0].GetSize() * 0.5f, 
                normal[0].GetSize() * 0.5f, small[0].GetSize() * 0.5f, 
                laser[0].GetSize() * 0.5f, laserStart[0].GetSize() * 0.5f
            ];

            resPath = "res://Resources/Items/";
            ItemTextures = [
                GD.Load<AtlasTexture>(resPath + "DefaultItem.tres"), GD.Load<AtlasTexture>(resPath + "BombItem.tres"), 
                GD.Load<AtlasTexture>(resPath + "FullItem.tres"), GD.Load<AtlasTexture>(resPath + "LifeItem.tres"), 
                GD.Load<AtlasTexture>(resPath + "PointItem.tres"), GD.Load<AtlasTexture>(resPath + "PowerItem.tres")
                ];
        }

        public Texture2D GetAtlasTexture(int index, int color = 0)
        {
            try
            {
                return BulletTextures[index][color];
            } catch (Exception e)
            {
                GD.PrintErr("Error when getting texture: " + e.Message);
                return BulletTextures[0][0];
            }
        }

        public Texture2D GetItemTexture(int index)
        {
            try
            {
                return ItemTextures[index];
            } catch (Exception e)
            {
                GD.PrintErr("Error when getting item texture: " + e.Message);
                return ItemTextures[0];
            }
        }

        public Vector2 GetTextureOffset(int index)
        {
            try
            {
                return BulletTexturesOffset[index];
            }
            catch (Exception e)
            {
                GD.PrintErr("Error when getting texture offset: " + e.Message);
                return Vector2.Zero;
            }
        }

        public Vector2 GetItemTextureOffset(int index)
        {
            return ItemTextures[0].GetSize() * 0.5f;
        }
    }
}
