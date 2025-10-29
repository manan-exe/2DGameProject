//unity apis. im so tired.
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Config")]
    //wire button to scene with the level
    public string gameplaySceneName = "Level1";

    //references to button
    [Header("UI References")]
    public Button startButton;

    //title screen music
    [Header("Audio")]
    public AudioSource musicSource;
    
    //runs when main menu controller is active
    void Start() {
        //makes sure button is configured
        if (startButton != null)
        {
            //calls onStartClicked() method when button is pressed
            startButton.onClick.AddListener(OnStartClicked);
        }

        //i think i put this here in case i had a pause menu component for the game
        //did not end up doing that but i am going to leave this here so i do not break anything
        Time.timeScale = 1f;

        //makes sure menu music is playing
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    //load game scene
    void OnStartClicked() {
        SceneManager.LoadScene(gameplaySceneName);
    }
}
