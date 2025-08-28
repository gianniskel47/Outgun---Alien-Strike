using UnityEngine;

[CreateAssetMenu(fileName = "JumpData", menuName = "Scriptable Objects/Audio/JumpData")]
public class JumpData : ScriptableObject
{
    [SerializeField] AudioClip[] jumpClips;
    [SerializeField] AudioClip[] landClips;

    public AudioClip[] JumpClips => jumpClips;
    public AudioClip[] LandClips => landClips;

}
