using Godot;
using System;

// TODO: Break out the input into a controller class to add functionality for
// the menu ship and for attract mode
public partial class SaviorFighter : CharacterBody3D
{
    [Export]
    private float _maxSpeed;
    [Export]
    private float _acceleration;
    [Export]
    private float _reverseAccelScale;   // Scales acceleration while moving backwards
    [Export]
    private float _dragFactor;  // Applies drag when there's no thrust as a loss of a percentage of speed
    [Export]
    private float _verticalSpeed;
    [Export]
    private Marker3D _laserPoint;
    [Export]
    private PackedScene _laserProjectile;
    [Export]
    private MeshInstance3D _shipMesh;   // Used for wrapping visual elements

    [Signal]
    public delegate void DirectionChangedEventHandler(float direction);
    [Signal]
    public delegate void ShipDestroyedEventHandler();

    bool _shoot;
    bool _bomb;
    bool _warp;
    bool _reverse;
    float _upDown;

    public float SpeedRatio
    {
        get { return Math.Abs(Velocity.Z) / _maxSpeed; }
    }

    public override void _Ready()
    {
        
    }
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
        float scale = 1f;

        if(Input.IsActionPressed("Thrust"))
        {
            if(-GlobalBasis.Z.Dot(velocity) < 0f)
            {
                scale = _reverseAccelScale;
            }
            velocity += -GlobalBasis.Z * (_acceleration * scale * (float)delta);
            if(Mathf.Abs(velocity.Z) > _maxSpeed)
            {
                speed = _maxSpeed;
                velocity.Z = _maxSpeed * Mathf.Sign(velocity.Z);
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
            EmitSignal(SignalName.DirectionChanged, Mathf.Sign(-Transform.Basis.Z.Z));
        }

        if(_shoot)
        {
            _shoot = false;
            ShootLaser();
        }

		Velocity = velocity;
		MoveAndSlide();
	}

// Shooty tooty
public void ShootLaser()
    {
        Projectile projectile = _laserProjectile.Instantiate<Projectile>();
        projectile.Position = _laserPoint.GlobalPosition;
        projectile.Rotation = _laserPoint.GlobalRotation;
        projectile.AddVelocity(Velocity);       // This keeps the ship from "catching up" to the lasers
        GetTree().Root.AddChild(projectile);
    }

    private void OnShipDestroyed()
    {
        // TODO: Play spiffy explosion effects
        EmitSignal(SignalName.ShipDestroyed);
    }
}
