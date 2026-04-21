using Godot;
using System;

// TODO: Because Godot is stupid and can't handle circular references in packed scenes for
// some reason, MenuScreen is going to have to store a list of the previous screens to get
// back to them. Not difficult but tedious and stupid
public partial class MenuScreen : Node3D
{
    [Export]
    public bool ShipEnabled = true;
    [Signal]
    public delegate void ChangeMenuScreenEventHandler(PackedScene screen);
    [Signal]
    public delegate void PreviousMenuScreenEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void ChangeToMenuScreen(PackedScene menu_screen)
    {
        EmitSignal(SignalName.ChangeMenuScreen, menu_screen);
    }

    public void ChangeToPreviousScreen()
    {
        EmitSignal(SignalName.PreviousMenuScreen);
    }
}
