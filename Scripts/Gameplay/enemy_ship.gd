extends CharacterBody3D

## Base class for enemy ships

signal ship_killed

func on_health_depleted():
	ship_killed.emit()
