using Godot;
using System;

[GlobalClass]
public partial class RandomWeight : Resource
{
    [Export]
    private Resource _resource;
    [Export]
    private float _weight;
}
