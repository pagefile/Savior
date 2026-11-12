extends Node
class_name EnemySpawnManager

## Manages enemy spawns during gameplay.

## Resource describing spawn parameters
var spawn_data : EnemySpawnData
var enemies : Array[Node3D]
