using UnityEngine;

public class audioControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static float music=0.25f, sound= 0.25f;
    [SerializeField]
    GameObject SettingScreen;
    public float GetMusic()
    {
        return music;
    }
    public float GetSound()
    {
        return sound;
    }
    // Update is called once per frame
    void Update()
    {
        if (SettingScreen!=null)
        {
            if (SettingScreen.activeSelf)
            {
                sound = GetComponent<ButtonsScript>().SoundSlider.value;
                music = GetComponent<ButtonsScript>().MusicSlider.value;
            }
        }

    }
}
