
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string firstLevelScene = "Level_01";
    [SerializeField] private string endlessModeScene = "Endless";

    [Header("Optional UI Panels")]
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip startSound;
    [Range(0f, 1f)][SerializeField] private float startVolume = 1.0f;


    private void Start()
    {
        Time.timeScale = 1f;

        if (creditsPanel != null)
            creditsPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void StartGame()
    {

        if (startSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(startSound, startVolume);
        }

        Time.timeScale = 1f;
        //Animator anim = ScreenTransitioner.GetComponentInChildren<Animator>();
        // if (anim != null)
        // {
        //    anim.enabled = true;
        //    anim.Rebind();
        //     anim.Update(0f);
        //     anim.SetTrigger("Wipe");
        //  }

     
        SceneTransitionManager.Instance.TransitionToScene("Level_01");
        //SceneManager.LoadScene(firstLevelScene);
    }

    public void StartEndlessMode()
    {
        if (startSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(startSound, startVolume);
        }

        Time.timeScale = 1f;

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(endlessModeScene);
        }
        else
        {
            Debug.LogError("[MainMenuManager] SceneTransitionManager Instance is missing!");

            SceneManager.LoadScene(endlessModeScene);
        }
    }

    public void OpenCredits()
    {
        if (creditsPanel != null)
            creditsPanel.SetActive(true);
        else
            Debug.LogWarning("no credits panel assigned.");
    }

    public void CloseCredits()
    {
        if (creditsPanel != null)
            creditsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
        else
            Debug.LogWarning("no settings panel assigned.");
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("mama mia no more pizza. bye bye.");

        Application.Quit();
    }
}
