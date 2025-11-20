using Godot;
using MarkOfCain.Utils;

public partial class PauseScreen : Control, IUserInterface
{
    [Signal]
    public delegate void ExitGameEventHandler(bool restart);
    [Signal]
    public delegate void ResumeGameEventHandler();

    public bool restartMode = true;

    public override void _Ready()
    {
        GetNode<TextureButton>("ResumeButton").Pressed += () => { EmitSignal(SignalName.ResumeGame); };
        GetNode<TextureButton>("RestartButton").Pressed += () => { 
            restartMode = true; 
            ChangePromptVisibility(true); 
        };
        GetNode<TextureButton>("RetreatButton").Pressed += () => {
            restartMode = false;
            ChangePromptVisibility(true);
        };
        GetNode<TextureButton>("AcceptButton").Pressed += () => { ConfirmPrompt(true); };
        GetNode<TextureButton>("CancelButton").Pressed += () => { ConfirmPrompt(false); };
    }

    public void ConfirmPrompt(bool result)
    {
        if (result)
        {
            EmitSignal(SignalName.ExitGame, restartMode);
        }

        ChangePromptVisibility(false);
    }

    public void ChangePromptVisibility(bool show)
    {
        GetNode<TextureButton>("ResumeButton").Visible = !show;
        GetNode<TextureButton>("RestartButton").Visible = !show;
        GetNode<TextureButton>("RetreatButton").Visible = !show;

        GetNode<Label>("ConfirmPrompt").Visible = show;
        if (restartMode)
        {
            GetNode<Label>("ConfirmPrompt").Text = "Start over from the begining?";
        } else
        {
            GetNode<Label>("ConfirmPrompt").Text = "Exit to main menu?";
        }
        GetNode<TextureButton>("AcceptButton").Visible = show;
        GetNode<TextureButton>("CancelButton").Visible = show;

        if (show) GetNode<TextureButton>("AcceptButton").GrabFocus();
    }

    void IUserInterface.OnShow()
    {
        foreach (Node node in GetChildren())
        {
            node.SetProcess(true);
        }

        Visible = true;
    }

    void IUserInterface.OnHide()
    {
        ChangePromptVisibility(false);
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
