using UnityEngine;

[CreateAssetMenu(fileName = "ArmyConfig", menuName = "Config/ArmyConfig")]
public class ArmyConfig : ScriptableObject
{
    [SerializeField] private int _numberOfUnits;
    public int NumberOfUnits => _numberOfUnits;
    
    [SerializeField] private Vector3 _spawnPosition;
    public Vector3 SpawnPosition => _spawnPosition;
    
    [SerializeField] private GameObject _unitPrefab;
    public GameObject UnitPrefab => _unitPrefab;
    
    [SerializeField] private Color _color;
    public Color Color => _color;
}
