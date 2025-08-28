using UnityEngine;

[CreateAssetMenu(fileName = "Footstep Data", menuName = "Scriptable Objects/Audio/FootstepData")]
public class FootstepData : ScriptableObject
{
    [SerializeField] E_TerrainType terrainType;

    // many footsteps to be chosen at random for the spesific type
    [SerializeField] AudioClip[] footstepClips;

    public E_TerrainType TerrainType => terrainType;
    public AudioClip[] FootstepClips => footstepClips;
}
