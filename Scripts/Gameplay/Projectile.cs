using Godot;
using Godot.Collections;
using System;

public partial class Projectile : Area3D
{
    [Export]
    private PackedScene _projectileScene;
    [Export]
    private float _speed;
    [Export]
    private float _damage = 1f;
    [Export]
    private bool _collideWithAreas = false;
    [Export]
    private bool _collideWithBodies = true;
    [Export]
    private bool _explodeOnCollision = true;
    [Export]
    private float _gravityScale = 1f;
    [Export]
    private CollisionShape3D _collisionShape;

    private PhysicsDirectSpaceState3D _directSpaceState;
    private PhysicsShapeQueryParameters3D _shapeCastQuery;
    private Vector3 _gravity;
    private Vector3 _velocity;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

        _directSpaceState = GetWorld3D().DirectSpaceState;
        _shapeCastQuery = new PhysicsShapeQueryParameters3D();
        _shapeCastQuery.ShapeRid = _collisionShape.Shape.GetRid();
        _shapeCastQuery.Shape = _collisionShape.Shape;
        _shapeCastQuery.CollisionMask = CollisionMask;
        _shapeCastQuery.CollideWithAreas = _collideWithAreas;
        _shapeCastQuery.CollideWithBodies = _collideWithBodies;
        // TODO: Get gravity
        float gravityAcceleration = (float)ProjectSettings.Singleton.GetSetting("physics/3d/default_gravity");
        _gravity = (Vector3)ProjectSettings.Singleton.GetSetting("physics/3d/default_gravity_vector") * gravityAcceleration * _gravityScale;
        _velocity = -GlobalBasis.Z * _speed;
	}

	public override void _PhysicsProcess(double delta)
	{
        // Update velocity
        _velocity += _gravity * (float)delta;

        Vector3 motion = _velocity * (float)delta;
        _shapeCastQuery.Transform = Transform;
        _shapeCastQuery.Motion = motion;

        // Check for collision
        float[] results = _directSpaceState.CastMotion(_shapeCastQuery);

        // Check to see if there was a collision and what it collided with
        if(results[0] != 1f && results[1] != 1f)
        {
            _shapeCastQuery.Transform = _collisionShape.GlobalTransform.Translated(motion * results[1]);
            Array<Dictionary> collisionResults = _directSpaceState.IntersectShape(_shapeCastQuery, 1);
            // Do things to the other collider
            if(collisionResults.Count > 0)
            {
                // Just use the first one
                Variant collider = collisionResults[0]["collider"];
                Node hitObject = (Node)collider;
                HealthBar hbar = hitObject.GetHealthBar();
                if(hbar != null)
                {
                    hbar.TakeDamage(_damage);
                }
                Position = motion * results[1];
                // TODO: Add explody bits to the projectile
                QueueFree();
            }
        }
        else
        {
            Position += motion * results[0];
        }
	}

    public void AddVelocity(Vector3 velocity)
    {
        // Useful for adding velocity of the shooter
        _velocity += velocity;
    }
}
