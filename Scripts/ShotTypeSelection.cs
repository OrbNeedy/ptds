using Godot;
using MarkOfCain.Utils;

public partial class ShotTypeSelection : Control, IUserInterface
{
    [Signal]
    public delegate void ShotSelectedEventHandler(int type);

    public override void _Ready()
    {
        foreach (Node node in GetChildren())
        {
            if (node is Control controlNode)
            {
                controlNode.ReleaseFocus();
            }
        }
        GetNode<TextureButton>("WType").GrabFocus();

        GetNode<TextureButton>("WType").Pressed += () => { ShotTypeSelected(ShotTypes.Wide); };
        GetNode<TextureButton>("WType").FocusEntered += () => {
            GetNode<ShotVisualization>("ShotVisualizer").ReloadShotType((int)ShotTypes.Wide);
        };
        GetNode<TextureButton>("FType").Pressed += () => { ShotTypeSelected(ShotTypes.Focus); };
        GetNode<TextureButton>("FType").FocusEntered += () => {
            GetNode<ShotVisualization>("ShotVisualizer").ReloadShotType((int)ShotTypes.Focus);
        };
        GetNode<TextureButton>("TType").Pressed += () => { ShotTypeSelected(ShotTypes.Trick); };
        GetNode<TextureButton>("TType").FocusEntered += () => {
            GetNode<ShotVisualization>("ShotVisualizer").ReloadShotType((int)ShotTypes.Trick);
        };

        ShotSelected += GetNode<ShotVisualization>("ShotVisualizer").ReloadShotType;
    }

    public void ShotTypeSelected(ShotTypes type)
    {
        EmitSignal(SignalName.ShotSelected, (int)type);
    }

    void IUserInterface.OnShow()
    {
        GetNode<ShotVisualization>("ShotVisualizer").SwitchProcess(true);
        
        foreach (Node node in GetChildren())
        {
            node.SetProcess(true);
        }

        Visible = true;
    }

    void IUserInterface.OnHide()
    {
        GetNode<ShotVisualization>("ShotVisualizer").SwitchProcess(false);
        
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
