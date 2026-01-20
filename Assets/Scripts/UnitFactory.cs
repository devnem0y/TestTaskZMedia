using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnitFactory : IUnitFactory
{
    private float _health;
    private float _attack;
    private float _speed;
    private float _attackSpeed;
    
    private UnitForm _form;
    private UnitSize _size;
    private UnitColor _color;
    
    public IUnit CreateRandomUnit(UnitConfig unitConfig, Color armyColor, GameObject unitPrefab, Vector3 position, Transform parent)
    {
        _form = (UnitForm)Enum.GetValues(typeof(UnitForm)).GetValue(UnityEngine.Random.Range(0, 2));
        _size = (UnitSize)Enum.GetValues(typeof(UnitSize)).GetValue(UnityEngine.Random.Range(0, 2));
        _color = (UnitColor)Enum.GetValues(typeof(UnitColor)).GetValue(UnityEngine.Random.Range(0, 3));
        
        return CreateUnit(unitConfig, armyColor, unitPrefab, position, parent);
    }

    private IUnit CreateUnit(UnitConfig unitConfig, Color armyColor, GameObject unitPrefab, Vector3 position, Transform parent)
    {
        var unitObj = Object.Instantiate(unitPrefab, position, Quaternion.identity, parent);
        var unit = unitObj.GetComponent<Unit>();

        if (unit == null) return null;
        
        _health = unitConfig.BaseStats.Health;
        _attack = unitConfig.BaseStats.Attack;
        _speed = unitConfig.BaseStats.Speed;
        _attackSpeed = unitConfig.BaseStats.AttackSpeed;
        
        ApplyModifiers(unitConfig);
        
        var mesh = _form switch
        {
            UnitForm.CUBE => unitConfig.View.MeshCube,
            UnitForm.SPHERE => unitConfig.View.MeshSphere,
            _ => null
        };
        
        var color = _color switch
        {
            UnitColor.BLUE => unitConfig.View.ColorBlue,
            UnitColor.GREEN => unitConfig.View.ColorGreen,
            UnitColor.RED => unitConfig.View.ColorRed,
            _ => default
        };
        
        var size = _size switch
        {
            UnitSize.SMALL => unitConfig.View.SizeSmall,
            UnitSize.BIG=> unitConfig.View.SizeBig,
            _ => new Vector3(1, 1, 1)
        };

        var unitStats = new UnitStats(_health, _attack, _speed, _attackSpeed);
        unit.Init(unitStats, mesh, color, size, armyColor);
        
        return unit;
    }
    
    private void ApplyModifiers(UnitConfig unitConfig)
    {
        var formPair = unitConfig.FormModifiers.FirstOrDefault(m => m.form == _form);
        var sizePair = unitConfig.SizeModifiers.FirstOrDefault(m => m.size == _size);
        var colorPair = unitConfig.ColorModifiers.FirstOrDefault(m => m.color == _color);
        
        ApplyModifier(formPair.modifier);
        ApplyModifier(sizePair.modifier);
        ApplyModifier(colorPair.modifier);
    }

    private void ApplyModifier(StatModifier modifier)
    {
        _health += modifier.HealthModifier;
        _attack += modifier.AttackModifier;
        _speed += modifier.SpeedModifier;
        _attackSpeed += modifier.AttackSpeedModifier;
    }
}