using UnityEngine;

public class CamFollowPlayer : MonoBehaviour
{
    [SerializeField] Transform playerTransform;

    private void LateUpdate()
    {
        if (playerTransform == null) return;

        transform.position = new Vector2(playerTransform.position.x, transform.position.y);
    }
}
