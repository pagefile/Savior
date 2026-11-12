extends Resource
class_name LevelData

## A resource describing level date for a campaign

## The number of humans gained at the start of the level. The very first
## level in the campaign should have a larger number than the rest as this
## acts as the starting number of humans in the campaign for the first level.
@export var human_gain : int = 0

## The enemy spawn data to use for this level
@export var enemy_spawn_data : EnemySpawnData
