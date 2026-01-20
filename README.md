Гибкая слабосвязанная архитектура с минимальными абстракциями.

`IUnit` - Контракт юнита
```csharp
public interface IUnit
{
    bool IsAlive { get; }
    Vector3 Position { get; }
    bool HasReachedTarget { get; } // Флаг достижения цели
    
    void TakeDamage(float damage);
    void SetDestination(Vector3 destination);
    void SetTarget(IUnit target);
    void UpdateMove();
    void UpdateAttack();
}
```

`IArmy` - Контракт армии
```csharp
public interface IArmy
{
    int id { get; }
    IEnumerable<IUnit> AliveUnits { get; } // Только живые юниты
    bool IsDefeated { get; } // Состояние армии
    
    void AddUnit(IUnit unit);
    IUnit GetNearestEnemy(Vector3 position, IEnumerable<IUnit> enemies);
    Vector3 GetUnitEngagementPoint(IUnit unit, IUnit target); // Точка атаки
}
```

`IUnitFactory` - Фабрика юнитов
```csharp
public interface IUnitFactory
{
    IUnit CreateRandomUnit(...); // Отделяет логику создания юнитов
}
```


**Преимущества**:  
- Производительность через батчинговые вызовы
- Лёгкая замена компонентов через интерфейсы
- `BattleManager` централизованно управляет логикой
- Все параметры настраиваются через `ArmyConfig` и `UnitConfig` основанные на ScriptableObject
