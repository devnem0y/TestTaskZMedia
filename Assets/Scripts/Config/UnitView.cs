using UnityEngine;

[System.Serializable]
public class UnitView
{
    [SerializeField] private Mesh _meshCube;
    public Mesh MeshCube => _meshCube;
    
    [SerializeField] private Mesh _meshSphere;
    public Mesh MeshSphere => _meshSphere;
    
    [SerializeField] private Color _colorBlue;
    public Color ColorBlue => _colorBlue;
    
    [SerializeField] private Color _colorGreen;
    public Color ColorGreen => _colorGreen;
    
    [SerializeField] private Color _colorRed;
    public Color ColorRed => _colorRed;
    
    [SerializeField] private Vector3 _sizeSmall;
    public Vector3 SizeSmall => _sizeSmall;
    
    [SerializeField] private Vector3 _sizeBig;
    public Vector3 SizeBig => _sizeBig;

    public UnitView(Mesh meshCube, Mesh meshSphere, Color colorBlue, Color colorGreen, Color colorRed, Vector3 sizeSmall, Vector3 sizeBig)
    {
        _meshCube = meshCube;
        _meshSphere = meshSphere;
        _colorBlue = colorBlue;
        _colorGreen = colorGreen;
        _colorRed = colorRed;
        _sizeSmall = sizeSmall;
        _sizeBig = sizeBig;
    }
        
}