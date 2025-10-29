//evil script. first i thought to have audio timing and projectile creation seperate an sync them up myself
//why on earth would i do that
//since environment audio came from the same script i had to rewire a lot after to get a manual mode so that
//  i could control audio manually for turrets so that every time a projectile object was made it would play the sound then
//  and not just on a fixed interval
//this is why i don't like sound.
using UnityEngine;

public class ArrowShooter : MonoBehaviour
{
    [Header("Firing")]
    //arrow prefab because we are generating objects during runtime
    public GameObject arrowPrefab;
    //how often turret shoots
    public float fireInterval = 1.5f;
    //projectile speed
    public float arrowSpeed = 8f;
    //direction turret shoots. i have this because i wanted to use one turret prefab in multiple directions
    public Vector2 shootDirection = Vector2.right;

    //controls where arrow spawns in relation to turret so it looks like it is coming out of turret barrel
    [Header("Spawn Offset")]
    [Tooltip("Adjust this to fine-tune where the arrow spawns relative to the turret sprite.")]
    public Vector2 spawnOffset = Vector2.zero;

    //audio synced to object creation of projectile
    [Header("Audio Trigger")]
    [Tooltip("Reference to the ProximityHum on this turret (or parent).")]
    public ProximityHum proximityHum;   // <-- we'll call .PlayNowIfInRange()

    //timer until next shot fired
    private float _nextFireTime = 0f;

    void Update() {
        //check if time to shoot projectile
        if (Time.time >= _nextFireTime)
        {
            FireArrow();
            //set timer for next firing time
            _nextFireTime = Time.time + fireInterval;
        }
    }

    void FireArrow() {
        //if no prefab don't break
        if (arrowPrefab == null) return;

        //calulate position of projectile spawn
        Vector3 worldSpawnPos = transform.position + (Vector3)spawnOffset;

        //spawn arrow with offset so that it lines up with turret
        GameObject arrow = Instantiate(arrowPrefab, worldSpawnPos, Quaternion.identity);

        //make sure arrow go in right direction
        ArrowProjectile proj = arrow.GetComponent<ArrowProjectile>();
        if (proj != null)
        {
            proj.direction = shootDirection.normalized;
            proj.speed = arrowSpeed;
        }

        //rotate arrow to face direction of travel
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        //if player in range and the turret just fired a projectile then we can play sound
        if (proximityHum != null)
        {
            proximityHum.PlayNowIfInRange();
        }
    }
}
