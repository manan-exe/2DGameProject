//audio was the one component of the game i was not really satisfied with
//i spent a lot of time on it but it does not feel as polished as i would have liked
//in the future i would like to do the audio distance thing where it gets quieter as you move further away.
//since i had sound effects tied to the environment and not just player sound effects i needed to control how many
//  entities were playing audio at once.
//i used square colliders as proximityBubbles so that when we enter that proximity bubble then only at that point
//  would the audio be played.
//i started moving in this direction but then started thinking about trying to wire it so that only things shown
//  in the camera would change
//there were a lot of ideas going through my head and audio was getting really frustrating to deal with and i kept scrapping
//  the audio system and building it again and having to rewire it to all of my game objects.
//at a certain point i just had to call it and go with what i had.

//include this so program knows all the unity stuff
using UnityEngine;


public class ProximityHum : MonoBehaviour
{
    //header in inspector
    [Header("Assign the AudioSource from this enemy / turret root")]
    //audio output source
    public AudioSource humSource;

    //wired to know what is the player collider it needs to be aware of
    [Header("This must match the player's Tag exactly")]
    public string playerTag = "Player";

    //i added this to differentiate turrets and enemies. enemies will play on a loop but turret audio needs to
    //  be synced with how fast it shoots.
    //  this one was pretty frustrating to deal with because i had a ton of objects already on the field when i realized
    //  i needed to make this fix
    [Header("Playback Mode")]
    [Tooltip("If true, this source ONLY plays when told via PlayNowIfInRange(). No looping / intervals.")]
    public bool manualOnly = false;

    //looped audio not dependent on anything
    [Tooltip("If true, it plays continuously while player is in range.")]
    public bool continuousLoop = false;

    //loop interval. how frequent it should repeat.
    [Tooltip("If not continuousLoop, it plays bursts every loopInterval seconds while in range.")]
    public float loopInterval = 2f;

    //check if player triggered audio range
    private bool _playerInRange = false;
    //amount of time until clip allowed to play again
    private float _nextPlayTime = 0f;

    private void Update() {
        //if player isn't close enough or audio component is not there just exit the function
        if (!_playerInRange || humSource == null) return;

        //no auto play on manual setting
        if (manualOnly)
        {
            return;
        }

        //looping strategy ( for monsters)
        if (continuousLoop)
        {
            //if not already playing then allowed to play
            if (!humSource.isPlaying)
            {
                humSource.Play();
            }
        }
        else
        {
            //play bursts of audio
            if (Time.time >= _nextPlayTime)
            {
                //play without interrupting anything currently playing
                humSource.PlayOneShot(humSource.clip);
                //set time that audio is allowed to play next
                _nextPlayTime = Time.time + loopInterval;
            }
        }
    }

    //triggers when player enters the proximity bubble
    private void OnTriggerEnter2D(Collider2D other) {
        //makes sure the entity that entered is the player and not another monster or something
        if (other.CompareTag(playerTag))
        {
            _playerInRange = true;
            //audio can be instant on first time so that we do not need to wait for the intervall for the first time
            _nextPlayTime = Time.time;

            //makes sure it isn't set to manual audio controlled by another script
            //makes sure we have audio source
            if (!manualOnly && continuousLoop && humSource != null)
            {
                //then we can play if conditions are met
                humSource.Play();
            }
        }
    }

    //activates when player leaves the audio range
    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag(playerTag))
        {
            //tell script player has left
            _playerInRange = false;

            //stop sounds immediately
            if (humSource != null)
            {
                humSource.Stop();
            }
        }
    }

    //this is for the manual setting like the turrets. they need to create the sound only when a projectile is created
    //  this makes sure sound effect is synced with turret shooting timing
    public void PlayNowIfInRange() {
        if (!_playerInRange || humSource == null) return;

        //play sound immediately and not on interval
        humSource.PlayOneShot(humSource.clip);
    }
}
