using Godot;
using System;

public partial class DebugHud : CanvasLayer
{
    [Export]
    private Label _fpsCounter;

    private static DebugHud _instance;

    public static DebugHud Instance
    {
        get { return _instance; }
    }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        if(_instance == null)
        {
            _instance = this;
        }
        Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if(Input.IsActionJustPressed("DebugHUD"))
        {
            Visible = !Visible;
        }

        _fpsCounter.Text = "FPS: " + Engine.Singleton.GetFramesPerSecond();
	}
}
