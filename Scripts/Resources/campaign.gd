extends Resource
class_name Campaign

## A resource describing how a series of levels play out during gameplay.
## Campaigns should be referenced by UID instead of by packed scene resource
## for better memory management.

@export var levels : Array[LevelData]
