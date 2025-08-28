using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class textScript : MonoBehaviour
{
    float count;
    
    [SerializeField] TextMeshProUGUI dots;
    [SerializeField] Slider slider;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         count = 0;
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
        slider.value += 0.7f * Time.deltaTime;
        count+=Time.deltaTime*0.2f;
        if (count > 0.04)
        {
            dots.text += ".";
            count = 0;
        }
        if (dots.text == "....")
        {
            dots.text = "";
        }

    }
}
