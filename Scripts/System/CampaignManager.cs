using Godot;
using System;

public partial class CampaignManager : Node
{
    // Singleton instance of CampaignManager. This should be the autoloaded instance
    static private CampaignManager _instance = null;
    static public CampaignManager Instance
    {
        get { return _instance; }
    }

    // Currently running campaign. This contains the level that the game
    // will progress through
    [Export]
    private Campaign _currentCampaign;
    
    // Current level of the campaign.
    private int _currentLevel = 0;

    public override void _Ready()
    {
        if(_instance == null)
        {
            GD.Print("Instance lol");
            _instance = this;
        }
    }

    public void BeginCampaign(Campaign newCampaign)
    {
        if(newCampaign == null)
        {
            GD.PushError("CampaignManager.BeginCampaign(): Null argument passed for newCampaign, aborting.");
        }
        _currentCampaign = newCampaign;
        if(_currentCampaign.Levels.Length == 0)
        {
            // Empty campaign for some reason. Log error and abort
            GD.PushError("CampaignManager.BeginCampaign(): Campaign with no levels passed, aborting.");
        }
        // TODO: Load Scene and initialize game state
        long levelID = _currentCampaign.Levels[_currentLevel].LevelUID;
        string levelPath = ResourceUid.GetIdPath(levelID);
        Resource res = ResourceLoader.Load(levelPath, "PackedScene");
        PackedScene levelScene = res as PackedScene;
        if(levelScene == null)
        {
            GD.PushError("CampaignManager.BeginCampaign(): Could not load level, wrong resource type");
        }
        GetTree().ChangeSceneToPacked(levelScene);
    }
}
