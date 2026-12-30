using Godot;
using System;

[GlobalClass]
public partial class EnemySpawnData : Resource
{
    // Number of enemies that are spawned when the level begins.
    [Export]
    private int _beginningEnemyCount = 2;

    // Weighted list of enemies to spawn at the beginning of the level
    [Export]
    private RandomWeight[] _beginningEnemies;

    // Maximum number of enemies that can dynamically spawn during gameplay. New enemies will only
    // spawn if the number of enemies present is less than this number
    [Export]
    private int _maxSpawns = 2;

    // Number of seconds between enemy spawns.
    [Export]
    private float _spawnTime = 5f;

    // Number of seconds to vary spawns by. It should be less than _spawnTime
    [Export]
    private float _spawnVariance = 1f;

    // Weighted list to spawn enemies from during gameplay
    [Export]
    private RandomWeight[] _spawnEnemies;
}
