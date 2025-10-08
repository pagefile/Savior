#if TOOLS
using Godot;
using System;

[Tool]
public partial class HealthNode : EditorPlugin
{
    private const string _basePath = "res://addons/health_node";

    public override void _EnterTree()
    {
        Script nodeScript = GD.Load<Script>($"{_basePath}/HealthBar.cs");
        Texture2D nodeIcon = GD.Load<Texture2D>($"{_basePath}/HealthNode.png");
        AddCustomType("HealthBar", "Node", nodeScript, nodeIcon);
    }

    public override void _ExitTree()
    {
        RemoveCustomType("HealthBar");
    }
}

#endif