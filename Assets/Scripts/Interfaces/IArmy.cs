using System.Collections.Generic;
using UnityEngine;

public interface IArmy
{
    int id { get; }
    IEnumerable<IUnit> AliveUnits { get; }
    bool IsDefeated { get; }
    
    void AddUnit(IUnit unit);
    IUnit GetNearestEnemy(Vector3 position, IEnumerable<IUnit> enemies);
    Vector3 GetUnitEngagementPoint(IUnit unit, IUnit target);
}
