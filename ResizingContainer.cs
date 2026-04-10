using Godot;
using System;

public partial class ResizingContainer : FoldableContainer
{
    public override void _Ready()
    {
        base._Ready();
        FoldingChanged += Resize;
    }

    private void Resize(bool isFolded)
    {
        SizeFlagsVertical = isFolded ? SizeFlags.ShrinkBegin : SizeFlags.ExpandFill;
    }
}
