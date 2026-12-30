extends Node

## Manages data between levels during gameplay and passes relevant info
## to lower level classes to keep the proper game state as the player
## progresses through levels

@export var current_campaign : Campaign
var current_level : int = 0

## Sets the current campaign and loads the first level
func begin_campaign(new_campaign : Campaign):
	# Set the new campaign and load the first level
	current_campaign = new_campaign
	if(new_campaign.levels.size() == 0):
		# Empty campaign for some reason. Log an error and abort
		push_error("Campaign with no levels passed to campaign_manager.begin_campaign(). Aborting campgain start.")
		return
