using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonsScript : MonoBehaviour
{
    [SerializeField] GameObject MainScreen, BlueScreen, GreenScreen, PurpleScreen,SettingScreen,LoadScreen;
    [SerializeField] Slider slider;
    public Slider MusicSlider, SoundSlider;
    int SelectedLevel=0;

    public void start()
    {

        BlueScreen.SetActive(true);
        MainScreen.SetActive(false);
        slider.value = 0.092f;
        Time.timeScale = 1;
    }
    public void exit()
    {
            Application.Quit();
    }
    public void Setting()
    {
        MusicSlider.value = GetComponent<audioControl>().GetMusic();
        SoundSlider.value = GetComponent<audioControl>().GetSound();
        SettingScreen.SetActive(true);
    }
    public void Market()
    {
        print("Market");
    }
    public void Lvl1()
    {
        print("Lvl1");
        Loading(1);
    }
    public void Lvl2()
    {
        print("Lvl2");
        Loading(2);
    }
    public void Lvl3()
    {
        print("Lvl3");
        Loading(3);
    }
    public void Lvl4()
    {
        print("Lvl4");
        Loading(4);
    }
    public void Lvl5()
    {
        print("Lvl5");
        Loading(5);
    }
    public void Lvl6()
    {
        print("Lvl6");
        Loading(6);
    }
    public void Lvl7()
    {
        print("Lvl7");
        Loading(7);
    }
    public void Lvl8()
    {
        print("Lvl8");
        Loading(8);
    }
    public void Lvl9()
    {
        print("Lvl9");
        Loading(9);
    }
    public void Lvl10()
    {
        print("Lvl10");
        Loading(10);
    }
    public void Lvl11()
    {
        print("Lvl11");
        Loading(11);
    }
    public void Lvl12()
    {
        print("Lvl12");
        Loading(12);
    }
    public void Lvl13()
    {
        print("Lvl13");
        Loading(13);
    }
    public void Lvl14()
    {
        print("Lvl14");
        Loading(14);
    }
    public void Lvl15()
    {
        print("Lvl15");
        Loading(15);
    }
    public void Back()
    {
        MainScreen.SetActive(true);
        BlueScreen.SetActive(false);
        GreenScreen.SetActive(false);
        PurpleScreen.SetActive(false);
    }
    public void EARTHBASE()
    {
        BlueScreen.SetActive(true);
        GreenScreen.SetActive(false);
        PurpleScreen.SetActive(false);
    }
    public void SWAMP()
    {
        BlueScreen.SetActive(false);
        GreenScreen.SetActive(true);
        PurpleScreen.SetActive(false);
    }
    public void SHIPWRECK()
    {
        BlueScreen.SetActive(false);
        GreenScreen.SetActive(false);
        PurpleScreen.SetActive(true);
    }
    public void Loading(int lvl)
    {

        BlueScreen.SetActive(false);
        GreenScreen.SetActive(false);
        PurpleScreen.SetActive(false);
        LoadScreen.SetActive(true);
        SelectedLevel = lvl;
     
    }
    public void Language()
    {
        print("Language");
        
    }
    public void Control()
    {
        print("Control");
       
    }
    public void Cancel()
    {
        SettingScreen.SetActive(false);
    }


    private void Update()
    {
        if (slider != null)
        {
            if (slider.value == 1)
            {
                gameObject.SetActive(false);
                SceneManager.LoadScene(SelectedLevel);
            }
        }
    }
}
