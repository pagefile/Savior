using Godot;
using System;

[GlobalClass]
public partial class CodexEntry : Resource
{
    [Export]
    private String _name;
    [Export(PropertyHint.MultilineText)]
    private String _description;
    [Export]
    private PackedScene _model;
    [Export]
    private Vector3 _modelOffset;
}
