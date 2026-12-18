using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MusicManager : MonoBehaviour
{
    public Slider sliderVolumeMusic;  
    public AudioSource audio1;
    public AudioSource audio2;
    public AudioSource audio3;
    public AudioSource audio4;
        public AudioSource audio5;
    public AudioSource audio6;
    public float volum; 
    public TextMeshProUGUI Text; 
    
    void Start()
    {
        sliderVolumeMusic.minValue = 0f;
        sliderVolumeMusic.maxValue = 1f;
        sliderVolumeMusic.value = 0.10f;
        volum = sliderVolumeMusic.value;

        UpdateVolume();

        sliderVolumeMusic.onValueChanged.AddListener(delegate { UpdateVolume(); });
    }

    void UpdateVolume()
    {
        volum = sliderVolumeMusic.value; // 0..1
        Text.text = (volum * 100).ToString("F0");
        audio1.volume = volum;
        audio2.volume = volum;
        audio3.volume = volum;
        audio4.volume = volum;
        if (volum != 0) 
{
    audio5.volume = Mathf.Clamp01(volum + 1f);
    audio6.volume = Mathf.Clamp01(volum + 1f);
}
else 
{
    audio5.volume = 0;
    audio6.volume = 0;
}
    }
}
