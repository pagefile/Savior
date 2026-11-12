extends CharacterBody3D

## Base class for enemy ships

signal ship_killed

func on_health_depleated():
	ship_killed.emit()
