//allow us to reference unity classes
using UnityEngine;

public class TokenPickup : MonoBehaviour
{
    //header in Unity inspector
    [Header("Settings")]
    //reminder tip
    [Tooltip("Color string must match one of: red, blue, yellow, green")]
    //color of key
    public string keyColor = "red";
    //track if we picked up the key
    private bool collected = false; // prevent double-pickup
    //field to wire an audio clip on token pickup
    public AudioClip pickupSFX;


    //handles what happens when you run into the key
    private void OnTriggerEnter2D(Collider2D other) {
        //you already picked up the token so don't do anything
        if (collected) return;

        //make sure that the player collided witht the token or else nothing to do
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        if (pc == null) return;

        //set boolean to mark it as collected
        collected = true;

        //increment token count for win condition
        GameManager.Instance.fragmentsCollected++;

        //update hud to show collected key
        if (GameManager.Instance.hud != null)
        {
            GameManager.Instance.hud.ShowKey(keyColor);
        }

        //sound debugging stuff. confirm everything is wired right
        Debug.Log("[TokenPickup] collided. GM? "
                   + (GameManager.Instance != null)
                   + "  sfxSource? "
                   + (GameManager.Instance != null && GameManager.Instance.sfxSource != null)
                   + "  pickupSFX? "
                   + (pickupSFX != null));

        //sound system
        if (GameManager.Instance != null &&
            GameManager.Instance.sfxSource != null &&
            pickupSFX != null)
        {
            //play pickup sound through game manager. not proximity based.
            GameManager.Instance.sfxSource.PlayOneShot(pickupSFX);
            Debug.Log("[TokenPickup] played pickup SFX: " + pickupSFX.name);
        }


        //remove tokenn
        Destroy(gameObject);
    }
}
