using Godot;
using System;

public partial class DebugHud : CanvasLayer
{
    [Export]
    private Label _fpsCounter;

    private bool _showing = false;
    private bool _lastKeyState = false;     // Because Input doesn't provide this functionality...

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if(Input.IsKeyPressed(Key.Quoteleft) && !_lastKeyState)
        {
            _showing = !_showing;
            Visible = _showing;
            _lastKeyState = true;
        }
        else if(!Input.IsKeyPressed(Key.Quoteleft) && _lastKeyState)
        {
            _lastKeyState = false;
        }
            
        _fpsCounter.Text = "FPS: " + Engine.Singleton.GetFramesPerSecond();
	}
}
