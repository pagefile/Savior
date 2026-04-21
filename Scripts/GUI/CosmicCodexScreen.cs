using Godot;
using System;

public partial class CosmicCodexScreen : MenuScreen
{
    [Export]
    private Node3D _pedastel;       // Rotates the model in the 3D view
    [Export]
    private float _pedastelRotationSpeed = 5f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        float deltaf = (float)delta;
        _pedastel.Rotate(Vector3.Up, Mathf.DegToRad(_pedastelRotationSpeed) * deltaf);
	}

    public void ExitCosmicCodex()
    {
        ChangeToPreviousScreen();
    }
}
