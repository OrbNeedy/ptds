using Godot;
using System.Collections.Generic;

public partial class IconCounter : Control
{
    [Export]
    public int maxDisplayedIcons = 3;
    [Export]
    public int targetDisplayedIcons = 0;
    [Export]
    public Texture2D iconTexture = null;

    public int currentDisplayedIcons = 0;
    public int oldMaxDisplayedIcons = 3;
    List<Sprite2D> icons = new();

    public override void _Process(double delta)
    {
        //GD.Print("Processing");
        if (currentDisplayedIcons != targetDisplayedIcons || oldMaxDisplayedIcons != maxDisplayedIcons)
        {
            currentDisplayedIcons = targetDisplayedIcons;
            oldMaxDisplayedIcons = maxDisplayedIcons;

            UpdateIcons();
        }
    }

    public void UpdateIcons()
    {
        //GD.Print("Updating icons");

        Label numberLabel = GetNode<Label>("Label");
        foreach (Node node in icons)
        {
            RemoveChild(node);
        }
        icons.Clear();

        Vector2 initialPosition = (iconTexture.GetSize() / 2f) + new Vector2(2, 2);
        float posOffset = iconTexture.GetSize().X + 4;
        if (currentDisplayedIcons <= maxDisplayedIcons)
        {
            //GD.Print("Update inside the constrains");
            numberLabel.Visible = false;

            for (int i = 0; i < currentDisplayedIcons; i++)
            {
                Sprite2D sprite = new();
                sprite.Texture = iconTexture;
                sprite.Position = initialPosition + new Vector2(posOffset * i, 0);
                AddChild(sprite);
                icons.Add(sprite);
            }
        } else
        {
            //GD.Print("Update outside constrains");
            numberLabel.Visible = true;
            numberLabel.Position = new Vector2(
                initialPosition.X + (iconTexture.GetSize().X / 2f) + 4, 
                numberLabel.Position.Y
                );
            numberLabel.Text = "x" + currentDisplayedIcons;

            Sprite2D sprite = new();
            sprite.Texture = iconTexture;
            sprite.Position = initialPosition;
            AddChild(sprite);
            icons.Add(sprite);
        }
    }
}
