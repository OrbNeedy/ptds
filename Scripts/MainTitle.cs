using Godot;
using MarkOfCain.Utils;

public partial class MainTitle : Control, IUserInterface
{
    [Signal]
    public delegate void StartSelectedEventHandler();
    [Signal]
    public delegate void ExitSelectedEventHandler();

    public override void _Ready()
    {
        foreach (Node node in GetChildren())
        {
            if (node is Control controlNode)
            {
                controlNode.ReleaseFocus();
            }
        }
        GetNode<TextureButton>("StartButton").GrabFocus();

        GetNode<TextureButton>("StartButton").Pressed += () => { EmitSignal(SignalName.StartSelected); };
        GetNode<TextureButton>("ExitButton").Pressed += () => { EmitSignal(SignalName.ExitSelected); };
    }

    void IUserInterface.OnShow()
    {
        foreach (Node node in GetChildren())
        {
            node.SetProcess(true);
        }
        GetNode<TextureButton>("StartButton").GrabFocus();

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
