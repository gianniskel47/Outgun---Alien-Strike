using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonsAtGamePlay : MonoBehaviour
{
    [SerializeField] GameObject completeScreen, GameOverScreen, PauseScreen, Star1, Star2, Star3,SoundText, MusicText,MusicBackGround, SFX;
    [SerializeField] AudioSource music;
    [SerializeField] AudioSource[] sounds;
    float count;
    int Star = 0;
    private void Start()
    {
        Time.timeScale = 1;
        count = 0;
        music.volume = GetComponent<audioControl>().GetMusic();
        for(int i = 0; i < sounds.Length; i++)
        {
            sounds[i].volume = GetComponent<audioControl>().GetSound();
        }
    }
    public void Menu()
    {
        print("Menu");
        SceneManager.LoadScene(0);


    }
    public void RePlay()
    {
        print("RePlay");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        completeScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        PauseScreen.SetActive(false);
    }
    public void Next()
    {
        print("Next");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);


    }
    public void Continue()
    {
        print("Continue");
        Time.timeScale = 1;
        GameOverScreen.SetActive(false);
        PauseScreen.SetActive(false);
    }
    public void Complete(int Star)
    {
        completeScreen.SetActive(true);
        this.Star = Star;
    }
    public void Sound()
    {
        if (SoundText.activeSelf)
        {
            SoundText.SetActive(false);
            SFX.SetActive(true);
        }
        else
        {
            SoundText.SetActive(true);
            SFX.SetActive(false);
        }
    }
    public void Music()
    {
        if (MusicText.activeSelf)
        {
            MusicText.SetActive(false);
            MusicBackGround.SetActive(true);
        }
        else
        {
            MusicText.SetActive(true);
            MusicBackGround.SetActive(false);
        }
    }
    public void HowToPlay()
    {
        print("HowToPlay");
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
        Complete(3);
            print(Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            GameOverScreen.SetActive(true);
        }
        if (Input.GetKey(KeyCode.Escape))
        {
            PauseScreen.SetActive(true);
            Time.timeScale=0;
            
        }
        if (Star > 0)
        {

            Color stars = Star1.GetComponent<Image>().color;
            if (count <= 1.1f)
            {
                count += Time.deltaTime* 1.5f;
            }
            else if(Star==1)
            {
                Star = 0;
            }
            stars = new Color(stars.r, stars.g, stars.b, count);
            Star1.GetComponent<Image>().color = stars;
           
            if (Star >= 2 && count >= 1.1f)
            {
                stars = Star2.GetComponent<Image>().color;
                if (count <= 2.2f)
                {
                    count += Time.deltaTime * 1.5f;
                }
                else if (Star == 2)
                {
                    Star = 0;
                }
                stars = new Color(stars.r, stars.g, stars.b, count-1.1f);
                Star2.GetComponent<Image>().color = stars;
                if (Star == 3 && count >= 2.2f)
                {
                    stars = Star3.GetComponent<Image>().color;
                    if (count <= 3.3f)
                    {
                        count += Time.deltaTime * 1.5f;
                    }
                    else if (Star == 3)
                    {
                        Star = 0;
                    }
                    stars = new Color(stars.r, stars.g, stars.b, count - 2.2f);
                    Star3.GetComponent<Image>().color = stars;
                    
                }
            }
        }
    }

}
