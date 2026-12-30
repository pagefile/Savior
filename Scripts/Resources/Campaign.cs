using Godot;
using System;

[GlobalClass]
public partial class Campaign : Resource
{
    // The levels that make up this campaign. The game will progress through them
    // in order.
    [Export]
    private LevelData[] _levels;

    public LevelData[] Levels
    {
        get { return _levels; }
    }
}
