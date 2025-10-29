//unity reference
using UnityEngine;


public class Hazard : MonoBehaviour
{
    //called when you touch hazard collider. (The red spikes)
    private void OnTriggerEnter2D(Collider2D other) {
        //checks if it collideed with player .if it collided with something like a projectile then
        // we do not want it to do anything.
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        if (pc != null)
        {
            //if collided with player then execute life lost handling.
            GameManager.Instance.PlayerDied();
        }
    }

}
