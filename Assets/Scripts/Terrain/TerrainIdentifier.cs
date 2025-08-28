using UnityEngine;

public class TerrainIdentifier : MonoBehaviour
{
    [SerializeField] E_TerrainType terrainType;

    public E_TerrainType TerrainType => terrainType;
}
