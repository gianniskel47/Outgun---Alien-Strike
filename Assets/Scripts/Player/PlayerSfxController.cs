using UnityEngine;

public class PlayerSfxController : MonoBehaviour
{
    [SerializeField] LayerMask terrainLayerMask;

    [Header("References")]
    [SerializeField] AudioSource footstepSource;
    [SerializeField] AudioSource jumpSource;
    [SerializeField] AudioSource coinSource;
    [SerializeField] FootstepData[] footstepDataArray;
    [SerializeField] JumpData jumpData;

    private E_TerrainType currentTerrainType;

    private void Update()
    {
        if (IsMoving())
        {
            UpdateCurrentTerrain();
        }
    }

    private bool IsMoving()
    {
        return true; // this is for test. later it needs to check if player is actually moving
    }  
    
    public void PlayJumpSound()
    {
        if(jumpData != null && jumpData.JumpClips.Length > 0)
        {
            AudioClip clip = jumpData.JumpClips[Random.Range(0, jumpData.JumpClips.Length)];
            jumpSource.PlayOneShot(clip);
        }
    }

    public void PlayLandSound()
    {
        if (jumpData != null && jumpData.LandClips.Length > 0)
        {
            AudioClip clip = jumpData.LandClips[Random.Range(0, jumpData.LandClips.Length)];
            jumpSource.PlayOneShot(clip);
        }
    }

    public void PlayCoinPickedUpSound() 
    {
        coinSource.Play();
    }

    private void UpdateCurrentTerrain()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 2f, terrainLayerMask);
        if(hit.collider != null)
        {
            TerrainIdentifier terrainIdentifier = hit.collider.GetComponent<TerrainIdentifier>();
            if (terrainIdentifier != null)
            {
                Debug.Log(terrainIdentifier.TerrainType.ToString());
                currentTerrainType = terrainIdentifier.TerrainType;
            }
        }
    }

    public void PlayFootstep()
    {
        FootstepData data = GetFootstepData(currentTerrainType);

        if(data != null && data.FootstepClips.Length > 0)
        {
            AudioClip clip = data.FootstepClips[Random.Range(0, data.FootstepClips.Length)];
            footstepSource.PlayOneShot(clip);
        }
    }

    // get what type of terrain we are walking on
    private FootstepData GetFootstepData(E_TerrainType terrainType)
    {
        foreach (var data in footstepDataArray)
        {
            if(data.TerrainType == terrainType)
            {
                return data;
            }
        }
        return null;
    }
}
