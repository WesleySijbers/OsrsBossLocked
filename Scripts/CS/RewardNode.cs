using Godot;
using System;
using System.Linq;
using utilEnums;


[Tool]
public partial class RewardNode : GraphElement
{
    //////// NODE DATA /////////////
        private Texture2D _Itemicon;
	[Export]
	Texture2D ItemIcon
    {
        get => _Itemicon;
        set
        {
            _Itemicon = value;
            GetNode<TextureRect>("IconContainer/Padding/Icon").Texture = _Itemicon;
        }
    }

     [Export]
     public LockState lockState;



    private Godot.Collections.Array<RewardNode> _nextNodes = new();

    [Export]
    Godot.Collections.Array<RewardNode> NextNodes = new Godot.Collections.Array<RewardNode>();

    [Export]
    int EnablesRquired =1;


[   Export]
    public string itemname;

    [Export]
    public int Cost =1;


    public event Action<LockState> OnUnlockUpdate;

    [Export]
    Godot.Collections.Dictionary<LockState,Godot.Color> LineColors = new  Godot.Collections.Dictionary<LockState,Godot.Color>()
            {
                {LockState.Locked,new Godot.Color(0.4f,0.4f,0.4f,1)},
                {LockState.Enabled,new Godot.Color(1,1,1,1)},
                {LockState.Unlocked,new Godot.Color(1,1,1,1)}
            };

    ///////////////EVENTS////////////////////////

    public event Action<RewardNode> OnrewardSelected;

    /////////////////////FUNCTIONS/////////////////////

    public override void _Ready()
    {
        base._Ready();
        NodeSelected += RewardNodeSlected;
        if(lockState == LockState.Enabled) EnableNode();
        foreach(RewardNode node in NextNodes)
        {
            if(Godot.Node.IsInstanceValid(node))
            node.OnUnlockUpdate += Redraw;
        }
        SetNodeStyle(lockState);
        
    }

    private void Redraw(LockState state)
    {
        QueueRedraw();
    }

    private void RewardNodeSlected()
    {
        OnrewardSelected?.Invoke(this);
    }

    public Texture2D GetIcon()
    {
        return _Itemicon;
    }

    public void EnableNode()
    {
        EnablesRquired--;
        if(EnablesRquired<=0)
        {
            GetNode<ColorRect>("ColorRect").Color = new Godot.Color(0,0,0,0);
            lockState = LockState.Enabled;
        }
        QueueRedraw();
    }

       public void unlockNode()
    {
        

        foreach(RewardNode node in NextNodes)
        {
            node.EnableNode();
        }
        lockState = LockState.Unlocked;
        QueueRedraw();
        SetNodeStyle(lockState);
        OnUnlockUpdate?.Invoke(lockState);
    }

    public override void _Draw()
    {
        base._Draw();
        foreach(RewardNode node in NextNodes)
        {
            if (!Node.IsInstanceValid(node)) continue;

            DrawLine(Size/2,node.PositionOffset - PositionOffset + node.Size/2,LineColors[node.lockState],5,true);
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if(Engine.IsEditorHint())
        {
            QueueRedraw();
        }
    }

    public void SetNodeStyle(LockState state)
    {
        switch(state)
        {
            case LockState.Locked :
            GetNode<ColorRect>("ColorRect").Color = new Godot.Color(0,0,0,0.5f);
            break;

            case LockState.Enabled :
            GetNode<ColorRect>("ColorRect").Color = new Godot.Color(1,1,1,0);
            break;

            case LockState.Unlocked:
            GetNode<ColorRect>("ColorRect").Color = new Godot.Color(1,0.7f,0.2f,0.5f);
            break;
        }
    }

}
