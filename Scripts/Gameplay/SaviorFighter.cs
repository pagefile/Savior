using Godot;
using System;

public partial class SaviorFighter : CharacterBody3D
{
    [Export]
    private float _maxSpeed;
    [Export]
    private float _acceleration;
    [Export]
    private float _dragFactor;  // Applies drag when there's no thrust as a loss of a percentage of speed
    [Export]
    private float _verticalSpeed;

    bool _shoot;
    bool _bomb;
    bool _warp;
    bool _reverse;
    float _upDown;

    public override void _Process(double delta)
    {
        if(Input.IsActionJustPressed("Shoot"))
        {
            _shoot = true;
        }
        if(Input.IsActionJustPressed("Bomb"))
        {
            _bomb = true;
        }
        if(Input.IsActionJustPressed("Warp"))
        {
            _warp = true;
        }
        if(Input.IsActionJustPressed("Reverse"))
        {
            _reverse = true;
        }
        _upDown = Input.GetAxis("Down", "Up");
    }

    public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;
        float speed = velocity.Length();

        if(Input.IsActionPressed("Thrust"))
        {
            velocity += -Basis.Z * (_acceleration * (float)delta);
            if(speed > _maxSpeed)
            {
                velocity = velocity.LimitLength(_maxSpeed);
            }
            if(velocity.Dot(-Basis.Z) < 0f)
            {
                // Apply drag when thrusting while going backwards to decrease the time it takes to change velocity
                velocity = velocity.LimitLength(speed - (speed * _dragFactor * (float)delta));
            }
        }
        else
        {
            velocity = velocity.LimitLength(speed - (speed * _dragFactor * (float)delta));
        }

        velocity.Y = _verticalSpeed * _upDown;

        if(_reverse)
        {
            _reverse = false;
            Rotate(Vector3.Up, Mathf.Pi);
        }

		Velocity = velocity;
		MoveAndSlide();
	}
}
