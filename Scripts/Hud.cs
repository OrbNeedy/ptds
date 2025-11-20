using Godot;
using MarkOfCain.Utils;

public partial class Hud : Control, IUserInterface
{
    public override void _Ready()
    {
        foreach (Node node in GetChildren())
        {
            if (node is Control controlNode)
            {
                controlNode.ReleaseFocus();
            }
        }
    }

    public void UpdateBullets(int newBullets)
    {
        GetNode<Label>("BulletCounter").Text = "Bullets: " + newBullets.ToString();
    }

    public void UpdateFps(float newFps)
    {
        GetNode<Label>("FpsCounter").Text = "Fps: " + newFps.ToString();
    }

    public void UpdateScore(int newScore)
    {
        GetNode<Label>("ScoreCounter").Text = newScore.ToString();
    }

    public void UpdateGraze(int newGraze)
    {
        GetNode<Label>("GrazeCounter").Text = newGraze.ToString();
    }

    public void UpdatePower(float newPower)
    {
        GetNode<ProgressBar>("PowerBar").Value = newPower;
    }

    public void UpdateLife(int newLife)
    {
        GetNode<IconCounter>("LifeCounter").targetDisplayedIcons = newLife;
    }

    public void UpdateBombs(int newBombs)
    {
        GetNode<IconCounter>("BombCounter").targetDisplayedIcons = newBombs;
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
