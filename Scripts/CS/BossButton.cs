using Godot;
using System;
using System.Drawing;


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
	public Godot.Collections.Array<DropData> Drops = new Godot.Collections.Array<DropData>();

    [Export]
    public Godot.Collections.Array<CombatTaskData> CombatTasks = new Godot.Collections.Array<CombatTaskData>();
 
    [Export]
    public Godot.Collections.Dictionary<int,Godot.Color> RewardColors = new Godot.Collections.Dictionary<int,Godot.Color>();

    [Export]
    public bool Unlocked = false;

    public bool BossBeaten;

    public bool AwardedDropCredit;
    public bool AwardedCombatCredit;


    ///////////////EVENTS////////////////////////
	public event Action<BossButton> OnBossSelected;

    private void OnButtonPressed()
	{
		OnBossSelected?.Invoke(this);
	}

    public event Action AwardCredit;


    /////////////////////FUNCTIONS/////////////////////
	public override void _Ready()
	{
		base._Ready();
		button.Pressed += OnButtonPressed;
	}

    public void UpdateBossCompletionStatus()
    {
        if(!Unlocked)
        {
            Overlay.Color = new Godot.Color(0,0,0,0.5f);
            return;
        }

        
        
        //check item drops list
       bool completedDrops = true;
        foreach(DropData drop in Drops)
        {
            if(drop.Finished == false)
            {
                completedDrops = false;
                break;
            }
        }

        //check combat tasks
        bool completedTasks = true;
        foreach(CombatTaskData data in CombatTasks)
        {
            if(data.Finished == false)
            {
                completedTasks = false;
                break;
            }
        } 

        int progression =0;

        if(Drops.Count > 0 && CombatTasks.Count > 0)
        {
            //set icon tint
            if(completedDrops) progression++;
            if(completedTasks) progression++;
            if(BossBeaten) progression++;
        }

        if(Drops.Count == 0 && CombatTasks.Count == 0)
        {
            progression = BossBeaten ? 3 :0;
        }

        if(Drops.Count > 0 ^ CombatTasks.Count > 0)
        {
            //set icon tint
            if(completedDrops && Drops.Count > 0) progression++;
            if(completedTasks && CombatTasks.Count > 0) progression++;
            if(BossBeaten) progression++;
            if(progression>0) progression++;
        }

        Overlay.Color = RewardColors[progression];

        if(completedDrops  && !AwardedDropCredit)
        {
            AwardedDropCredit = true;
            AwardCredit?.Invoke();
        }

        if(completedTasks && !AwardedCombatCredit)
        {
            AwardedCombatCredit = true;
            AwardCredit?.Invoke();
        }

    }
}
