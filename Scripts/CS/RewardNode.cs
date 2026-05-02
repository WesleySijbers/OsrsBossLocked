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
    Godot.Collections.Array<RewardNode> NextNodes = new Godot.Collections.Array<RewardNode>();

    bool IsUnlocked;


    [Export]
    int EnablesRquired =1;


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
        EnablesRquired--;
        if(EnablesRquired<=0)
        {
            GetNode<ColorRect>("ColorRect").Color = new Godot.Color(0,0,0,0);
            isEnabled= true;
        }
        QueueRedraw();
    }

       public void unlockNode()
    {
        GetNode<ColorRect>("ColorRect").Color = new Godot.Color(1,1,1,0.5f);

        foreach(RewardNode node in NextNodes)
        {
            node.EnableNode();
        }
        IsUnlocked=true;
        QueueRedraw();
    }

    public override void _Draw()
    {
        base._Draw();
        foreach(RewardNode node in NextNodes)
        {
            if (!Node.IsInstanceValid(node)) continue;

            Godot.Color LineColor = IsUnlocked? new Godot.Color(1,1,1,1) : new Godot.Color(0.4f,0.4f,0.4f,1);
            DrawLine(Size/2,node.PositionOffset - PositionOffset + node.Size/2,LineColor,5,true);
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

}
