using Godot;
using System;

// Follow camera that uses force from Hook's law as velocity for the camera
// F = -kx
public partial class GameCamera : Camera3D
{
    [Export]
    private SaviorFighter _followObject;
    [Export]
    private float _targetOffset;
    [Export]
    private float _cameraStiffness;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        Position = GetTargetPosition();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
        // Formula for Hook's law for a spring, with force being used as velocity of the camera
        Vector3 targetPosition = GetTargetPosition();
        float extension = Position.Z - targetPosition.Z;
        float velZ = -_cameraStiffness * extension;
        Vector3 velocity = new Vector3(0f, 0f, velZ * (float)delta);
        Position += velocity;
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 targetPosition = Position;
        targetPosition.Z = _followObject.Position.Z + _targetOffset * -Mathf.Sign(_followObject.Basis.Z.Z);
        return targetPosition;
    }
}
