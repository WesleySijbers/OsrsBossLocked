using Godot;
using System;

[GlobalClass]
public partial class DropData : Resource
{
    [Export] public string Name;

	[Export] public Texture2D Icon;

    public bool Finished;
}
