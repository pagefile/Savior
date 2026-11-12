extends Node

## Manages data between levels during gameplay and passes relevant info
## to lower level classes to keep the proper game state as the player
## progresses through levels

@export var current_campaign : Campaign
var current_level : int = 0
