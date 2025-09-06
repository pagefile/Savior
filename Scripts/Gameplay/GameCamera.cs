using Godot;
using System;

public partial class GameCamera : Camera3D
{
    [Export]
    private CharacterBody3D _followObject;
    [Export]
    private float _offset;
    [Export]
    private float _moveSpeed;
    [Export]
    private float _backstopOffset;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Man I hate not being able to modify a single property of a class/strcut because what I get is from a field.
        Vector3 newPos = Position;
        newPos.Z = _followObject.Position.Z + _offset * -Mathf.Sign(_followObject.Basis.Z.Z);
        Position = newPos;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        //// Update Camera position
        float target = _followObject.Position.Z + (-_followObject.Basis.Z.Z * _offset);
        float backstop = _followObject.Position.Z - (-_followObject.Basis.Z.Z * _backstopOffset);
        float cameraMoveSpeed = _moveSpeed;
        float overshootCheck = target;
        //// Check backstop
        //if(Mathf.Sign(backstop - _followObject.Position.Z) == Mathf.Sign(Position.Z - _followObject.Position.Z) &&
        //   Mathf.Abs(backstop - _followObject.Position.Z) < Mathf.Abs(Position.Z - _followObject.Position.Z))
        //{
        //    cameraMoveSpeed += Mathf.Abs(_followObject.Velocity.Z);
        //    overshootCheck = backstop;
        //}
        //if(Mathf.Sign(_followObject.Basis.Z.Z) != Mathf.Sign(_followObject.Velocity.Z))
        //{
        //    cameraMoveSpeed -= Mathf.Abs(_followObject.Velocity.Z);
        //}
        //float newPosZ = Position.Z + (cameraMoveSpeed * (float)delta) * Mathf.Sign(target - Position.Z);
        float newPosZ = Mathf.Lerp(Position.Z, target, 0.01f);
        Vector3 newPosition = Position;

        //// Correct overshoot
        //if(Mathf.Sign(overshootCheck - newPosZ) != Mathf.Sign(overshootCheck - Position.Z))
        //{
        //    newPosZ = overshootCheck;
        //}
        newPosition.Z = newPosZ;
        Position = newPosition;
    }
}
