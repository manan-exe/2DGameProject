//why is this script so long it handles one thing :(

//unity reference
using UnityEngine;
//needed to load main menu scene after you win
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{

    [Header("Visuals")]
    //sprite to display door
    public SpriteRenderer sr;
    //shown before you collect all keys
    public Sprite closedDoorSprite;
    //shown when you collect all keys
    public Sprite openDoorSprite;
    //door tint. i did not use this in the end
    public Color lockedColor = Color.white;
    public Color unlockedColor = Color.white;


    [Header("Win Dialogue Setup")]
    //use dialogue manager for win text
    public DialogueManager dialogueManager;
    //shows generic treasure picture
    public Sprite winPortrait;
    [TextArea(2, 5)]
    //win lines
    public string[] winLines = new string[]
    {
        "Access granted.",
        "The tomb opens, and the relic accepts you as its bearer.",
        "You have done well, traveler."
    };

    //needed to load title screen once game is finished
    [Header("Scene Flow")]
    public string mainMenuSceneName = "MainMenu";

    //track whether you got all keys or not. only open door and show win stuff when you got all the keys.
    private bool _isUnlocked = false;

    void Awake() {
        //setup/error checl
        //handles if sprite not assigned
        if (sr == null)
            sr = GetComponent<SpriteRenderer>();
    }

    void Start() {
        //door is initially locked
        if (sr != null)
        {
            sr.sprite = closedDoorSprite;
            sr.color = lockedColor;
        }
    }

    void Update() {
        //unlock dependent on getting 4 keys
        if (!_isUnlocked &&
            GameManager.Instance.fragmentsCollected >= GameManager.Instance.totalFragmentsRequired)
        {
            //door is unlocked when you get all keys.
            UnlockDoor();
        }
    }

    //make door permanently unlocked if it is time to unlock
    void UnlockDoor() {
        _isUnlocked = true;
        //switch to open door visual
        if (sr != null)
        {
            sr.sprite = openDoorSprite;
            sr.color = unlockedColor;
        }
    }

    //activates when player collider collides with the door
    private void OnTriggerEnter2D(Collider2D other) {
        //ignores stuff that isnt the player
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        if (pc == null) return;

        //handles if collided when door is unlocked
        if (_isUnlocked)
        {
            //play win sound
            if (GameManager.Instance != null &&
                GameManager.Instance.sfxSource != null &&
                GameManager.Instance.winSFX != null)
            {
                GameManager.Instance.sfxSource.PlayOneShot(GameManager.Instance.winSFX);
            }

            //show win text
            if (dialogueManager != null)
            {
                dialogueManager.StartDialogue(
                    winLines,
                    winPortrait,
                    OnWinDialogueFinished
                );
            }
            else
            {
                //error handling
                OnWinDialogueFinished();
            }
        }
        else
        {
            //for debugging. show that the game checks conditions properly
            Debug.Log("Door locked. Need more fragments.");
        }
    }

    //go to main menu when game done
    void OnWinDialogueFinished() {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}