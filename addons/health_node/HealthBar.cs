using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class HealthBar : Node, IDamageable
{
    [Export]
    float _maxHealth = 100f;

    [Signal]
    public delegate void HealthDamagedEventHandler(float amount);
    [Signal]
    public delegate void HealthHealedEventHandler(float amount);
    [Signal]
    public delegate void HealthDepletedEventHandler();

    public float CurrentHealth
    {
        get
        {
            return Mathf.Max(_currentHealth, 0f);
        }
        set
        {
            if(value > _currentHealth)
            {
                EmitSignal(SignalName.HealthHealed, value - _currentHealth);
            }
            else if(value < _currentHealth)
            {
                EmitSignal(SignalName.HealthDamaged, _currentHealth - value);
            }
            else if(value <= 0f)
            {
                EmitSignal(SignalName.HealthDepleted);
            }
            _currentHealth = Mathf.Min(value, _maxHealth);
        }
    }

    float _currentHealth;

    public override void _Ready()
    {
        _currentHealth = _maxHealth;
    }

    public float HealDamage(float amount)
    {
        EmitSignal(SignalName.HealthHealed, amount);
        _currentHealth += amount;
        return amount;
    }

    public float TakeDamage(float amount)
    {
        _currentHealth -= amount;
        EmitSignal(SignalName.HealthDamaged, amount);
        if(_currentHealth <= 0f)
        {
            EmitSignal(SignalName.HealthDepleted);
        }
        return amount;
    }
}

public static class HealthBarExtensions
{
    public static HealthBar GetHealthBar(this Node node)
    {
        return node.GetNodeOrNull<HealthBar>("./HealthBar");
    }
}
