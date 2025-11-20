using Godot;
using MarkOfCain.Behaviors;
using System;
using System.Collections.Generic;

namespace MarkOfCain.Scripts
{
    public enum BulletAIs
    {
        None, 
        Bounce
    }

    public enum LaserAIs
    {
        None, 
        Player
    }

    public enum Shapes
    {
        SmallCircle, 
        Circle,
        BigCircle,
        PlayerProjectile, 
        ItemHitbox
    }

    public class SpawnLaser : EventArgs
    {
        public float posX;
        public float posY;
        public float rotation;
        public int sprite;
        public float transparency;
        public int behavior;
        public float float1;
        public float float2;
        public float float3;
        public int spriteColor;
        public bool playerProjectile;
        public float maxTime;
        public float thickness;

        public SpawnLaser(float posX, float posY, float rotation, int sprite, int behavior = 0, 
            float float1 = 0, float float2 = 0, float float3 = 0, int spriteColor = 0,
            bool playerProjectile = false, float transparency = 1, float thickness = 12, 
            float maxTime = 60)
        {
            this.posX = posX;
            this.posY = posY;
            this.rotation = rotation;
            this.sprite = sprite;
            this.behavior = behavior;
            this.float1 = float1;
            this.float2 = float2;
            this.float3 = float3;
            this.spriteColor = spriteColor;
            this.playerProjectile = playerProjectile;
            this.transparency = transparency;
            this.thickness = thickness;
            this.maxTime = maxTime;
        }
    }

    public class SpawnBullet : EventArgs
    {
        public float posX;
        public float posY;
        public float rotation;
        public int sprite;
        public int shape;
        public float transparency;
        public float speed;
        public int behavior;
        public int int1;
        public int int2;
        public float float1;
        public float float2;
        public float float3;
        public int spriteColor;
        public float spriteRotation;
        public bool playerProjectile;
        public int penetrate;

        public SpawnBullet(float posX, float posY, float rotation, int sprite, int shape,
            float speed = 0, int behavior = 0, int int1 = 0, int int2 = 0, float float1 = 0,
            float float2 = 0, float float3 = 0, int spriteColor = 0, float spriteRotation = 0, 
            bool playerProjectile = false, float transparency = 1, int penetrate = 0)
        {
            this.posX = posX;
            this.posY = posY;
            this.rotation = rotation;
            this.sprite = sprite;
            this.shape = shape;
            this.speed = speed;
            this.behavior = behavior;
            this.int1 = int1;
            this.int2 = int2;
            this.float1 = float1;
            this.float2 = float2;
            this.float3 = float3;
            this.spriteColor = spriteColor;
            this.spriteRotation = spriteRotation;
            this.playerProjectile = playerProjectile;
            this.transparency = transparency;
            this.penetrate = penetrate;
        }
    }

    public partial class BulletField : Node2D
    {
        [Signal]
        public delegate void BulletGrazeEventHandler();
        [Signal]
        public delegate void ItemGetEventHandler(int type);

        [Export]
        public Player GamePlayer = null;
        [Export]
        public SubUi SubUi = null;
        [Export]
        public Rect2 BulletBoundaries = new Rect2();

        static BulletBehavior[] bulletBehaviors = new[] { new BulletBehavior(), new BounceBullet() };
        static LaserBehavior[] laserBehaviors = new[] { new LaserBehavior(), new PlayerLaserBehavior() };

        private DrawHelper drawHelper = new DrawHelper();

        public int PlayerLasers = 0;
        public int TotalLasers = 0;

        public List<Rid> LaserShapes = new();
        public List<Rid> LaserCollisionRids = new();
        public List<float> LaserFloat1s = new();
        public List<float> LaserFloat2s = new();
        public List<float> LaserFloat3s = new();
        public List<int> LaserBehaviors = new();
        public List<float> LaserPositionsX = new();
        public List<float> LaserPositionsY = new();
        public List<float> LaserRotations = new();
        public List<int> LaserSprites = new();
        public List<int> LaserSpriteColors = new();
        public List<float> LaserTransparencies = new();
        public List<float> LaserGrazeTimer = new();
        public List<float> LaserMaxTime = new();
        public List<float> LaserTime = new();
        public List<float> LaserMaxThickness = new();
        public List<float> LaserThickness = new();

        public List<Rid> LaserDeletionQueue = new();
        public List<Rid> LaserGrazeQueue = new();

        public int PlayerProjectiles = 0;
        public int TotalProjectiles = 0;
        public Rid[] CollisionShapes;

        public List<Rid> CollisionRids = new();
        public List<int> Int1s = new();
        public List<int> Int2s = new();
        public List<float> Float1s = new();
        public List<float> Float2s = new();
        public List<float> Float3s = new();
        public List<int> Behaviors = new();
        public List<float> PositionsX = new();
        public List<float> PositionsY = new();
        public List<float> Speeds = new();
        public List<float> Rotations = new();
        public List<int> Sprites = new();
        public List<int> SpriteColors = new();
        public List<float> SpritesRotations = new();
        public List<float> Transparencies = new();
        public List<int> Penetrations = new();
        public List<bool> Grazed = new();

        public Dictionary<Rid, int> AreaDeletionQueue = new();
        public List<Rid> BulletGrazeQueue = new();

        public int ItemCount = 0;

        public List<Rid> ItemCollisionRids = new();
        public List<float> ItemPositionsX = new();
        public List<float> ItemPositionsY = new();
        public List<Vector2> ItemVelocity = new();
        public List<int> ItemTypes = new();
        public List<bool> ItemActivated = new();
        public List<float> ItemTime = new();

        public List<Rid> ItemActivationQueue = new();
        public List<Rid> ItemCollectionQueue = new();

        public override void _Ready()
        {
            CollisionShapes = [
                PhysicsServer2D.CircleShapeCreate(), PhysicsServer2D.CircleShapeCreate(),
                PhysicsServer2D.CircleShapeCreate(), PhysicsServer2D.RectangleShapeCreate(),
                PhysicsServer2D.CircleShapeCreate()
                ];

            PhysicsServer2D.ShapeSetData(CollisionShapes[0], 6f);
            PhysicsServer2D.ShapeSetData(CollisionShapes[1], 12f);
            PhysicsServer2D.ShapeSetData(CollisionShapes[2], 20f);
            PhysicsServer2D.ShapeSetData(CollisionShapes[3], new Vector2(20, 20));
            PhysicsServer2D.ShapeSetData(CollisionShapes[4], 8f);

            if (GamePlayer == null)
            {
                GamePlayer = GlobalVariables.playerScene;
            }

            drawHelper.Init();
        }

        public int GetTotalBullets()
        {
            return TotalProjectiles + TotalLasers;
        }

        public override void _Process(double delta)
        {
            //GD.Print($"{Name}'s bullet Count: {GetTotalBullets()}");
            BulletLoop(delta);

            // Lasers
            LaserLoop(delta);

            // Items
            ItemLoop(delta);

            QueueRedraw();
        }

        private void BulletLoop(double delta)
        {
            for (int i = 0; i < TotalProjectiles; i++)
            {
                Vector2 velocity = Vector2.FromAngle(Rotations[i]) * Speeds[i] * (float)delta;
                PositionsX[i] += velocity.X;
                PositionsY[i] += velocity.Y;

                Transform2D transform = Transform2D.Identity;
                transform.Origin = new Vector2(PositionsX[i], PositionsY[i]);

                //GD.Print("Bullet: " + transform);
                
                PhysicsServer2D.BodySetState(
                    CollisionRids[i], PhysicsServer2D.BodyState.Transform, transform);

                if (AreaDeletionQueue.Keys.Contains(CollisionRids[i]) &&
                    Penetrations[i] <= AreaDeletionQueue[CollisionRids[i]])
                {
                    DeleteProjectile(i);
                    i--;
                    continue;
                }

                bulletBehaviors[Behaviors[i]].AI(ref PositionsX, ref PositionsY, ref Rotations,
                    ref Speeds, ref Int1s, ref Int2s, ref Float1s, ref Float2s,
                    ref Float3s, ref SpritesRotations, i, GamePlayer, BulletBoundaries, delta);

                if (PositionsX[i] >= BulletBoundaries.Size.X + 50 ||
                    PositionsX[i] <= BulletBoundaries.Position.X - 50 ||
                    PositionsY[i] >= BulletBoundaries.Size.Y + 50 ||
                    PositionsY[i] <= BulletBoundaries.Position.Y - 50)
                {
                    DeleteProjectile(i);
                    i--;
                    continue;
                }

                if (BulletGrazeQueue.Contains(CollisionRids[i]) && !Grazed[i])
                {
                    Grazed[i] = true;
                    EmitSignal(SignalName.BulletGraze);
                }
            }

            AreaDeletionQueue.Clear();
            BulletGrazeQueue.Clear();
        }

        public void LaserLoop(double delta)
        {
            for (int i = 0; i < TotalLasers; i++)
            {
                Transform2D transform = Transform2D.Identity;
                transform.Origin = new Vector2(LaserPositionsX[i], LaserPositionsY[i]);

                //GD.Print("Rotation: " + LaserRotations[i]);
                Rect2 shapeData = new Rect2(0, 0, 
                    new Vector2(LaserThickness[i] > 0 ? 800 : 0, 0).Rotated(LaserRotations[i]));
                
                PhysicsServer2D.BodySetState(
                    LaserCollisionRids[i], PhysicsServer2D.BodyState.Transform, transform);
                PhysicsServer2D.ShapeSetData(LaserShapes[i], shapeData);

                if (LaserDeletionQueue.Contains(LaserCollisionRids[i]))
                {
                    DeleteLaser(i);
                    i--;
                    continue;
                }

                if (LaserTime[i] >= LaserMaxTime[i])
                {
                    DeleteLaser(i);
                    i--;
                    continue;
                }

                laserBehaviors[LaserBehaviors[i]].AI(ref LaserPositionsX, ref LaserPositionsY, ref LaserRotations, 
                    ref LaserFloat1s, ref LaserFloat2s, ref LaserFloat3s, ref LaserThickness, ref LaserMaxThickness, 
                    ref LaserTime, ref LaserMaxTime, i, GamePlayer, BulletBoundaries, delta);

                if (LaserGrazeQueue.Contains(LaserCollisionRids[i]) && LaserGrazeTimer[i] <= 0)
                {
                    LaserGrazeTimer[i] = (float)(GlobalVariables.frame * 10);
                    EmitSignal(SignalName.BulletGraze);
                }

                LaserTime[i] += (float)delta;
                LaserGrazeTimer[i] -= (float)delta;
            }

            LaserDeletionQueue.Clear();
            LaserGrazeQueue.Clear();
        }

        public void ItemLoop(double delta)
        {
            for (int i = 0; i < ItemCount; i++)
            {
                ItemPositionsX[i] += ItemVelocity[i].X * (float)delta;
                ItemPositionsY[i] += ItemVelocity[i].Y * (float)delta;

                //GD.Print("Item Process Layer: " + PhysicsServer2D.BodyGetCollisionLayer(ItemCollisionRids[i]));
                //GD.Print("Item Process Mask: " + PhysicsServer2D.BodyGetCollisionMask(ItemCollisionRids[i]));
                Transform2D transform = Transform2D.Identity;
                transform.Origin = new Vector2(ItemPositionsX[i], ItemPositionsY[i]);

                //GD.Print("Bullet: " + transform);

                PhysicsServer2D.BodySetState(
                    ItemCollisionRids[i], PhysicsServer2D.BodyState.Transform, transform);

                if (ItemPositionsY[i] > BulletBoundaries.Size.Y)
                {
                    ItemPositionsY[i] = BulletBoundaries.Size.Y;
                }

                if (ItemPositionsY[i] < BulletBoundaries.Position.Y)
                {
                    ItemPositionsY[i] = BulletBoundaries.Position.Y;
                }

                if (ItemPositionsX[i] > BulletBoundaries.Size.X)
                {
                    ItemPositionsX[i] = BulletBoundaries.Size.X;
                }

                if (ItemPositionsX[i] <= BulletBoundaries.Position.X - 50)
                {
                    DeleteItem(i);
                    i--;
                    continue;
                }

                if (ItemCollectionQueue.Contains(ItemCollisionRids[i]))
                {
                    EmitSignal(SignalName.ItemGet, ItemTypes[i]);
                    DeleteItem(i);
                    i--;
                    continue;
                }

                if (ItemActivationQueue.Contains(ItemCollisionRids[i]))
                {
                    ItemActivated[i] = true;
                }

                if (ItemActivated[i])
                {
                    ItemVelocity[i] = new Vector2(ItemPositionsX[i], 
                        ItemPositionsY[i]).DirectionTo(GamePlayer.Position) * 280;
                }
                else if (ItemTime[i] >= GlobalVariables.frame * 12)
                {
                    ItemVelocity[i] = Vector2.Left * 80;
                }

                ItemTime[i] += (float)delta;
            }

            ItemCollectionQueue.Clear();
            ItemActivationQueue.Clear();
        }

        public void ClearScreen()
        {
            for (int i = 0; i < TotalProjectiles; i++)
            {
                DeleteProjectile(i);
                i--;
            }
            AreaDeletionQueue.Clear();
            BulletGrazeQueue.Clear();

            for (int i = 0; i < TotalLasers; i++)
            {
                DeleteLaser(i);
                i--;
            }
            LaserDeletionQueue.Clear();
            LaserGrazeQueue.Clear();

            for (int i = 0; i < ItemCount; i++)
            {
                DeleteItem(i);
                i--;
            }
            ItemCollectionQueue.Clear();
            ItemActivationQueue.Clear();

            SubUi?.Clear();
        }

        public override void _Draw()
        {
            for (int i = 0; i < ItemCount; i++)
            {
                Vector2 pos = new Vector2((int)ItemPositionsX[i], (int)ItemPositionsY[i]);
                Vector2 offset = drawHelper.GetItemTextureOffset(ItemTypes[i]);

                DrawSetTransform(pos);

                DrawTexture(drawHelper.GetItemTexture(ItemTypes[i]), -offset);
            }

            for (int i = 0; i < TotalLasers; i++)
            {
                Vector2 pos = new Vector2((int)LaserPositionsX[i], (int)LaserPositionsY[i]);

                Vector2 offset = drawHelper.GetTextureOffset(LaserSprites[i]);
                Texture2D laserTexture = drawHelper.GetAtlasTexture(LaserSprites[i], LaserSpriteColors[i]);
                Texture2D laserStartTexture = drawHelper.GetAtlasTexture(LaserSprites[i], LaserSpriteColors[i]);
                Color modulate = new Color(1, 1, 1, LaserTransparencies[i]);
                Vector2 direction = Vector2.Right.Rotated(LaserRotations[i]);
                float visualRotation = LaserRotations[i] - (Mathf.Pi / 2f);

                Transform2D startTransform = new Transform2D(visualRotation,
                    new Vector2(Mathf.Clamp(LaserThickness[i] / LaserMaxThickness[i], 0.08f, 1f), 1), 0, pos);
                DrawSetTransformMatrix(startTransform);

                DrawTexture(drawHelper.GetAtlasTexture((int)Scripts.Sprites.LaserStart, LaserSpriteColors[i]),
                    -drawHelper.GetTextureOffset((int)Scripts.Sprites.LaserStart), modulate);

                for (float k = offset.Y * 2; k < offset.Y * 1600; k += offset.Y * 2)
                {
                    Vector2 currentPos = pos + (direction * k);

                    if (currentPos.X < BulletBoundaries.Position.X - offset.X ||
                        currentPos.X > BulletBoundaries.Size.X + offset.X ||
                        currentPos.Y < BulletBoundaries.Position.Y - offset.Y ||
                        currentPos.Y > BulletBoundaries.Size.Y + offset.Y)
                    {
                        break;
                    }

                    Transform2D transform = new Transform2D(visualRotation,
                        new Vector2(Mathf.Clamp(LaserThickness[i] / LaserMaxThickness[i], 0.08f, 1f), 1), 0, currentPos);
                    DrawSetTransformMatrix(transform);

                    DrawTexture(laserTexture, -offset, modulate);
                }
            }

            for (int i = 0; i < TotalProjectiles; i++)
            {
                Vector2 pos = new Vector2((int)PositionsX[i], (int)PositionsY[i]);
                Vector2 offset = drawHelper.GetTextureOffset(Sprites[i]);

                DrawSetTransform(pos, SpritesRotations[i] + Mathf.Pi * 3f / 2f);

                DrawTexture(drawHelper.GetAtlasTexture(Sprites[i], SpriteColors[i]), 
                    -offset, new Color(1, 1, 1, Transparencies[i]));
            }
        }

        public void QueueBulletDeletion(Rid area, int priority = 0)
        {
            if (!AreaDeletionQueue.Keys.Contains(area))
            {
                AreaDeletionQueue.Add(area, priority);
            }
        }

        public void QueueBulletGraze(Rid bullet)
        {
            if (!BulletGrazeQueue.Contains(bullet))
            {
                BulletGrazeQueue.Add(bullet);
            }
        }

        public void QueueLaserDeletion(Rid area)
        {
            if (!LaserDeletionQueue.Contains(area))
            {
                LaserDeletionQueue.Add(area);
            }
        }

        public void QueueLaserGraze(Rid laser)
        {
            if (!LaserGrazeQueue.Contains(laser))
            {
                LaserGrazeQueue.Add(laser);
            }
        }

        public void QueueItemActivation(Rid item)
        {
            if (!ItemActivationQueue.Contains(item))
            {
                ItemActivationQueue.Add(item);
            }
        }

        public void QueueItemCollection(Rid item)
        {
            if (!ItemCollectionQueue.Contains(item))
            {
                ItemCollectionQueue.Add(item);
            }
        }

        public void AddProjectile(float posX, float posY, float rotation, int sprite, int shape, 
            float speed = 0, int behavior = 0, int int1 = 0, int int2 = 0, float float1 = 0, 
            float float2 = 0, float float3 = 0, int spriteColor = 0, float spriteRotation = 0, 
            bool playerProjectile = false, float transparency = 1, int penetrate = 0)
        {
            int index = playerProjectile ? 0 : PlayerProjectiles;

            PositionsX.Insert(index, posX);
            PositionsY.Insert(index, posY);
            Rotations.Insert(index, rotation + Mathf.Pi);
            Sprites.Insert(index, sprite);
            SpriteColors.Insert(index, spriteColor);
            SpritesRotations.Insert(index, spriteRotation);
            Transparencies.Insert(index, transparency);
            Speeds.Insert(index, speed);
            Behaviors.Insert(index, behavior);
            Int1s.Insert(index, int1);
            Int2s.Insert(index, int2);
            Float1s.Insert(index, float1);
            Float2s.Insert(index, float2);
            Float3s.Insert(index, float3);
            Penetrations.Insert(index, penetrate);
            Grazed.Insert(index, false);

            Rid area = PhysicsServer2D.BodyCreate();
            CollisionRids.Insert(index, area);
            PhysicsServer2D.BodySetSpace(area, GetWorld2D().Space);
            PhysicsServer2D.BodyAddShape(area, CollisionShapes[(int)shape]);
            //Callable callable = new Callable(this, "OnCollision");
            //PhysicsServer2D.AreaSetAreaMonitorCallback(area, callable);

            if (playerProjectile)
            {
                PhysicsServer2D.BodySetCollisionLayer(area, 1);
                PhysicsServer2D.BodySetCollisionMask(area, 2);
                PlayerProjectiles++;
            } else
            {
                PhysicsServer2D.BodySetCollisionLayer(area, 2);
                PhysicsServer2D.BodySetCollisionMask(area, 1);
            }

            //GD.Print("Collision Mask: " + PhysicsServer2D.BodyGetCollisionMask(body));
            //GD.Print("Collision Layer: " + PhysicsServer2D.BodyGetCollisionLayer(body));

            Transform2D transform = Transform2D.Identity;
            transform.Origin = new Vector2(posX, posY);
            PhysicsServer2D.BodySetState(area, PhysicsServer2D.BodyState.Transform, transform);

            TotalProjectiles++;
        }

        public void OnCollision(int collisionEvent, Rid area, int instanceID, int areaShape, int selfShape)
        {
        }

        public void DeleteProjectile(int index)
        {
            if (index < PlayerProjectiles) PlayerProjectiles--;

            // GD.Print($"Bullet deleted at X: {PositionsX[index]} Y: {PositionsY[index]}");

            PositionsX.RemoveAt(index);
            PositionsY.RemoveAt(index);
            Rotations.RemoveAt(index);
            Sprites.RemoveAt(index);
            SpriteColors.RemoveAt(index);
            SpritesRotations.RemoveAt(index);
            Transparencies.RemoveAt(index);
            Speeds.RemoveAt(index);
            Behaviors.RemoveAt(index);
            Int1s.RemoveAt(index);
            Int2s.RemoveAt(index);
            Float1s.RemoveAt(index);
            Float2s.RemoveAt(index);
            Float3s.RemoveAt(index);
            Penetrations.RemoveAt(index);
            Grazed.RemoveAt(index);

            PhysicsServer2D.FreeRid(CollisionRids[index]);
            CollisionRids.RemoveAt(index);

            TotalProjectiles--;
        }

        public void AddLaser(float posX, float posY, float rotation, int sprite, float maxTime,
            int behavior = 0, float float1 = 0, float float2 = 0, float float3 = 0, 
            int spriteColor = 0, bool playerProjectile = false, float transparency = 1, 
            float thickness = 12)
        {
            if (posX < BulletBoundaries.Position.X || posX > BulletBoundaries.Size.X ||
                posY < BulletBoundaries.Position.Y || posY > BulletBoundaries.Size.Y)
            {
                //GD.Print("Laser position incorrect, not creating.");
                return;
            }

            int index = playerProjectile ? 0 : PlayerLasers;

            LaserPositionsX.Insert(index, posX);
            LaserPositionsY.Insert(index, posY);
            LaserRotations.Insert(index, rotation + Mathf.Pi);
            LaserSprites.Insert(index, sprite);
            LaserSpriteColors.Insert(index, spriteColor);
            LaserTransparencies.Insert(index, transparency);
            LaserBehaviors.Insert(index, behavior);
            LaserFloat1s.Insert(index, float1);
            LaserFloat2s.Insert(index, float2);
            LaserFloat3s.Insert(index, float3);
            LaserGrazeTimer.Insert(index, 0);
            LaserMaxTime.Insert(index, maxTime);
            LaserTime.Insert(index, 0);
            LaserMaxThickness.Insert(index, thickness);
            LaserThickness.Insert(index, 0);

            Rid area = PhysicsServer2D.BodyCreate();
            Rid shape = PhysicsServer2D.SegmentShapeCreate();

            Rect2 shapeData = new Rect2(posX, posY, new Vector2(800, 0).Rotated(rotation));
            //Vector2 direction = Vector2.Right.Rotated(rotation);
            PhysicsServer2D.ShapeSetData(shape, shapeData);

            LaserCollisionRids.Insert(index, area);
            LaserShapes.Insert(index, shape);

            PhysicsServer2D.BodySetSpace(area, GetWorld2D().Space);
            PhysicsServer2D.BodyAddShape(area, shape);

            if (playerProjectile)
            {
                PhysicsServer2D.BodySetCollisionLayer(area, 1);
                PhysicsServer2D.BodySetCollisionMask(area, 2);
                PlayerLasers++;
            }
            else
            {
                PhysicsServer2D.BodySetCollisionLayer(area, 2);
                PhysicsServer2D.BodySetCollisionMask(area, 1);
            }

            Transform2D transform = new Transform2D(LaserRotations[index], new Vector2(posX, posY));
            //PhysicsServer2D.BodySetState(area, PhysicsServer2D.BodyState.Transform, transform);

            TotalLasers++;
        }

        public void DeleteLaser(int index)
        {
            if (index < PlayerLasers) PlayerLasers--; 
            
            LaserPositionsX.RemoveAt(index);
            LaserPositionsY.RemoveAt(index);
            LaserRotations.RemoveAt(index);
            LaserSprites.RemoveAt(index);
            LaserSpriteColors.RemoveAt(index);
            LaserTransparencies.RemoveAt(index);
            LaserBehaviors.RemoveAt(index);
            LaserFloat1s.RemoveAt(index);
            LaserFloat2s.RemoveAt(index);
            LaserFloat3s.RemoveAt(index);
            LaserGrazeTimer.RemoveAt(index);
            LaserMaxTime.RemoveAt(index);
            LaserTime.RemoveAt(index);
            LaserMaxThickness.RemoveAt(index);
            LaserThickness.RemoveAt(index);

            PhysicsServer2D.FreeRid(LaserCollisionRids[index]);
            PhysicsServer2D.FreeRid(LaserShapes[index]);
            LaserCollisionRids.RemoveAt(index);
            LaserShapes.RemoveAt(index);

            TotalLasers--;
        }

        public void AddItem(float posX, float posY, Vector2 velocity, int itemType)
        {
            ItemPositionsX.Add(posX);
            ItemPositionsY.Add(posY);
            ItemVelocity.Add(velocity);
            ItemTypes.Add(itemType);
            ItemActivated.Add(false);
            ItemTime.Add(0);

            Rid area = PhysicsServer2D.BodyCreate();
            ItemCollisionRids.Add(area);
            PhysicsServer2D.BodySetSpace(area, GetWorld2D().Space);
            PhysicsServer2D.BodyAddShape(area, CollisionShapes[(int)Shapes.ItemHitbox]);

            PhysicsServer2D.BodySetCollisionLayer(area, 4);
            PhysicsServer2D.BodySetCollisionMask(area, 1);

            Transform2D transform = Transform2D.Identity;
            transform.Origin = new Vector2(posX, posY);
            PhysicsServer2D.BodySetState(area, PhysicsServer2D.BodyState.Transform, transform);

            //GD.Print("Item Create Layer: " + PhysicsServer2D.BodyGetCollisionLayer(area));
            //GD.Print("Item Create Mask: " + PhysicsServer2D.BodyGetCollisionMask(area));

            ItemCount++;
        }

        public void DeleteItem(int index)
        {
            ItemPositionsX.RemoveAt(index);
            ItemPositionsY.RemoveAt(index);
            ItemVelocity.RemoveAt(index);
            ItemTypes.RemoveAt(index);
            ItemActivated.RemoveAt(index);
            ItemTime.RemoveAt(index);

            //GD.Print("Item Delete Layer: " + PhysicsServer2D.BodyGetCollisionLayer(ItemCollisionRids[index]));
            //GD.Print("Item Delete Mask: " + PhysicsServer2D.BodyGetCollisionMask(ItemCollisionRids[index]));

            PhysicsServer2D.FreeRid(ItemCollisionRids[index]);
            ItemCollisionRids.RemoveAt(index);

            ItemCount--;
        }

        public void AddText(object text, Vector2 position)
        {
            SubUi?.AddText(text.ToString(), position);
        }

        public override void _ExitTree()
        {
            for (int i = 0; i < TotalProjectiles; i++)
            {
                PhysicsServer2D.FreeRid(CollisionRids[i]);
            }

            for (int i = 0; i < CollisionShapes.Length; i++)
            {
                PhysicsServer2D.FreeRid(CollisionShapes[i]);
            }
        }
    }
}
