using Godot;
using System;

public partial class SaviorGame : Node
{
    [Export]
    private float WorldSize = 100f;    // Width of the world

    [Export]
    public float ZBoundary;            // coordinate where the world wraps
    private static SaviorGame _instance;

    public static SaviorGame Instance
    {
        get { return _instance; }
    }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Initialize instance and internal variables
        if(_instance == null)
        {
            _instance = this;
        }
        ZBoundary = WorldSize / 2f;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public Vector3 WrappedVectorTo(Vector3 from, Vector3 to)
    {
        Vector3 transPos = to - from;
        transPos.Z += ZBoundary;
        transPos.Z = (float)Mathf.PosMod((double)transPos.Z, (double)SaviorGame.Instance.WorldSize);
        transPos.Z -= ZBoundary;
        return transPos;
    }

    // Returns the wrapped position of the given postion according to the
    // main camera postion
    public Vector3 GetWrappedPosition(Vector3 position)
    {
        Camera3D camera = GetViewport().GetCamera3D();
        Vector3 cameraFieldPosition = new Vector3(0f, camera.GlobalPosition.Y, camera.GlobalPosition.Z);
        Vector3 vectorTo = WrappedVectorTo(cameraFieldPosition, position);
        return cameraFieldPosition + vectorTo;
    }

    // Returns the wrapped position of a given postion relative to a given
    // object
    public Vector3 GetWrappedPosition(Vector3 position, Node3D relativeTo)
    {
        Vector3 fieldPosition = new Vector3(0f, relativeTo.GlobalPosition.Y, relativeTo.GlobalPosition.Z);
        Vector3 vectorTo = WrappedVectorTo(fieldPosition, position);
        return fieldPosition + vectorTo;
    }
}
