using Godot;
using System;
using System.Linq;

[Tool]
public partial class RewardNode : GraphElement
{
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
    public bool isEnabled;

    private Godot.Collections.Array<RewardNode> _nextNodes = new();

    [Export]
    Godot.Collections.Dictionary<RewardNode,Line2D> NextNodes = new Godot.Collections.Dictionary<RewardNode,Line2D>();


[Export]
    public string itemname;

      // Keep track of lines so we don't spawn infinite copies

    [Export]
    public int Cost =1;

    public event Action<RewardNode> OnrewardSelected;

    public override void _Ready()
    {
        base._Ready();
        NodeSelected += RewardNodeSlected;
        if(isEnabled) EnableNode();
        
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
        GetNode<ColorRect>("ColorRect").Color = new Godot.Color(0,0,0,0);
        isEnabled= true;
    }

       public void unlockNode()
    {
        GetNode<ColorRect>("ColorRect").Color = new Godot.Color(1,1,1,0.5f);

        foreach(RewardNode node in NextNodes.Keys)
        {
            node.EnableNode();
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        foreach(RewardNode node in NextNodes.Keys)
        {
            NextNodes[node].SetPointPosition(0,Size/2);
            NextNodes[node].SetPointPosition(1,node.PositionOffset - PositionOffset + node.Size/2);
            NextNodes[node].DefaultColor = node.isEnabled ? new Godot.Color(1,1,1,1) : new Godot.Color(0.4f,0.4f,0.4f,1);
        }
    }

}
