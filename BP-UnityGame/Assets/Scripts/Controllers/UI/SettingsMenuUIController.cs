using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuController : MonoBehaviour
{
    public Slider SFXVolumeSlider;
    public Slider MusicVolumeSlider;
    public Toggle IsFullScreenToggle;
    public Toggle IsFPSShowToggle;
    public Toggle VSyncToggle;
    public Button SaveButton;
    public Button BackButton;

    void Start()
    {
        SFXVolumeSlider.value = SaveLoadManager.Instance.Settings.SFXVolume;
        MusicVolumeSlider.value = SaveLoadManager.Instance.Settings.MusicVolume;
    }

    public void OnBackButtonPressed()
    {
        AudioManager.Instance.PlayClipByName("UI_Button_Click_1", AudioManager.Instance.AudioLibrary.UI, AudioManager.Instance.SFXAudioSource);
        SaveLoadManager.Instance.Settings.SFXVolume = SFXVolumeSlider.value;
        SaveLoadManager.Instance.Settings.MusicVolume = MusicVolumeSlider.value;
        SaveLoadManager.Instance.Save(SaveLoadManager.SaveType.Settings);
        SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.ActiveScene.MainMenu);
    }
    public void OnSFXVolumeSliderChanged()
    {
        AudioManager.Instance.SFXVolume = SFXVolumeSlider.value;
    }

    public void OnMusicVolumeSliderChanged()
    {
        AudioManager.Instance.MusicVolume = MusicVolumeSlider.value;
    }
}
