using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class volumeHolder : MonoBehaviour
{
    const string VolumeKey = "MasterVolume";

    public static volumeHolder instance;
    [SerializeField]
    float volume = 1;

    // AudioListener.volume is global and outlives scene loads, so applying the saved value once per launch covers every scene.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplySavedVolume()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
    }

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        volume = AudioListener.volume;

        Slider slider = FindOwnSlider();
        if (slider != null)
        {
            slider.SetValueWithoutNotify(volume);
        }
    }

    public void OnSliderValueChanged(float value)
    {
        // The slider's listener is set to "Editor and Runtime", and Slider.Rebuild invokes it in edit mode.
        if (!Application.isPlaying)
        {
            return;
        }
        volume = value;
        setVolume();
    }

    public void setVolume()
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }

    Slider FindOwnSlider()
    {
        foreach (Slider slider in FindObjectsByType<Slider>(FindObjectsSortMode.None))
        {
            for (int i = 0; i < slider.onValueChanged.GetPersistentEventCount(); i++)
            {
                if (slider.onValueChanged.GetPersistentTarget(i) == this)
                {
                    return slider;
                }
            }
        }
        return null;
    }
}
