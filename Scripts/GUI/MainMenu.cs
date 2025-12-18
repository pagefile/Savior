using Godot;
using System;

public partial class MainMenu : Node
{
    [Export]
    private PackedScene _startingLevel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void OnStartGame()
    {
        // TODO: Make our own level manager or something
        GetTree().ChangeSceneToPacked(_startingLevel);
    }

    public void OnExitGame()
    {
        GetTree().Quit();
    }

    public void OnMenuShipDestroyed()
    {

    }
}
