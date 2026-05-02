using Godot;
using System;

public partial class ItemEntry : Control
{
    [Export]
    TextureRect Icon;

    [Export]
    Label ItemName;

    [Export]
    Label DropRate;

    [Export]
    Button button;

    DropData Itemdata;

    BossButton bossButton;

    public override void _Ready()
    {
        base._Ready();
        button.Pressed += ButtonPressed;
    }

    private void ButtonPressed()
    {
        Itemdata.Finished = button.ButtonPressed;
        bossButton.UpdateBossCompletionStatus();
    }

    public void SetData(DropData data,int droprate,BossButton _button)
    {
        Icon.Texture = data.Icon;
        ItemName.Text = data.Name;
        DropRate.Text = "1/" + droprate.ToString();
        button.ButtonPressed = data.Finished;
        Itemdata = data;
        bossButton = _button;
    }

    public void SetButtonEnabled(bool state)
    {
        button.Disabled = !state;   
    }
}
