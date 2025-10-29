//reference unity stuff
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    //this allows other scripts to reference to interact with game state
    public static GameManager Instance;

    [Header("Player / Respawn")]
    //field so game manager knows what is the player
    public Transform player;
    //spawn point object field
    public Transform spawnPoint;


    //how many lives you start with
    [Header("Lives")]
    public int maxLives = 3;
    //how many lives you have left
    //i should've made my player a cat instead so i could give myself 9 lives in the game
    public int currentLives;


    //needed for condition to open the door
    [Header("Fragments")]
    //how many keys to win
    public int totalFragmentsRequired = 4;
    //how many keys you have
    public int fragmentsCollected = 0;

    //reference hud for updates on lives and key collection
    [Header("HUD")]
    public HUDManager hud;

    //central audio handler for audio not tied to environment like enemies or turrets
    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip loseLifeSFX;
    public AudioClip gravityFlipSFX;
    public AudioClip winSFX;
    public AudioClip gameLossSFX;

    //for when you lose the game
    [Header("Lose Dialogue Setup")]
    public DialogueManager dialogueManager; 
    public Sprite losePortrait;          
    [TextArea(2, 5)]
    //lose dialogue
    public string[] loseLines = new string[]
    {
        "Critical damage sustained.",
        "Emergency extraction engaged.",
        "Mission failed. Returning to base..."
    };
    //to load main menu
    public string mainMenuSceneName = "MainMenu";



    void Awake() {
        if (Instance == null)
        {
            //game manager becomes global instance
            Instance = this;
        }
        else
        {
            //handling to avoid multiple game managers
            Destroy(gameObject);
            return;
        }

        //reset lives for new run
        currentLives = maxLives;

        //sync hud with life count
        if (hud != null)
        {
            hud.UpdateLives(currentLives);
        }

        //error handling if i forgot to put spawn in the game
        //uses player location as spawn
        if (spawnPoint == null && player != null)
        {
            GameObject sp = new GameObject("SpawnPoint_Runtime");
            sp.transform.position = player.position;
            spawnPoint = sp.transform;
        }
    }



    //function for when player dies
    public void PlayerDied() {
        //play hurt sound
        if (sfxSource != null && loseLifeSFX != null)
        {
            sfxSource.PlayOneShot(loseLifeSFX);
        }

        //decrement life
        currentLives--;

        //update hud with lives
        if (hud != null)
        {
            hud.UpdateLives(currentLives);
        }

        //gameover logic if all lives lost
        if (currentLives <= 0)
        {
            HandleGameOver();
            return;
        }


        //if lives left then respawn
        //teleport back to spawnpoint
        //reset velocity so you dont move at spawn
        //make player not upside (omg game title mentioned!) down
        RespawnAtSpawn(forceDefaultGravity: true);
    }


    //handles exit process when game over
    private void HandleGameOver() {
        //play game loss sound
        if (sfxSource != null && gameLossSFX != null)
        {
            sfxSource.PlayOneShot(gameLossSFX);
        }

        //reset values for next game
        currentLives = maxLives;
        fragmentsCollected = 0;

        //hud should show lives for next game
        if (hud != null)
        {
            hud.UpdateLives(currentLives);
        }

        //freeze world for dialogue
        Time.timeScale = 0f;

        //lose dialgoue
        if (dialogueManager != null)
        {
            //handle lines, loss portrait of space suit broken
            dialogueManager.StartDialogue(
                loseLines,
                losePortrait,
                //handles after dialogue
                OnLoseDialogueFinished
            );
        }
        else
        {
            //error handlin if there was no dialgoue manager
            OnLoseDialogueFinished();
        }
    }


    //called after dialogue finishes
    private void OnLoseDialogueFinished() {
        //unfreeze game so nothing weird happens
        Time.timeScale = 1f;

        //go to main menu scene
        SceneManager.LoadScene(mainMenuSceneName);
    }


    //handles respawn when lives are remaining
    private void RespawnAtSpawn(bool forceDefaultGravity) {
        //error handling. if something is wrong this will trigger
        if (player == null || spawnPoint == null) return;

        //put player at spanwpoint
        player.position = spawnPoint.position;

        //reset velocity
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            //no motion carried over into next life
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        //make sure player not upside (omg game title mentioned!) down when they are respawned
        if (forceDefaultGravity)
        {
            PlayerController2D pc = player.GetComponent<PlayerController2D>();
            if (pc != null)
            {
                pc.ResetOrientationToDefault();
            }
        }
    }
}


