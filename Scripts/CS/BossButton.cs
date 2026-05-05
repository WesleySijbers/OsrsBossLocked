using Godot;
using System;
using System.Drawing;
using System.Linq;
using System.Xml.Serialization;
using utilEnums;


[Tool]
public partial class BossButton : AspectRatioContainer
{
    ///////////////COMPONENTS///////////////
	[Export]
	Button button;

    [Export]
    ColorRect Overlay;

    ///////////////DATA/////////////////////////

	[Export]
	public string BossName;

    private Texture2D _BossIcon;
	[Export]
	Texture2D BossIcon
    {
        get => _BossIcon;
        set
        {
            _BossIcon = value;

            if(button != null)
            {
                button.Icon = _BossIcon;
            }
        }
    }

	[Export]
	public Godot.Collections.Dictionary<DropData,int> Drops = new Godot.Collections.Dictionary<DropData,int>();

    [Export]
	public new Godot.Collections.Dictionary<DropData,int> Pets = new Godot.Collections.Dictionary<DropData,int>();

    [Export]
	public new Godot.Collections.Dictionary<DropData,int> Jars = new Godot.Collections.Dictionary<DropData,int>();

    [Export]
    public Godot.Collections.Array<CombatTaskData> CombatTasks = new Godot.Collections.Array<CombatTaskData>();
 
    [Export]
    public Godot.Collections.Dictionary<int,Godot.Color> RewardColors = new Godot.Collections.Dictionary<int,Godot.Color>();

    [Export]
    public bool Unlocked = false;

    public bool BossBeaten;

    /////////// boss credits/////////////
    [Export]
    public Godot.Collections.Dictionary<StringName,bool> Credits = new Godot.Collections.Dictionary<StringName,bool>()
    {
        {"ItemDrops",false},
        {"Pet",false},
        {"Jar",false},
        {"EasyCombat",false},
        {"MedCombat",false},
        {"HardCombat",false},
        {"EliteCombat",false},
        {"MasterCombat",false},
        {"GrandmasterCombat",false},
    };


    ///////////////EVENTS////////////////////////
	public event Action<BossButton> OnBossSelected;

    private void OnButtonPressed()
	{
		OnBossSelected?.Invoke(this);
	}

    public event Action OnAwardCredit;


    /////////////////////FUNCTIONS/////////////////////
	public override void _Ready()
	{
		base._Ready();
		button.Pressed += OnButtonPressed;
	}

    public void UpdateBossCompletionStatus()
    {
       UpdateButtonTint();

        UpdateItemDropsState();
        UpdatePetsDropsState();
        UpdateJarsDropsState();
        UpdateCombatTasksState(combatTier.Easy);
        UpdateCombatTasksState(combatTier.Medium);
        UpdateCombatTasksState(combatTier.Hard);
        UpdateCombatTasksState(combatTier.Elite);
        UpdateCombatTasksState(combatTier.Master);
        UpdateCombatTasksState(combatTier.Grandmaster);

    }

    private void UpdateButtonTint()
    {
         if(!Unlocked)
        {
            Overlay.Color = new Godot.Color(0,0,0,0.5f);
            return;
        }
        
        if(!BossBeaten)
        {
            Overlay.Color = new Godot.Color(0,0,0,0);
            return;
        }
       
        int progression = 1;


        //if green log + 1
        bool AllItemsGotten = true;
        Godot.Collections.Dictionary<DropData,int> AllItems = new Godot.Collections.Dictionary<DropData,int>();
        AllItems.Merge(Drops);
        AllItems.Merge(Pets);
        AllItems.Merge(Jars);

        if(AllItems.Keys.Count > 0)
        {
            foreach(DropData data in AllItems.Keys)
            {
                if(data.Finished == false)
                {
                    AllItemsGotten = false;
                }

            }
        }

        progression += AllItemsGotten? 1:0;


        //all combats
        bool allTasksDone = true;
        foreach(CombatTaskData task in CombatTasks)
        {
            if (task.Finished == false)
            {
                allTasksDone = false;
            }
        }

        progression += allTasksDone? 1:0;

        Overlay.Color = RewardColors[progression];
        
    }


    private void UpdateCombatTasksState(combatTier _combatTier)
    {
        //check combat tasks
        bool foundOfTier = false;
            foreach(CombatTaskData data in CombatTasks)
            {
                if (data.Tier != _combatTier) continue;
                foundOfTier = true;

                if(data.Finished == false)
                {
                    return;
                }
            }
            if(foundOfTier == false) return;

        //award credit
        Godot.Collections.Dictionary<combatTier,StringName> CreditNames = new Godot.Collections.Dictionary<combatTier,StringName>()
        {
            {combatTier.Easy, "EasyCombat"},
            {combatTier.Medium, "MedCombat"},
            {combatTier.Hard, "HardCombat"},
            {combatTier.Elite, "EliteCombat"},
            {combatTier.Master, "MasterCombat"},
            {combatTier.Grandmaster, "GrandmasterCombat"},
        };

        AwardCredit(CreditNames[_combatTier]);

    }

    private void UpdateItemDropsState()
    {
        if (Drops.Keys.Count == 0) return;

        foreach(DropData drop in Drops.Keys)
        {
            if(drop.Finished == false)
            {
                return;
            }
        }
        AwardCredit("ItemDrops");
    }

    private void UpdatePetsDropsState()
    {
        if (Drops.Keys.Count == 0) return;

        foreach(DropData drop in Pets.Keys)
        {
            if(drop.Finished == false)
            {
                return;
            }
        }
        AwardCredit("Pet");
    }

    private void UpdateJarsDropsState()
    {
        if (Jars.Keys.Count == 0) return; 

        foreach(DropData drop in Jars.Keys)
        {
            if(drop.Finished == false)
            {
                return;
            }
        }
        AwardCredit("Jar");
    }

    private void AwardCredit(StringName CreditName)
    {
        if(!Unlocked) return;


        if(Credits.ContainsKey(CreditName) && Credits[CreditName] == false)
        {
            OnAwardCredit?.Invoke();
            Credits[CreditName]= true;
        }
    }

}

