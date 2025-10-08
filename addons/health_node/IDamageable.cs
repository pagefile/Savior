using Godot;
using System;

public interface IDamageable
{
    public float TakeDamage(float amount);
    public float HealDamage(float amount);
    
}
