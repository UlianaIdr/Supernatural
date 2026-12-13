using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class GameSettingsPanel : MonoBehaviour
{
    const string DimKey = "Supernatural.DimmingPercent";
    const string VolumeKey = "Supernatural.MasterVolumePercent";
    public static int Dimming => Mathf.Clamp(PlayerPrefs.GetInt(DimKey, 5), 0, 20);
    static int Volume => Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, 100), 0, 100);

    public Slider dimmingSlider, volumeSlider;
    public TMP_Text dimmingValue, volumeValue;
    HeadsetDimming headset;
    bool changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RestoreAudio() => AudioListener.volume = Volume / 100f;

    void OnEnable()
    {
        headset = FindFirstObjectByType<HeadsetDimming>(FindObjectsInactive.Include);
        dimmingSlider.SetValueWithoutNotify(Dimming);
        volumeSlider.SetValueWithoutNotify(Volume);
        dimmingValue.text = Dimming + "%";
        volumeValue.text = Volume + "%";
        RestoreAudio();
        dimmingSlider.onValueChanged.AddListener(SetDimming);
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    void SetDimming(float value)
    {
        int percent = Mathf.RoundToInt(value);
        dimmingValue.text = percent + "%";
        PlayerPrefs.SetInt(DimKey, percent);
        if (headset) headset.SetDimming(percent);
        changed = true;
    }

    void SetVolume(float value)
    {
        int percent = Mathf.RoundToInt(value);
        volumeValue.text = percent + "%";
        PlayerPrefs.SetInt(VolumeKey, percent);
        AudioListener.volume = percent / 100f;
        changed = true;
    }

    void Save()
    {
        if (!changed) return;
        PlayerPrefs.Save();
        changed = false;
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) Save();
    }

    void OnDisable()
    {
        dimmingSlider.onValueChanged.RemoveListener(SetDimming);
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        Save();
    }
}
