using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Instructions Panel")]
    public GameObject instructionsPanel;

    [Header("Volume Sliders")]
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(
                    AudioManager.Instance.musicVolume
                );
                musicVolumeSlider.onValueChanged.AddListener(
                    AudioManager.Instance.SetMusicVolume
                );
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.SetValueWithoutNotify(
                    AudioManager.Instance.sfxVolume
                );
                sfxVolumeSlider.onValueChanged.AddListener(
                    AudioManager.Instance.SetSFXVolume
                );
            }
        }
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            if (musicVolumeSlider != null)
                musicVolumeSlider.onValueChanged.RemoveListener(
                    AudioManager.Instance.SetMusicVolume
                );

            if (sfxVolumeSlider != null)
                sfxVolumeSlider.onValueChanged.RemoveListener(
                    AudioManager.Instance.SetSFXVolume
                );
        }
    }

    public void LoadLevel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1");
    }

    public void LoadLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }

    public void LoadLevel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level3");
    }

    public void OpenInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game button pressed!");
        Application.Quit();
    }
}