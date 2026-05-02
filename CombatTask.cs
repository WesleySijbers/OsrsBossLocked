using Godot;
using System;
using utilEnums;

public partial class CombatTask : Control
{
    [Export]
    TextureRect icon;
    [Export]
    Label TaskName;
    [Export]
    Button button;

    CombatTaskData TaskData;

    BossButton bossButton;

    [Export]
    Godot.Collections.Dictionary<combatTier,Texture2D> TierIcons;
    public void SetData(CombatTaskData data,BossButton _button)
    {
        TaskName.Text = data.Name;
        icon.Texture =TierIcons[data.Tier];
        button.ButtonPressed = data.Finished;
        TaskData = data;
        bossButton = _button;
    }

        public override void _Ready()
    {
        base._Ready();
        button.Pressed += ButtonPressed;
    }

    private void ButtonPressed()
    {
        TaskData.Finished = button.ButtonPressed;
        bossButton.UpdateBossCompletionStatus();
    }

        public void SetButtonEnabled(bool state)
    {
        button.Disabled = !state;   
    }

}
