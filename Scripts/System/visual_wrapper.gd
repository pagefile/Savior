extends Node3D
class_name VisualWrapper

# Add this node as a child to any node to have it appear across the world boundary
# so the world looks seamless as the camera approaches the edges

# This is the orginal parent of the visual. This is needed because we need
# the position of the actual game object to properly position the visual
var game_object_parent : Node3D
var visual : Node3D
var last_position : Vector3
var manual_interpolation : bool = false
var velocity : Vector3		# used for manual interpolation after world wrapping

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
	visual.physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	get_tree().physics_frame.connect(on_physics_frame)
	game_object_parent.tree_exiting.connect(game_object_exitting_tree)
	var remote_transform = RemoteTransform3D.new()
	remote_transform.update_position = false
	remote_transform.update_rotation = true
	remote_transform.update_scale = true
	(func():
		# Deferred operations are done here because we need get_path() to return
		# the reparented path rather than the path before the reparent()
		# calling remote_transform.set_deferred("remote_path", visual.get_path())
		# sets remote_path at the end of the frame, but get_path() is called in
		# ready and has the wrong value
		game_object_parent.add_child(remote_transform)
		remote_transform.remote_path = visual.get_path()
		visual.global_position = SaviorGame.GetWrappedPosition(game_object_parent.get_global_transform_interpolated().origin)
	).call_deferred()
	# Make sure this goes last in processing
	process_priority = 2147483648


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(_delta):
	if visual == null:
		return
	if manual_interpolation:
		# Update the position ourself since there's no physics interpolation going on right now
		visual.global_position += velocity
	else:
		visual.global_position = SaviorGame.GetWrappedPosition(game_object_parent.get_global_transform_interpolated().origin)
		velocity = visual.global_position - last_position
		last_position = global_position

func on_physics_frame():
	manual_interpolation = false

func on_world_wrap():
	# When a game object is world wrapped, physics interpolation is reset.
	# This is a problem for seamless world wrapping because it means there's
	# no interpolation data until the next physics tick. This means the game
	# object's interpolated position remains stationary until the next tick when
	# it's position changes. So on world wrap, until the next physics tick, we
	# manually update the visual's position.
	# set_deffered() is used here to ensure that manual_interpolation doesn't get
	# reset the same frame it is set
	set_deferred("manual_interpolation", true)

func game_object_exitting_tree():
	visual.queue_free()
	visual = null
	queue_free()
	var tree = get_tree()
	# Check if the tree is there because this will also trigger on scene changes
	if tree != null:
		tree.physics_frame.disconnect(on_physics_frame)
	game_object_parent.tree_exiting.disconnect(game_object_exitting_tree)
