using Godot;
using System;

public partial class GameManger : Control
{
    private int Credits = 1;

    public event Action<int> OnCreditsUpdated;

    [Export]
    BossDisplay bossDisplay;

    [Export]
    Button SaveButton;

    [Export]
    Button LoadButton;

     [Export]
     RewardDetails rewards;

     [Export]
     GraphEdit RewardTree;


    public override void _Ready()
    {
        base._Ready();
        bossDisplay.IncreaseCredits += IncreaseCredit;
        bossDisplay.CheckCanSpendCredits += HasCredits;
        bossDisplay.SpendCredits += DecreaseCredit;
        OnCreditsUpdated+= RefreshCredits;

        rewards.unlockNodeAttempt += HasCredits;
        rewards.PayCredits += DecreaseCredit;


        SaveButton.Pressed += SaveData;
        LoadButton.Pressed += LoadSaveData;

        RefreshCredits(Credits);
    }

    private void RefreshCredits(int obj)
    {
        bossDisplay.CreditsCount.Text = "Credits : " + Credits.ToString();
        rewards.CreditsCounter.Text = "Credits : " + Credits.ToString();
    }

    private void IncreaseCredit(int amount)
    {
        Credits += amount;
        OnCreditsUpdated?.Invoke(Credits);
    }

    public void DecreaseCredit(int amount)
    {
        Credits -= amount;
        OnCreditsUpdated?.Invoke(Credits);
    }

    public int GetCredits()
    {
        return Credits;
    }

    public bool HasCredits(int amount)
    {
        return Credits >= amount;
    }

    public bool HasCredits(int amount,int margin)
    {
        return Credits >= amount+margin;
    }

    

    public void SaveData()
    {
        SaveData data = new SaveData();
        //save boss data
        foreach(Node node in bossDisplay.BossGrid.GetChildren())
        {
            if(node is BossButton boss)
            {
                Godot.Collections.Array<bool> ItemsGotten = new Godot.Collections.Array<bool> ();
                Godot.Collections.Array<bool> TasksDone = new Godot.Collections.Array<bool> ();

                foreach(DropData ItemData in boss.Drops.Keys)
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
                    {"Credits",boss.Credits},
                    {"BossBeaten", boss.BossBeaten},
                    {"ItemsGotten",ItemsGotten},
                    {"TasksDone",TasksDone}
                };
                data.Bosses.Add(node.Name,BossData);
            }
        }


        //save reward data
        foreach(Node node in RewardTree.GetChildren())
        {
            if(node is RewardNode reward)
            {
                data.UnlockedRewards.Add(reward.Name,reward.lockState);
            }
        }

        //set credits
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

            //set boss data
            foreach(Node node in bossDisplay.BossGrid.GetChildren())
            {
                if(node is BossButton boss)
                {
                    Godot.Collections.Dictionary BossInfo = data.Bosses[node.Name];
                    var BossCredits = new Godot.Collections.Dictionary<StringName, bool>((Godot.Collections.Dictionary)BossInfo["Credits"]);

                    boss.Unlocked = (bool)BossInfo["Unlocked"];
                    boss.Credits = BossCredits.Duplicate();
                    boss.BossBeaten = (bool)BossInfo["BossBeaten"];
                    
                    Godot.Collections.Array<bool> ItemsGotten = (Godot.Collections.Array<bool>)BossInfo["ItemsGotten"] ;
                    Godot.Collections.Array<bool> TasksDone = (Godot.Collections.Array<bool>)BossInfo["TasksDone"] ;

                    int i = 0;
                    foreach(DropData itemdrop in boss.Drops.Keys)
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

        //set reward data
        foreach(Node node in RewardTree.GetChildren())
        {
            if(node is RewardNode reward)
            {
                reward.lockState = data.UnlockedRewards[reward.Name];
                reward.SetNodeStyle(reward.lockState);
            }
        }

        //redraw all reward nodes
        foreach(Node node in RewardTree.GetChildren())
        {
            if(node is RewardNode reward)
            {
               reward.QueueRedraw();
            }
        }

        
            bossDisplay.RefreshDetails();
            rewards.UpdateSlectedNode(rewards.CurrentNode);
            OnCreditsUpdated?.Invoke(Credits);
        }


    }

}
