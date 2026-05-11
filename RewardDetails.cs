using Godot;
using System;

public partial class RewardDetails : VBoxContainer
{
    [Export]
    GraphEdit Canvas;

    TextureRect Icon;
    Label Itemname;

    Label ItemCost;

    Button ShopButton;

[Export]
    public Label CreditsCounter;

    public RewardNode CurrentNode;

    public event Func<int,int,bool> unlockNodeAttempt;

    public event Action<int> PayCredits;


    public override void _Ready()
    {
        base._Ready();
        Icon = GetNode<TextureRect>("ItemIcon");
        Itemname = GetNode<Label>("ItemName");
        ItemCost = GetNode<Label>("VBoxContainer/ItemCost");
        ShopButton= GetNode<Button>("VBoxContainer/ShopButton");

        foreach(Node node in Canvas.GetChildren())
        {
            if(node is RewardNode reward)
            {
                reward.OnrewardSelected += UpdateSlectedNode;
            }
        }

        ShopButton.Pressed += TryUnlockNode;


    }

    public void UpdateSlectedNode(RewardNode node)
    {
        if(Godot.Node.IsInstanceValid(node))
        {
            CurrentNode= node;
            Icon.Texture = node.GetIcon();
            Itemname.Text = node.itemname;
            ItemCost.Text = node.Cost.ToString();
            ShopButton.Disabled = node.lockState != utilEnums.LockState.Enabled;
        }
    }

    private void TryUnlockNode()
    {
        bool? canUnlock = unlockNodeAttempt?.Invoke(CurrentNode.Cost,1);

        if(canUnlock ==true)
        {
            CurrentNode.unlockNode();
            PayCredits?.Invoke(CurrentNode.Cost);
            UpdateSlectedNode(CurrentNode);
        }
        
    }

}
