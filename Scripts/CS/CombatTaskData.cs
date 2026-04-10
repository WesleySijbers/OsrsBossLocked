using Godot;
using System;
using utilEnums;

[GlobalClass]
public partial class CombatTaskData : Resource
{

    [Export]
    public string Name;
    [Export]
    public combatTier Tier;

    public bool Finished;
}
