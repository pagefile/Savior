extends Node3D
class_name VisualWrapper

# Add this node as a child to any node to have it appear across the world boundary
# so the world looks seamless as the camera approaches the edges

# This is the orginal parent of the visual. This needed because we need
# the position of the actual game object to properly position the visual
var game_object_parent : Node3D
var visual : Node3D
var last_position : Vector3

# Called when the node enters the scene tree for the first time.
func _ready():
	# reparent because if the repositioning is done while it's still a child of the parent
	# there is a visual hitch when the actual game object croses the boundary
	# and wraps around
	# TODO: Add a remote transform node for rotation, and maybe scale?
	visual = get_parent()
	last_position = visual.global_position
	game_object_parent = visual.get_parent();
	visual.call_deferred("reparent", get_tree().current_scene)


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _physics_process(_delta):
	visual.global_position = SaviorGame.GetWrappedPosition(game_object_parent.global_position)
	if last_position.distance_squared_to(global_position) > pow(SaviorGame.ZBoundary, 2) :
		print("Resetting Interpolation")
		visual.reset_physics_interpolation()
	last_position = global_position
