using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] float parallaxEffect = 0.5f; // 0 = static, 1 = moves with camera

    private Transform cam;

    private float spriteWidth;
    private float startPosX;

    private void Start()
    {
        cam = Camera.main.transform;

        // get sprite in world units
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteWidth = spriteRenderer.bounds.size.x;
        startPosX = transform.position.x;
    }

    private void LateUpdate()
    {
        // calculate distance background move based on cam movement
       float distance = cam.transform.position.x * parallaxEffect;
        float movement = cam.transform.position.x * (1 - parallaxEffect);

        transform.position = new Vector3(startPosX + distance, transform.position.y, transform.position.z);

        // if background has reached the end of its length adjust its position
        if (movement > startPosX + spriteWidth)
        {
            startPosX += spriteWidth;
        } 
        else if (movement < startPosX - spriteWidth)
        {
            startPosX -= spriteWidth;
        }
    }
}
