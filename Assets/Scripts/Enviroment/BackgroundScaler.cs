using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
    private void Start()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) 
        {
            Debug.Log("no sprite renderer found");
            return;
        }

        // get world size of camera
        float height = Camera.main.orthographicSize * 2f;
        float width = height * Screen.width / Screen.height;

        // get sprite size
        float spriteWidth = spriteRenderer.sprite.bounds.size.x;
        float spriteHeight = spriteRenderer.sprite.bounds.size.y;

        // scale to fill
        transform.localScale = new Vector3(width / spriteWidth, height / spriteHeight, 1f);
    }
}
