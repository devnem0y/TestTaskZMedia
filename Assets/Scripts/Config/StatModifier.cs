using System;
using UnityEngine;

[Serializable]
public struct StatModifier
{
    [SerializeField] private float _healthModifier;
    public float HealthModifier => _healthModifier;
    
    [SerializeField] private float _attackModifier;
    public float AttackModifier => _attackModifier;
    
    [SerializeField] private float _speedModifier;
    public float SpeedModifier => _speedModifier;
    
    [SerializeField] private float _attackSpeedModifier;
    public float AttackSpeedModifier => _attackSpeedModifier;
}
