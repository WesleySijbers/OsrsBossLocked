using Godot;
using System;

public partial class BossDisplay : Panel
{

    BossButton currentboss;
    
    [Export]
    public GridContainer BossGrid;

    [Export]
    Label BossName;

    [Export]
    VBoxContainer DropsList;

    [Export]
    VBoxContainer CombatTaskList;

    [Export]
    Button BoossDefeated;

    [Export]
    Button UnlockedButton;

    [Export]
    PackedScene ItemEntry;

    [Export]
    PackedScene TaskEntry;

    [Export]
    public Label CreditsCount;

    public event Action IncreaseCredits;

    public override void _Ready()
    {
        base._Ready();
        Godot.Collections.Array<Node> BosssButtons = BossGrid.GetChildren();
        foreach(Node node in BosssButtons)
        {
            if(node is BossButton bossButton)
            {
                bossButton.OnBossSelected += UpdateBossDisplay;
                bossButton.UpdateBossCompletionStatus();
                bossButton.AwardCredit += IncreasePlayerCredit;
            }
        }

        BoossDefeated.Pressed += OnBossDefeatedPressed;
        UnlockedButton.Pressed += OnBossUnlocked;
    }

    private void IncreasePlayerCredit()
    {
        IncreaseCredits?.Invoke();
    }

    private void OnBossUnlocked()
    {
        currentboss.Unlocked = UnlockedButton.ButtonPressed;
        currentboss.UpdateBossCompletionStatus();
    }

    private void OnBossDefeatedPressed()
    {
        currentboss.BossBeaten = BoossDefeated.ButtonPressed;
        currentboss.UpdateBossCompletionStatus();
    }

    private void UpdateBossDisplay(BossButton button)
    {
        if(!Godot.Node.IsInstanceValid(button)) return;
        BossName.Text = button.BossName;
        ClearDrops();
        ClearTasks();
        PopulateDrops(button);
        PopulateTasks(button);
        BoossDefeated.ButtonPressed = button.BossBeaten;
        UnlockedButton.ButtonPressed = button.Unlocked;
        currentboss = button;
    }

    private void ClearDrops()
    {
        Godot.Collections.Array<Node> Drops = DropsList.GetChildren();
        foreach(Node node in Drops)
        {
            node.QueueFree();
        }
    }

    private void ClearTasks()
    {
        Godot.Collections.Array<Node> Tasks = CombatTaskList.GetChildren();
         foreach(Node node in Tasks)
        {
            node.QueueFree();
        }
    }

    private void PopulateDrops(BossButton button)
    {
        foreach(DropData dropData in button.Drops)
        {
            Node newNode = ItemEntry.Instantiate();
            DropsList.AddChild(newNode);
            if(newNode is ItemEntry item)
            {
                item.SetData(dropData,button);
            }
        }
    }
    private void PopulateTasks(BossButton button)
    {
        foreach (CombatTaskData task in button.CombatTasks)
        {
            Node newNode = TaskEntry.Instantiate();
            CombatTaskList.AddChild(newNode);
            if(newNode is CombatTask newtask)
            {
                newtask.SetData(task,button);
            }
        }
    }

    public void RefreshDetails()
    {
        UpdateBossDisplay(currentboss);
    }
}
