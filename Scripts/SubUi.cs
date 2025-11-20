using Godot;
using MarkOfCain.Scripts;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

public partial class SubUi : Control
{
    List<string> Texts = new();
    List<Vector2> TextPositions = new();
    List<float> TextTimers = new();
    List<float> TextAlphas = new();
    int textCount = 0;

    public override void _Process(double delta)
    {
        for (int i = 0; i < textCount; i++)
        {
            if (TextTimers[i] >= 1)
            {
                TextAlphas[i] -= (float)delta;
            }

            if (TextAlphas[i] <= 0)
            {
                RemoveText(i);
                i--;
                continue;
            }

            TextTimers[i] += (float)delta;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int i = 0; i < textCount; i++)
        {
            //DrawSetTransform(TextPositions[i]);
            DrawStringOutline(ThemeDB.FallbackFont, TextPositions[i], Texts[i], HorizontalAlignment.Center, 
                fontSize: 10, modulate: new(0, 0, 0, TextAlphas[i]), size: 5);
            DrawString(ThemeDB.FallbackFont, TextPositions[i], Texts[i], HorizontalAlignment.Center, 
                fontSize: 10, modulate: new(1, 1, 1, TextAlphas[i]));
            /*DrawTexture(drawHelper.GetAtlasTexture(Sprites[i], SpriteColors[i]),
                -offset, new Color(1, 1, 1, Transparencies[i]));*/
        }
    }


    public void Clear()
    {
        Texts.Clear();
        TextPositions.Clear();
        TextTimers.Clear();
        TextAlphas.Clear();

        textCount = 0;
    }

    public void AddText(string text, Vector2 position)
    {
        Texts.Add(text);
        TextPositions.Add(position);
        TextTimers.Add(0);
        TextAlphas.Add(1);

        textCount++;
    }

    public void RemoveText(int index)
    {
        Texts.RemoveAt(index);
        TextPositions.RemoveAt(index);
        TextTimers.RemoveAt(index);
        TextAlphas.RemoveAt(index);

        textCount--;
    }
}
