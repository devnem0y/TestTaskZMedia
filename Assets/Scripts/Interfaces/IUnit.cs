using UnityEngine;

public interface IUnit
{
    bool IsAlive { get; }
    Vector3 Position { get; }
    bool HasReachedTarget { get; }
    
    void TakeDamage(float damage);
    void SetDestination(Vector3 destination);
    void SetTarget(IUnit target);
    void UpdateMove();
    void UpdateAttack();
}