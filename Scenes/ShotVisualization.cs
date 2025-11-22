using Godot;
using MarkOfCain.Scripts;
using System;

public partial class ShotVisualization : Control
{
    [Export]
    public Player playerInstance;
    [Export]
    public BulletField fieldInstance;
    [Export]
    public SubViewport visualizerViewport;
    [Export]
    public TextureRect finalImage;
    [Export]
    public IconCounter powerCounter;

    double shotUpgradeTimer = 0;

    public override void _Ready()
    {
        //GD.Print("Entering");
        playerInstance.Setup(0, OnBulletSpawnRequest, OnLaserSpawnRequest);
        SwitchProcess(false);
    }

    public override void _Process(double delta)
    {
        //GD.Print("Processing");
        shotUpgradeTimer += delta;
        if (shotUpgradeTimer >= GlobalVariables.frame * 60)
        {
            playerInstance.Power += 20;
            if (playerInstance.Power > 100)
            {
                playerInstance.Power = 0;
            }
            shotUpgradeTimer = 0;
            powerCounter.targetDisplayedIcons = (int)playerInstance.Power;
        }
    }

    public void ReloadShotType(int shotType)
    {
        //GD.Print("Reloading shot type to " + shotType);
        playerInstance.Deactivate(OnBulletSpawnRequest, OnLaserSpawnRequest);
        playerInstance.Setup(shotType, OnBulletSpawnRequest, OnLaserSpawnRequest);

        shotUpgradeTimer = 0;
        powerCounter.targetDisplayedIcons = (int)playerInstance.Power;
    }

    public void SwitchProcess(bool process)
    {
        //SetProcess(Visible);
        if (!process)
        {
            //GD.Print($"Unprocesing ({Name})");
            //GD.Print($"Counter: {unprocessCounter}");
            //unprocessCounter++;
            //GD.Print($"New counter: {unprocessCounter}");
            visualizerViewport.SetProcess(false);
            fieldInstance.ClearScreen();
            fieldInstance.QueueRedraw();
            fieldInstance.SetProcess(false);
            playerInstance.SetProcess(false);
            //RemoveChild(visualizerViewport);
            //finalImage.Texture = null;
        } else
        {
            //GD.Print($"Processing ({Name})");
            //GD.Print($"Counter: {processCounter}");
            //processCounter++;
            //GD.Print($"New counter: {processCounter}");
            visualizerViewport.SetProcess(true);
            fieldInstance.SetProcess(true);
            playerInstance.SetProcess(true);
            //AddChild(visualizerViewport);
            //finalImage.Texture = visualizerViewport.GetTexture();
        }
    }

    public void OnBulletSpawnRequest(object sender, SpawnBullet e)
    {
        fieldInstance.AddProjectile(e.posX, e.posY, e.rotation, e.sprite, e.shape, e.speed, e.behavior, e.int1, e.int2,
            e.float1, e.float2, e.float3, e.spriteColor, e.spriteRotation, e.playerProjectile, e.transparency, e.penetrate);
    }

    public void OnLaserSpawnRequest(object sender, SpawnLaser e)
    {
        fieldInstance.AddLaser(e.posX, e.posY, e.rotation, e.sprite, e.maxTime, e.behavior,
            e.float1, e.float2, e.float3, e.spriteColor, e.playerProjectile,
            e.transparency, e.thickness);
    }
}
