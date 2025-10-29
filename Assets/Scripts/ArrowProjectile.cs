using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [Header("Movement")]
    //direction arrow moves in
    public Vector2 direction = Vector2.right;
    //speed
    public float speed = 8f;

    void Update() {
        //arrow move every frame
        transform.position += (Vector3)(direction.normalized * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        //if collide with player execute lost life functions
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        if (pc != null)
        {
            //destroy game object on impact
            GameManager.Instance.PlayerDied();
            Destroy(gameObject);
            return;
        }

        //handles cleaning up all of the arrow entities being spawned.
        //hidden in maze walls.
        if (other.CompareTag("ArrowDespawn"))
        {
            Destroy(gameObject);
            return;
        }
    }
}
