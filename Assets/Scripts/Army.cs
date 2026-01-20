using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Army : IArmy
{
    private readonly List<IUnit> _units = new();

    public int id { get; }
    public IEnumerable<IUnit> AliveUnits => _units.Where(u => u.IsAlive);
    public bool IsDefeated => !AliveUnits.Any();
    
    public Army(int id) => this.id = id;
    public void AddUnit(IUnit unit) => _units.Add(unit);
    
    public IUnit GetNearestEnemy(Vector3 position, IEnumerable<IUnit> enemies)
    {
        return enemies
            .Where(e => e.IsAlive)
            .OrderBy(e => Vector3.Distance(position, e.Position))
            .FirstOrDefault();
    }
    
    public Vector3 GetUnitEngagementPoint(IUnit unit, IUnit target)
    {
        return target.Position + (unit.Position - target.Position).normalized * 1f;
    }
}