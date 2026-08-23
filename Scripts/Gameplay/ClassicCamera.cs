using Godot;
using System;
using System.Runtime.CompilerServices;

// Follow camera meant to mimic the behavior of the camera in classic arcade Defender
public partial class ClassicCamera : Camera3D
{
    [Export]
    private SaviorFighter _followObject;
    [Export]
    private float _maxOffset = 50f;
    [Export]
    private float _minOffset = 40f;
    [Export]
    private float _moveSpeed = 50f;

    private float _currentOffset;   // Current end offset
    private float _targetOffset;    // Target offset of camera moving towards _currentOffset
    private float _direction;       // Direction target offset is moving

    // Sets offset between _minOffset and _maxOffset based on level (between 0 and 1)
    public void SetOffsetLevel(float level)
    {
        _currentOffset = Mathf.Remap(Mathf.Max(level, 0.5f), 0.5f, 1f, _maxOffset, _minOffset);
    }

	public override void _Ready()
	{
        _currentOffset = _maxOffset;
        _targetOffset = 0f;
        _direction = Mathf.Sign(-_followObject.Basis.Z.Z);
        _followObject.DirectionChanged += OnChangeDirection;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
        SetOffsetLevel(_followObject.SpeedRatio);
        _targetOffset += _moveSpeed * (float)delta;
        if(_targetOffset > _currentOffset)
        {
            _targetOffset = _currentOffset;
        }
        Vector3 targetPosition = _followObject.GlobalPosition;
        targetPosition.Z += _targetOffset * _direction;
        Vector3 wrappedVectorTo = SaviorGame.Instance.WrappedVectorTo(GlobalPosition, targetPosition);
        targetPosition = GlobalPosition + wrappedVectorTo;
        wrappedVectorTo = targetPosition - GlobalPosition;
        float moveDirection = Mathf.Sign(wrappedVectorTo.Z);

        float targetOffsetDirection = _targetOffset * _direction;
        //float moveDirection = Mathf.Sign((_followObject.Position.Z + targetOffsetDirection) - Position.Z);
        if(!Mathf.IsEqualApprox(Mathf.Sign(moveDirection), Mathf.Sign(_direction)))
        {
            return;
        }
        Vector3 newPos = Position;
        newPos.Z += moveDirection * _moveSpeed * (float)delta;
        if(Mathf.Abs(newPos.Z - Position.Z) > Mathf.Abs(((_followObject.Position.Z + targetOffsetDirection) - Position.Z)))
        {
            newPos.Z = targetOffsetDirection + _followObject.Position.Z;
        }
        Position = newPos;
	}

    // TODO: Add signal to SaviorFighter for switching directions
    public void OnChangeDirection(float direction)
    {
        _direction = direction;
        _targetOffset = 0f;
    }
}
