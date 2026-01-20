using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitConfig", menuName = "Config/UnitConfig")]
public class UnitConfig : ScriptableObject
{
    [SerializeField] private UnitStats _baseStats;
    public UnitStats BaseStats => _baseStats;
    
    [SerializeField] private FormModifierPair[] _formModifiers;
    public IEnumerable<FormModifierPair> FormModifiers => _formModifiers;
    
    [SerializeField] private SizeModifierPair[] _sizeModifiers;
    public IEnumerable<SizeModifierPair> SizeModifiers => _sizeModifiers;
    
    [SerializeField] private ColorModifierPair[] _colorModifiers;
    public IEnumerable<ColorModifierPair> ColorModifiers => _colorModifiers;
    
    [SerializeField] private UnitView _view;
    public UnitView View => _view;
}