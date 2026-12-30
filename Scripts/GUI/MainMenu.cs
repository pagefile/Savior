using Godot;
using System;

public partial class MainMenu : MenuScreen
{
    [Export]
    private PackedScene _startingLevel;
    [Export]
    private PackedScene _optionsScreen;
    [Export]
    private PackedScene _extraScreen;
    [Export]
    private Campaign _normalCampaign;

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
        // TODO: Pass the campaign info to campaign manager
        CampaignManager.Instance.BeginCampaign(_normalCampaign);
    }

    public void OnOptions()
    {

    }

    public void OnExtraMenu()
    {
        ChangeToMenuScreen(_extraScreen);
    }

    public void OnExitGame()
    {
        GetTree().Quit();
    }

    public void OnMenuShipDestroyed()
    {
        // TODO: Spawn an enemy at osme point to destroy the ship and start attract mode
    }
}
