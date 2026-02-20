using Godot;
using System;
using System.Collections.Generic;

public partial class MainMenuFrame : Node3D
{
    [Export]
    private PackedScene _defaultMenu;
    [Export]
    private SaviorFighter _menuShip;

    private MenuScreen _currentScreen;
    private Stack<MenuScreen> _screens;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        _screens = new Stack<MenuScreen>();
        changeMenuScreens(_defaultMenu);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void changeMenuScreens(PackedScene nextMenuScreen)
    {
        // TODO: Implement transitions
        if(_currentScreen != null)
        {
            _currentScreen.Disconnect(MenuScreen.SignalName.ChangeMenuScreen, new Callable(this, MethodName.changeMenuScreens));
            _currentScreen.Disconnect(MenuScreen.SignalName.PreviousMenuScreen, new Callable(this, MethodName.OnPreviousMenuScreen));
            RemoveChild(_currentScreen);
            _screens.Push(_currentScreen);
        }
        _currentScreen = nextMenuScreen.Instantiate<MenuScreen>();
        _currentScreen.Connect(MenuScreen.SignalName.ChangeMenuScreen, new Callable(this, MethodName.changeMenuScreens));
        _currentScreen.Connect(MenuScreen.SignalName.PreviousMenuScreen, new Callable(this, MethodName.OnPreviousMenuScreen));
        if(!_currentScreen.ShipEnabled)
        {
            RemoveChild(_menuShip);
        }
        else if(_menuShip.GetParent() != this)
        {
            AddChild(_menuShip);
        }
        AddChild(_currentScreen);
    }

    public void OnPreviousMenuScreen()
    {
        // It shouldn't equal null but let's be safe
        if(_currentScreen != null)
        {
            _currentScreen.Disconnect(MenuScreen.SignalName.ChangeMenuScreen, new Callable(this, MethodName.changeMenuScreens));
            _currentScreen.Disconnect(MenuScreen.SignalName.PreviousMenuScreen, new Callable(this, MethodName.OnPreviousMenuScreen));
            _currentScreen.QueueFree();
        }
        if(_screens.Count > 0)
        {
            _currentScreen = _screens.Pop();
            _currentScreen.Connect(MenuScreen.SignalName.ChangeMenuScreen, new Callable(this, MethodName.changeMenuScreens));
            _currentScreen.Connect(MenuScreen.SignalName.PreviousMenuScreen, new Callable(this, MethodName.OnPreviousMenuScreen));
            AddChild(_currentScreen);
        }
        if(!_currentScreen.ShipEnabled)
        {
            RemoveChild(_menuShip);
        }
        else if(_menuShip.GetParent() != this)
        {
            AddChild(_menuShip);
        }
    }
}
