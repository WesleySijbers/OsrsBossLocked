using Godot;
using System;

[Tool]
public partial class RewardGraph : Control
{
        [Export]
    public GraphEdit graph;
    
    // public override void _Draw()
    // {
    //     base._Draw();
    //     foreach(Node node in graph.GetChildren())
    //     {
    //         if (!Node.IsInstanceValid(node)) continue;
    //         if(node is RewardNode reward)
    //         {
    //             foreach(RewardNode _node in reward.NextNodes)
    //             {
    //                 if (!Node.IsInstanceValid(_node)) continue;

    //                 DrawLine(Size/2,_node.PositionOffset - reward.PositionOffset + _node.Size/2,reward.LineColors[_node.lockState],5,true);
    //             }
    //         }
    //     }
        
    // }

    // public override void _Process(double delta) {
    //     QueueRedraw(); // Force the parent to redraw every frame
    // }

}
