using Godot;
using MarkOfCain.Resources;
using MarkOfCain.Scripts;
using System;

public partial class Main : Node
{
    StageScript currentStageScript;
    BulletField BulletField;
    Ui userInterface;
    public static GlobalVariables globals;
    [Signal]
    public delegate void UpdateFPSEventHandler();
    [Signal]
    public delegate void UpdateBulletsEventHandler(int bullets);
    [Signal]
    public delegate void PauseEventHandler(bool paused);

    public override void _Ready()
    {
        globals = GetNode<GlobalVariables>("/root/GlobalVariables");
        BulletField = GetNode<BulletField>("Game");
        BulletField.BulletGraze += OnBulletGrazed;
        BulletField.ItemGet += OnItemCollection;
        userInterface = GetNode<Ui>("UI");
        userInterface.ConnectToMain(StartGame, ExitGame, () => { FinishGame(false); }, RestartGame, 
            () => { PauseGame(false); });

        Pause += (paused) => {
            if (paused)
            {
                userInterface.SwitchScreen(UiGroups.Pause);
            } else
            {
                userInterface.SwitchScreen(UiGroups.Gameplay);
            }
        };

        // Connect bullet counter
        GetNode<Timer>("Timer").Timeout += userInterface.UpdateFps;
        BulletField.SetProcess(false);
        //StartGame();
    }

    public override void _Process(double delta)
    {
        if (globals.running && currentStageScript != null)
        {
            if (!globals.paused)
            {
                foreach (double key in currentStageScript.spawnData.Keys)
                {
                    // The dictionary is already ordered, if at any moment the key is bigger than the time, it means it's
                    // in the future, and any consequent key will also be in the future, so stopping the loop saves time
                    if (key > globals.deltaTimer) break;

                    foreach (EnemyData enemy in currentStageScript.spawnData[key])
                    {
                        SpawnEnemy(enemy);
                    }

                    currentStageScript.spawnData.Remove(key);
                }
            }

            if (Input.IsActionJustPressed("ui_cancel"))
            {
                if (globals.paused)
                {
                    PauseGame(false);
                } else
                {
                    PauseGame(true);
                }
            }
        }

        userInterface.UpdateBullets(BulletField.GetTotalBullets());
        //GetNode<Label>("UI/Label").Text = $"Bullets: {BulletField.TotalProjectiles}";
    }

    public void StartGame(int shotType = 0)
    {
        PauseGame(false);
        globals.SwitchRunningRestartTimer(true);
        globals.ResetStageRecords();
        GlobalVariables.playerScene.Position = BulletField.BulletBoundaries.Position + 
            (BulletField.BulletBoundaries.Size * new Vector2(0, 0.5f));
        GlobalVariables.playerScene.PlayerHit += DeleteBulletSignalBridge;
        GlobalVariables.playerScene.PlayerGraze += GrazeBulletSignalBridge;
        GlobalVariables.playerScene.PlayerItemActivate += ItemActivateSignalBridge;
        GlobalVariables.playerScene.PlayerItemCollect += ItemCollectSigalBridge;
        GlobalVariables.playerScene.PlayerPowerChange += OnPowerChange;
        GlobalVariables.playerScene.PlayerHit += OnPlayerHit;
        GlobalVariables.playerScene.Setup(shotType, OnBulletSpawnRequest, OnLaserSpawnRequest);
        globals.shotType = shotType;

        BulletField.AddChild(GlobalVariables.playerScene);

        currentStageScript = new StageScript();

        userInterface.UpdateBomb(GlobalVariables.playerScene.bombs);
        userInterface.UpdateLife(GlobalVariables.playerScene.lives);
        BulletField.SetProcess(true);
    }

    public void PauseGame(bool pause)
    {
        //GD.Print("Previous paused state: " + globals.paused);
        globals.SetPause(pause);
        EmitSignal(SignalName.Pause, pause);
        BulletField.GetTree().Paused = pause;
        /*BulletField.SetProcess(!globals.paused);
        foreach (Node child in BulletField.GetChildren())
        {
            child.SetProcess(!globals.paused);
        }*/
        //GD.Print("New paused state" + globals.paused);
    }

    public void RestartGame()
    {
        int previousShotType = globals.shotType;
        FinishGame();
        StartGame(previousShotType);
    }

    public void FinishGame(bool credits = false)
    {
        PauseGame(false);
        globals.SwitchRunningRestartTimer(false);
        GlobalVariables.playerScene.PlayerHit -= DeleteBulletSignalBridge;
        GlobalVariables.playerScene.PlayerGraze -= GrazeBulletSignalBridge;
        GlobalVariables.playerScene.PlayerItemActivate -= ItemActivateSignalBridge;
        GlobalVariables.playerScene.PlayerItemCollect -= ItemCollectSigalBridge;
        GlobalVariables.playerScene.PlayerPowerChange -= OnPowerChange;
        GlobalVariables.playerScene.PlayerHit -= OnPlayerHit;
        GlobalVariables.playerScene.Deactivate(OnBulletSpawnRequest, OnLaserSpawnRequest);

        BulletField.RemoveChild(GlobalVariables.playerScene);
        foreach (Node child in BulletField.GetChildren())
        {
            child.QueueFree();
        }
        BulletField.ClearScreen();
        BulletField.QueueRedraw();
        BulletField.SetProcess(false);
    }

    public void ExitGame()
    {
        GetTree().Quit();
    }

    public void IncreaseScoreAndUpdate(int score)
    {
        globals.currentStageScore += score;
        userInterface.UpdateScore(globals.GetTotalScore());
    }

    public void EnemyDeath(Vector2 position, int score, int item)
    {
        IncreaseScoreAndUpdate(score);
        if (item == (int)ItemType.None) return;
        for (int i = 0; i < globals.currentStage; i++)
        {
            BulletField.AddItem(position.X, position.Y,
                Vector2.Right.Rotated(GlobalVariables.rand.RandfRange(0, Mathf.Tau)) * 180,
                item);
        }
    }

    public void GrazeBulletSignalBridge(Rid area)
    {
        //GD.Print("Bullet entered graze queue");
        BulletField.QueueBulletGraze(area);
        BulletField.QueueLaserGraze(area);
    }

    private void OnBulletGrazed()
    {
        //GD.Print("Bullet successfully grazed");
        IncreaseScoreAndUpdate(1000);
        globals.currentStageGraze++;
        userInterface.UpdateGraze(globals.currentStageGraze);
    }

    private void ItemCollectSigalBridge(Rid area)
    {
        BulletField.QueueItemCollection(area);
    }

    private void ItemActivateSignalBridge(Rid area)
    {
        BulletField.QueueItemActivation(area);
    }

    private void OnItemCollection(int type)
    {
        switch(type)
        {
            case (int)ItemType.BombItem:
                //GD.Print("Increased bomb count");
                GlobalVariables.playerScene.bombs++;
                userInterface.UpdateBomb(GlobalVariables.playerScene.bombs);
                BulletField.AddText("Bomb", GlobalVariables.playerScene.Position);
                break;
            case (int)ItemType.FullItem:
                //GD.Print("Full power");
                GlobalVariables.playerScene.power = Player.maxPower;
                BulletField.AddText("Full Power", GlobalVariables.playerScene.Position);
                break;
            case (int)ItemType.PowerItem:
                //GD.Print("Power increase");
                GlobalVariables.playerScene.power += 1f;
                break;
            case (int)ItemType.LifeItem:
                //GD.Print("Increased life count");
                GlobalVariables.playerScene.lives++;
                userInterface.UpdateLife(GlobalVariables.playerScene.lives);
                BulletField.AddText("Life Up", GlobalVariables.playerScene.Position);
                break;
            case (int)ItemType.PointItem:
            default:
                int finalScore = (int)(100 * GlobalVariables.playerScene.Position.X);
                IncreaseScoreAndUpdate(finalScore);
                BulletField.AddText(finalScore, GlobalVariables.playerScene.Position);
                break;
        }
    }

    private void OnPowerChange(float newPower)
    {
        userInterface.UpdatePower((int)newPower);
    }

    private void OnPlayerHit(bool miss, Rid area, int priority)
    {
        if (miss)
        {
            userInterface.UpdateLife(GlobalVariables.playerScene.lives);
        }
    }

    // Enemies
    public void DeleteBulletSignalBridge(Rid area, int priority)
    {
        BulletField.QueueBulletDeletion(area, priority);
    }

    // Player
    public void DeleteBulletSignalBridge(bool miss, Rid area, int priority)
    {
        BulletField.QueueBulletDeletion(area, priority);
    }

    public void OnBulletSpawnRequest(object sender, SpawnBullet e)
    {
        //GD.Print($"Spawning bullet at X: {e.posX} Y: {e.posY}");
        BulletField.AddProjectile(e.posX, e.posY, e.rotation, e.sprite, e.shape, e.speed, e.behavior, e.int1, e.int2, 
            e.float1, e.float2, e.float3, e.spriteColor, e.spriteRotation, e.playerProjectile, e.transparency, e.penetrate);
    }

    public void OnLaserSpawnRequest(object sender, SpawnLaser e)
    {
        BulletField.AddLaser(e.posX, e.posY, e.rotation, e.sprite, e.maxTime, e.behavior, 
            e.float1, e.float2, e.float3, e.spriteColor, e.playerProjectile, 
            e.transparency, e.thickness);
    }

    public void SpawnEnemy(EnemyData data)
    {
        Enemy enemyInstance = (Enemy)GD.Load<PackedScene>("res://Scenes/Enemy.tscn").Instantiate();
        enemyInstance.Initialize(data, OnBulletSpawnRequest, OnLaserSpawnRequest);
        enemyInstance.EnemyHit += DeleteBulletSignalBridge;
        enemyInstance.EnemyKilled += EnemyDeath;
        enemyInstance.spawnEnemyCallback += SpawnEnemy;
        BulletField.AddChild(enemyInstance);
        //GD.Print($"Spawning enemy ({data.boss})");
    }
}
