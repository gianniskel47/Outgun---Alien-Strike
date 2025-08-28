using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] Vector3 offset = new Vector3(0,3,10);

    private Transform cam;

    private void Start()
    {
        cam = Camera.main.transform;
    }

    private void LateUpdate()
    {
        transform.position = cam.position + offset;
    }
}
