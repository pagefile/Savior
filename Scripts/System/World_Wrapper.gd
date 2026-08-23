extends Node3D
class_name WorldWrapper

signal on_wrap

var parent : Node3D

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.

func _enter_tree() -> void:
	parent = get_parent_node_3d()
	if parent == null :
		queue_free()	# nah man

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _physics_process(_delta):
	var parent_z : float = parent.global_position.z
	if parent_z < -SaviorGame.ZBoundary:
		parent.global_position.z += SaviorGame.WorldSize
		parent.reset_physics_interpolation()
		on_wrap.emit()
	elif parent_z > SaviorGame.ZBoundary:
		parent.global_position.z -= SaviorGame.WorldSize
		parent.reset_physics_interpolation()
		on_wrap.emit()
