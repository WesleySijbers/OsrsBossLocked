using Godot;
using System;

public partial class GameManger : Control
{
    public int Credits;

    public event Action<int> OnCreditsUpdated;

    [Export]
    BossDisplay bossDisplay;

    [Export]
    Button SaveButton;

    [Export]
    Button LoadButton;


    public override void _Ready()
    {
        base._Ready();
        bossDisplay.IncreaseCredits += IncreaseCredit;
        OnCreditsUpdated+= RefreshCredits;

        SaveButton.Pressed += SaveData;
        LoadButton.Pressed += LoadSaveData;
    }

    private void RefreshCredits(int obj)
    {
        bossDisplay.CreditsCount.Text = "Credits : " + Credits.ToString();
    }

    private void IncreaseCredit()
    {
        Credits++;
        OnCreditsUpdated?.Invoke(Credits);
    }

    public void DecreaseCredit()
    {
        Credits--;
        OnCreditsUpdated?.Invoke(Credits);
    }

    public void SaveData()
    {
        SaveData data = new SaveData();
        foreach(Node node in bossDisplay.BossGrid.GetChildren())
        {
            if(node is BossButton boss)
            {
                Godot.Collections.Array<bool> ItemsGotten = new Godot.Collections.Array<bool> ();
                Godot.Collections.Array<bool> TasksDone = new Godot.Collections.Array<bool> ();

                foreach(DropData ItemData in boss.Drops)
                {
                    ItemsGotten.Add(ItemData.Finished);
                }

                 foreach(CombatTaskData TaskData in boss.CombatTasks)
                {
                    TasksDone.Add(TaskData.Finished);
                }


                Godot.Collections.Dictionary BossData = new Godot.Collections.Dictionary()
                {
                    {"Unlocked",boss.Unlocked},
                    {"FinishedItems",boss.AwardedDropCredit},
                    {"FinishedTasks", boss.AwardedCombatCredit},
                    {"BossBeaten", boss.BossBeaten},
                    {"ItemsGotten",ItemsGotten},
                    {"TasksDone",TasksDone}
                };
                data.Bosses.Add(node.Name,BossData);
            }
        }

        data.Credits = Credits;

        ResourceSaver.Save(data,"user://SaveData.tres");
    }

    public void LoadSaveData()
    {
        SaveData data;
        if(ResourceLoader.Exists("user://SaveData.tres"))
        {
            data = ResourceLoader.Load<SaveData>("user://SaveData.tres");

            Credits = data.Credits;

            
            foreach(Node node in bossDisplay.BossGrid.GetChildren())
            {
                if(node is BossButton boss)
                {
                    Godot.Collections.Dictionary BossInfo = data.Bosses[node.Name];
                    boss.Unlocked = (bool)BossInfo["Unlocked"];
                    boss.AwardedDropCredit = (bool)BossInfo["FinishedItems"];
                    boss.AwardedCombatCredit = (bool)BossInfo["FinishedTasks"];
                    boss.BossBeaten = (bool)BossInfo["BossBeaten"];
                    
                    Godot.Collections.Array<bool> ItemsGotten = (Godot.Collections.Array<bool>)BossInfo["ItemsGotten"] ;
                    Godot.Collections.Array<bool> TasksDone = (Godot.Collections.Array<bool>)BossInfo["TasksDone"] ;

                    int i = 0;
                    foreach(DropData itemdrop in boss.Drops)
                    {
                        itemdrop.Finished = ItemsGotten[i];
                        i++;
                    }

                    i=0;
                    foreach(CombatTaskData combatTask in boss.CombatTasks)
                    {
                        combatTask.Finished = TasksDone[i];
                        i++;
                    }
                }
            }

            foreach(Node node in bossDisplay.BossGrid.GetChildren())
        {
            if(node is BossButton boss)
            {
                boss.UpdateBossCompletionStatus();
            }
        }

        
            bossDisplay.RefreshDetails();
            OnCreditsUpdated?.Invoke(Credits);
        }


    }

}
