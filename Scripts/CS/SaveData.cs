using Godot;
using System;

[GlobalClass]
public partial class SaveData : Resource
{
    [Export]
    public int Credits;

    [Export]
    public Godot.Collections.Dictionary<string,Godot.Collections.Dictionary> Bosses = new Godot.Collections.Dictionary<string,Godot.Collections.Dictionary>();

    
}
