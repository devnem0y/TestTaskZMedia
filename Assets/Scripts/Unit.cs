using UnityEngine;

public class Unit : MonoBehaviour, IUnit
{
    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private MeshRenderer _meshMarker;
    [SerializeField] private Transform _meshTransform;
    
    private float _health;
    private float _attack;
    private float _speed;
    private float _attackSpeed;
    
    private IUnit _target;
    private Vector3 _destination;
    private float _nextAttackTime;
    
    public bool IsAlive => _health > 0;
    public Vector3 Position => transform.position;
    public bool HasReachedTarget => Vector3.Distance(Position, _destination) < 0.5f;

    public void Init(UnitStats stats, Mesh mesh, Color color, Vector3 size, Color armyColor)
    {
        _health = stats.Health;
        _attack = stats.Attack;
        _speed = stats.Speed;
        _attackSpeed = stats.AttackSpeed;
        
        _meshFilter.mesh = mesh;
        _meshRenderer.material.color = color;
        _meshTransform.localScale = size;
        _meshMarker.material.color = armyColor;
        
        if (IsAlive) return;
        Destroy(gameObject);
    }
    
    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        _health -= damage;

        if (!(_health <= 0f)) return;
        
        _health = 0f;
        Destroy(gameObject);
    }

    public void SetDestination(Vector3 destination)
    {
        _destination = destination;
    }

    public void SetTarget(IUnit target)
    {
        _target = target;
    }

    public void UpdateMove()
    {
        if (_destination != default)
        {
            transform.position = Vector3.MoveTowards(
                Position, 
                _destination, 
                _speed * Time.deltaTime
            );
        }
    }

    public void UpdateAttack()
    {
        if (!HasReachedTarget || _target is not { IsAlive: true }) return;
        
        if (Time.time < _nextAttackTime) return;
        
        _target.TakeDamage(_attack);
        _nextAttackTime = Time.time + 1f / _attackSpeed;
    }
}