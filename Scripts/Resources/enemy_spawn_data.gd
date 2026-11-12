extends Resource
class_name EnemySpawnData

## Spawn parameters passed to EnemySpawnManager.

## Number of enemies to spawn at the start of the level
@export var beginning_enemy_count : int

## Enemy list to use for level start
@export var beginning_enemies : Array[RandomWeight]

## maximum number of enemies that can be spawned at one time
@export var max_spawns : int

## how many seconds between new spawns
@export var spawn_time : float

## Seconds of variance between spawns. This should be lower than spawn_time.
@export var spawn_variance : float

## List of RandomWeight, which is used to determine
## which enemies spawn in the levela and how often to
## spawn each enemy using the weights.
@export var spawn_enemies : Array[RandomWeight]
