using Godot;
using MarkOfCain.Utils;

public enum Difficulty
{
    Easy, 
    Normal, 
    Hard, 
    VeryHard, 
    Variable,
    Extra
}

public partial class DifficultySelection : Control, IUserInterface
{
    [Export]
    public Control lastFocus = null;
    [Export]
    public bool extraStage = false;
    [Signal]
    public delegate void SelectedDifficultyEventHandler(int difficulty);

    public override void _Ready()
    {
        foreach (Node node in GetChildren())
        {
            if (node is Control controlNode)
            {
                controlNode.ReleaseFocus();
            }
        }

        GetNode<TextureButton>("EasyDifficultyButton").Pressed += () => { 
            DifficultySelected(Difficulty.Easy);
            SetFocus(GetNode<TextureButton>("EasyDifficultyButton"));
        };
        GetNode<TextureButton>("NormalDifficultyButton").Pressed += () => { 
            DifficultySelected(Difficulty.Normal);
            SetFocus(GetNode<TextureButton>("NormalDifficultyButton"));
        };
        GetNode<TextureButton>("HardDifficultyButton").Pressed += () => { 
            DifficultySelected(Difficulty.Hard);
            SetFocus(GetNode<TextureButton>("HardDifficultyButton"));
        };
        GetNode<TextureButton>("AnomalyDifficultyButton").Pressed += () => { 
            DifficultySelected(Difficulty.VeryHard);
            SetFocus(GetNode<TextureButton>("AnomalyDifficultyButton"));
        };
        //GetNode<TextureButton>("VariableDifficultyButton").Pressed += () => { DifficultySelected(Difficulty.Variable); };
        //GetNode<TextureButton>("ExtraDifficultyButton").Pressed += () => { DifficultySelected(Difficulty.Extra); };

        lastFocus.GrabFocus();
    }

    public void DifficultySelected(Difficulty difficulty)
    {
        EmitSignal(SignalName.SelectedDifficulty, (int)difficulty);
    }

    public void SetFocus(Control control)
    {
        if (control != null)
        {
            //GD.Print("Last focus set to " + control.Name);
            lastFocus = control;

            // Extra stage selection check goes here
        }
    }

    void IUserInterface.OnShow()
    {
        foreach (Node node in GetChildren())
        {
            node.SetProcess(true);
        }

        lastFocus.GrabFocus();
        Visible = true;
    }

    void IUserInterface.OnHide()
    {
        foreach (Node node in GetChildren())
        {
            if (node is Control controlNode)
            {
                controlNode.ReleaseFocus();
            }
            node.SetProcess(false);
        }
        Visible = false;
    }
}
