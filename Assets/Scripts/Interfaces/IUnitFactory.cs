using UnityEngine;

public interface IUnitFactory
{
    IUnit CreateRandomUnit(UnitConfig unitConfig, Color armyColor, GameObject unitPrefab, Vector3 position, Transform parent);
}