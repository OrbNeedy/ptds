using Godot;
using System.Collections.Generic;

public partial class GlobalVariables : Node
{
    // Possibly include a vector to tell enemies and player where to aim
    // Only in case of segments with different orientations
    public const double frame = 1d / 60d;

    public int shotType = 0;
    public static RandomNumberGenerator rand = new();
    public static int vpWidth = 640;
    public static int vpHeight = 400;
    public ulong seed = 0;
    public bool running = false;
    public bool paused = false;
    public uint runTimer = 0;
    public double deltaTimer = 0;
    public static float currentDifficulty = 0f;

    public int currentStage = 1;
    public static Player playerScene;
    public List<int> registeredStageScores = new();
    public int currentStageScore = 0;
    public List<int> registeredStageGraze = new();
    public int currentStageGraze = 0;

    public override void _Ready()
    {
        playerScene = (Player)GD.Load<PackedScene>("res://Scenes/Player.tscn").Instantiate();
        rand.Randomize();
        seed = rand.Seed;
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        //GD.Print("Pause state: " + paused);
        // Premature optimization is the root of all evil
        if (running && !paused)
        {
            runTimer++;
            deltaTimer += delta;
        }
    }

    public void SwitchRunningRestartTimer(bool run)
    {
        running = run;
        runTimer = 0;
        deltaTimer = 0;
    }

    public void SetRunning(bool run)
    {
        running = run;
    }

    public void SwitchRunning()
    {
        running = !running;
    }

    public void SetPause(bool pause)
    {
        paused = pause;
    }

    public void SwitchPause()
    {
        paused = !paused;
    }

    public void ResetStageRecords()
    {
        currentStageGraze = 0;
        registeredStageGraze.Clear();

        currentStageScore = 0;
        registeredStageScores.Clear();
    }

    public int GetTotalGraze()
    {
        int total = 0;
        foreach (int graze in registeredStageGraze)
        {
            total += graze;
        }
        return total + currentStageGraze;
    }

    public int GetTotalScore()
    {
        int total = 0;
        foreach (int score in registeredStageScores)
        {
            total += score;
        }
        return total + currentStageScore;
    }
}
