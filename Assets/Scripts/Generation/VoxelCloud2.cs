using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class VoxelCloud2 : MonoBehaviour
{
    public Mesh Mesh;
    public Material Material;
    public float VoxelSize;
    public float CaptureRadius;
    public int Captured;

    const int _batchSize = 1023;
    static readonly Vector3Int[] Dirs =
    {
        new(1, 0, 0), new(-1, 0, 0), new(0,1,0), new(0,-1,0),new(0,0,1),new(0,0,-1)
    };

    Transform _player;
    Matrix4x4 _localToWorld;

    Vector3Int _size;
    bool[] _cells; //Flat voxel grid
    int[] _slotOf;
    int[] _cellAtSlot;
    //batches are divided up into arrays as DrawMeshInstanced has a max of 1023 matrices per call
    //The first array acts as an index for the second array 
    Matrix4x4[][] _batches;
    int _instanceCount;

    //Create a flat index
    int CellIndex(int x, int y, int z) => x + _size.x * (y + _size.y * z);
    private void Awake()
    {
        _player = GameManager.Instance.Player.transform;
    }
    private void Update()
    {
        if (_cells == null)
            return;


        for (int b = 0; b < _batches.Length; b++)
        {
            int count = Mathf.Min(_batchSize, _instanceCount - b * _batchSize);
            if (count <= 0)
                break;

            Graphics.DrawMeshInstanced(Mesh, 0, Material, _batches[b], count);
        }

    }
    public void BuildCloud(Vector3Int size)
    {
        _size = size;
        _localToWorld = transform.localToWorldMatrix;
        int total = size.x * size.y * size.z;

        //Initialize arrays
        _cells = new bool[total];
        _slotOf = new int[total];
        _cellAtSlot = new int[total];
        System.Array.Fill(_slotOf, -1);

        _batches = new Matrix4x4[Mathf.CeilToInt(total/ (float)_batchSize)][];
        for (int i = 0; i < _batches.Length; i++)
        {
            _batches[i] = new Matrix4x4[_batchSize];
        }

        _instanceCount = 0;
        Vector3 c = (Vector3)_size / 2f;
        float seed = UnityEngine.Random.value * 1000f;

        for (int x = 0; x < _size.x; x++)
            for(int y = 0; y < _size.y; y++)
                for(int z = 0; z < _size.z; z++)
                {
                    var d = new Vector3((x - c.x) / c.x, (y-c.y)/c.y,(z - c.z)/c.z);
                    float falloff = 1f - d.magnitude;
                    float n = Mathf.PerlinNoise(x * .15f + seed, z * .15f + seed) * .5f + Mathf.PerlinNoise(y * .2f + 50f + seed, x * .2f +seed) * .5f;
                    _cells[CellIndex(x, y, z)] = falloff + (n - .5f) * .8f > .2f;
                }

        //One time full surface pass to check if cell is visible 
        for(int x = 0; x < _size.x;x++)
            for(int y = 0; y < _size.y;y++)
                for(int z =0; z < _size.z; z++)
                {
                    if (_cells[CellIndex(x,y,z)] && IsSurface(x, y, z))
                            AddInstance(x,y,z);
                }
    }
    void AddInstance(int x, int y, int z)
    {
        int index = CellIndex(x,y,z);
        int slot = _instanceCount++;

        _cellAtSlot[slot] = index;
        _slotOf[index] = slot;

        Vector3 localPos = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * VoxelSize;
        _batches[slot / _batchSize][slot % _batchSize] = _localToWorld * Matrix4x4.TRS(localPos, Quaternion.identity, Vector3.one * VoxelSize);
    }

    void RemoveInstance(int cellIndex)
    {
        int slot = _slotOf[cellIndex];
        if (slot == -1)
            return;

        int last = --_instanceCount;
        if (slot != last)
        {
            int movedCell = _cellAtSlot[last];
            _batches[slot / _batchSize][slot % _batchSize] = _batches[last/ _batchSize][last%_batchSize];
            _cellAtSlot[slot] = movedCell;
            _slotOf[movedCell] = slot;
        }
        _slotOf[cellIndex] = -1;
    }

    bool IsSurface(int x, int y, int z)
    {
        return !Solid(x + 1, y, z) || !Solid(x - 1, y, z) ||
               !Solid(x, y + 1, z) || !Solid(x, y - 1, z) ||
               !Solid(x, y, z + 1) || !Solid(x, y, z - 1);
    }

    bool Solid(int x, int y, int z)
    {
        if (x < 0 || y < 0 || z < 0 || x >= _size.x || y >= _size.y || z >= _size.z) return false;
        return _cells[CellIndex(x, y, z)];
    }
}
