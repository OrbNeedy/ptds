using Godot;
using MarkOfCain.Utils;
using System;
using System.Collections.Generic;


public enum UiGroups
{
    LoadingScreen, 
    MainMenu, 
    ShotTypeSelection, 
    DifficultySelection, 
    ExtraStageDifficultySelection,
    ExtraStageShotTypeSelection,
    Gameplay, 
    Pause
}

public partial class Ui : Control
{
    [Signal]
    public delegate void SwitchSignalEventHandler(string group);

    [Export]
    MainTitle title;
    [Export]
    DifficultySelection difficultySelection;
    [Export]
    ShotTypeSelection shotSelection;
    [Export]
    Hud gameHud;
    [Export]
    PauseScreen pauseScreen;

    UiGroups currentGroup = UiGroups.MainMenu;
    static Dictionary<UiGroups, UiGroups> currentPreviousScreenPair = new() {
        [UiGroups.ShotTypeSelection] = UiGroups.DifficultySelection,
        [UiGroups.DifficultySelection] = UiGroups.MainMenu
    };

    public override void _Ready()
    {
        title.AddToGroup(UiGroups.MainMenu.ToString());
        title.StartSelected += () => { SwitchScreen(UiGroups.DifficultySelection); };

        difficultySelection.AddToGroup(UiGroups.DifficultySelection.ToString());
        difficultySelection.SelectedDifficulty += (diff) => {
            GlobalVariables.currentDifficulty = diff;
            SwitchScreen(UiGroups.ShotTypeSelection);
        };

        shotSelection.AddToGroup(UiGroups.ShotTypeSelection.ToString());

        gameHud.AddToGroup(UiGroups.Gameplay.ToString());
        gameHud.AddToGroup(UiGroups.Pause.ToString());

        pauseScreen.AddToGroup(UiGroups.Pause.ToString());

        SwitchScreen(currentGroup);
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("bomb") && currentPreviousScreenPair.ContainsKey(currentGroup))
        {
            SwitchScreen(currentPreviousScreenPair[currentGroup]);
        }
    }

    public void ConnectToMain(Action<int> beginGameAction, Action exitGameAction, 
        Action returnToMenuAction, Action restartGameAction, Action resumeGameAction)
    {
        shotSelection.ShotSelected += (type) => { 
            beginGameAction.Invoke(type);
            SwitchScreen(UiGroups.Gameplay);
        };
        title.ExitSelected += exitGameAction.Invoke;
        pauseScreen.ExitGame += (restart) => { 
            if (restart)
            {
                restartGameAction.Invoke();
                SwitchScreen(UiGroups.Gameplay);
            } else
            {
                returnToMenuAction.Invoke();
                SwitchScreen(UiGroups.MainMenu);
            }
        };

        pauseScreen.ResumeGame += () => {
            resumeGameAction.Invoke();
            SwitchScreen(UiGroups.Gameplay);
        };
    }

    public void UpdateFps()
    {
        gameHud.UpdateFps((float)Engine.GetFramesPerSecond());
    }

    public void UpdateScore(int newScore)
    {
        gameHud.UpdateScore(newScore);
    }

    public void UpdateGraze(int newGraze)
    {
        gameHud.UpdateGraze(newGraze);
    }

    public void UpdatePower(int newPower)
    {
        gameHud.UpdatePower(newPower);
    }

    public void UpdateBomb(int newBomb)
    {
        gameHud.UpdateBombs(newBomb);
    }

    public void UpdateLife(int newLife)
    {
        gameHud.UpdateLife(newLife);
    }

    public void UpdateBullets(int currentBullets)
    {
        gameHud.UpdateBullets(currentBullets);
    }

    public void SwitchScreen(UiGroups group)
    {
        //GD.Print("Switching to " + group.ToString());
        List<IUserInterface> hideNodes = new();
        List<IUserInterface> showNodes = new();
        foreach (Node node in GetChildren())
        {
            if (node is IUserInterface userInterface)
            {
                if (node.IsInGroup(group.ToString()))
                {
                    //GD.Print($"Showing {node.Name}'s groups: {node.GetGroups()}");
                    showNodes.Add(userInterface);
                } else
                {
                    //GD.Print($"Hiding {node.Name}'s groups: {node.GetGroups()}");
                    hideNodes.Add(userInterface);
                }
            }
        }

        foreach (IUserInterface hideUi in hideNodes)
        {
            hideUi.OnHide();
        }

        foreach (IUserInterface showUI in showNodes)
        {
            showUI.OnShow();
        }

        currentGroup = group;
    }
}
