using Godot;
using System;

[GlobalClass]
public partial class LevelData : Resource
{
    // Number of humans to add to the human population between levels. If this is the first
    // level of the campaign this acts as the starting number of humans
    [Export]
    private int _humanGain = 1;

    // Data detailing what enemies to spawn into the level
    [Export]
    private EnemySpawnData _enemySpawnData;

    // The UID of the scene to load for this level
    [Export(PropertyHint.File, "*.tscn")]
    private string _levelUID = "";

    public long LevelUID
    {
        get { return ResourceUid.TextToId(_levelUID); }
        private set { }
    }
}
