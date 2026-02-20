using Godot;
using System;

public partial class ExtraMenu : MenuScreen
{
    [Export]
    private PackedScene _cosmicCodexScreen;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void on_codex_selected()
    {
        ChangeToMenuScreen(_cosmicCodexScreen);
    }
    public void on_cheats_selected()
    {

    }
    public void on_back_selected()
    {
        ChangeToPreviousScreen();
    }
}
