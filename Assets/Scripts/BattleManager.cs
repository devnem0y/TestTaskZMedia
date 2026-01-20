using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private ArmyConfig[] _armyConfigs;
    [SerializeField] private UnitConfig _unitConfig;
    
    [SerializeField] private UI _ui; // TODO: Для простоты отображения, для тестового задания пойдет
    
    private readonly List<IArmy> _armies = new();
    
    private bool _isRunning;

    private void Start()
    {
        var _unitFactory = new UnitFactory();
        
        _armies.Add(new Army(1));
        _armies.Add(new Army(2));

        for (var i = 0; i < _armies.Count; i++)
        {
            var army = _armies[i];
            var armyConfig = _armyConfigs[i];
            
            for (var j = 0; j < armyConfig.NumberOfUnits; j++)
            {
                var unitStartPosition = armyConfig.SpawnPosition + new Vector3(j * 2, 0, 0);
                var unit = _unitFactory.CreateRandomUnit(
                    _unitConfig, 
                    armyConfig.Color, 
                    armyConfig.UnitPrefab, 
                    unitStartPosition, transform);
                
                army.AddUnit(unit);
            }
        }
        
        _isRunning = true;
    }

    private void Update()
    {
        if (!_isRunning) return;
        if (CheckAndHandleDefeatedArmy()) return;
        
        for (var i = 0; i < _armies.Count; i++)
        {
            var attackingArmy = _armies[i];
            var targetArmy = _armies[(i + 1) % _armies.Count];
            ProcessArmy(attackingArmy, targetArmy);
        }
    }
    
    private static void ProcessArmy(IArmy attackingArmy, IArmy targetArmy)
    {
        foreach (var unit in attackingArmy.AliveUnits)
        {
            var target = targetArmy.GetNearestEnemy(unit.Position, targetArmy.AliveUnits);
            unit.SetTarget(target);

            if (target == null) continue;
            
            var engagementPoint = targetArmy.GetUnitEngagementPoint(unit, target);
            unit.SetDestination(engagementPoint);
            unit.UpdateMove();
            unit.UpdateAttack();
        }
    }
    
    private bool CheckAndHandleDefeatedArmy()
    {
        for (var i = 0; i < _armies.Count; i++)
        {
            if (!_armies[i].IsDefeated) continue;
            var title = $"Армия {i + 1} поражена.";
            Debug.Log(title);
            _ui.Show(title);
            _isRunning = false;
            return true;
        }
        
        return false;
    }
}
