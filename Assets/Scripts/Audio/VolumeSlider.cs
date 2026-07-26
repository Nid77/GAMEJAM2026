using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public AudioMixer mixer; // Assigner le mixer dans l'inspecteur
    public Slider slider;    // Assigner le slider UI dans l'inspecteur
    public string volumeParameter = "SFXVol"; // Nom du paramètre de volume dans le mixer

    void Start()
    {
        // Charger la dernière valeur sauvegardée (optionnel)
        float savedVolume = PlayerPrefs.GetFloat(volumeParameter+"ume", 0.75f);
        slider.value = savedVolume;
        SetVolume(savedVolume);
    }

    public void SetVolume(float sliderValue)
    {
        // Conversion logarithmique : Log10(1) * 20 = 0dB (max), Log10(0.0001) * 20 = -80dB (muet)
        mixer.SetFloat(volumeParameter, Mathf.Log10(sliderValue) * 20);
        
        // Sauvegarder la préférence
        PlayerPrefs.SetFloat(volumeParameter+"ume", sliderValue);
    }
}