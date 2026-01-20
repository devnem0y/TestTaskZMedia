using UnityEngine;

[System.Serializable]
public class UnitStats
{
    [SerializeField] private float _health;
    public float Health => _health;
    
    [SerializeField] private float _attack;
    public float Attack => _attack;
    
    [SerializeField] private float _speed;
    public float Speed => _speed;
    
    [SerializeField] private float _attackSpeed;
    public float AttackSpeed => _attackSpeed;

    public UnitStats(float health, float attack, float speed, float attackSpeed)
    {
        _health = health;
        _attack = attack;
        _speed = speed;
        _attackSpeed = attackSpeed;
    }
}