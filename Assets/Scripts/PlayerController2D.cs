//unity stuff
using UnityEngine;

public class PlayerController2D : MonoBehaviour
{

    //horizontal speed
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Gravity Flip")]
    //gravity strength. only flip sign
    public float gravityScale = 3.5f;
    //visual based component. shows how fast player rotates when flipping gravity
    public float rotateSpeed = 1400f;
    //add delay between flips
    public float flipCooldown = 0.25f;
    //last time we flipped is set to a very negative number so first flip is allowed
    private float _lastFlipTime = -999f;

    [Header("Ground Check")]
    //we create a child object with a vertical offset to check if the sprite is touching ground
    public Transform groundCheck;
    //how big is the object that checks
    public float groundCheckRadius = 0.1f;
    //which layer is considered the ground
    public LayerMask groundMask;

    //i scrapped footsteps because with the speed i moved it sounded like a blender
    //i left it in because i do not want to break anything.
    [Header("Audio - Footsteps")]
    //field to put in audio clip
    public AudioClip footstepSFX;
    //minimum time before footsteps played again
    public float footstepInterval = 0.25f;
    //countdown until audio can be played again
    private float _footstepTimer = 0f;
    //audio output source
    private AudioSource audioSource;


    //Ice logic
    //i scrapped this too. it works i just did not want to add this into the game
    //i felt like there was enough going on
    //also i am kind of bad at video games so i did not want to make this harder for myself when playing it for the video
    //checks if on ice or not
    private bool _onIce = false;
    //locks your velocity. basically slipping on ice.
    private float _lockedIceVelocityX = 0f;

    //references player physiscs body
    private Rigidbody2D _rb;
    //reference player sprite
    private SpriteRenderer _sr;
    //reference player animation
    private Animator anim;
    //keep track of gravity orientation
    private bool _inverted = false;

    //runs when player is created
    void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        //gravity set to default. helpful when we respawn
        _rb.gravityScale = gravityScale;
    }

    //handles input and animation
    void Update() {
        //read left and right input
        float x = 0f;
        if (Input.GetKey(KeyCode.A)) x = -1f;
        if (Input.GetKey(KeyCode.D)) x = 1f;

        //copy velocity so we can modify x without modifying y
        Vector2 v = _rb.velocity;

        //controls walking animation so we can show idle vs moving
        anim.SetBool("isMoving", (x != 0f));

        //flips sprite based on movement and gravity
        UpdateFacing(x);

        //removed ice logic.
        //it was supposed to keep your momentum locked as you were sliding
        if (_onIce)
        {
            v.x = _lockedIceVelocityX;
        }
        else
        {
            //normal movement
            v.x = x * moveSpeed;
        }

        //give new velocity
        _rb.velocity = v;

        //play footsteps sound
        HandleFootsteps(x);
        

        //gravity logic
        //flip gravity based on w for upside down and s for normal gravity
        bool wantFlipUp = Input.GetKeyDown(KeyCode.W);
        bool wantFlipDown = Input.GetKeyDown(KeyCode.S);

        //only lets you flip when you are not already in that orientation
        //so w will always only put you upside down and s will only put you on the ground
        if ((wantFlipUp && !_inverted) || (wantFlipDown && _inverted))
        {
            TryFlipGravity();
        }

        //sprite rotation logic
        //0 is upright
        //180 is upside down
        float targetZ = _inverted ? 180f : 0f;
        //yeah this line is beyond me im sorry.
        //it controls the rotation logic by putting frames in between current z position and target z position
        float currentZ = Mathf.LerpAngle(transform.eulerAngles.z, targetZ, rotateSpeed * Time.deltaTime / 360f);
        //aplly rotation to transformation
        transform.rotation = Quaternion.Euler(0f, 0f, currentZ);
    }

    //if actually allowed then we flip gravity
    void TryFlipGravity() {
        //flip cooldown
        if (Time.time - _lastFlipTime < flipCooldown) return;

        //variable holding gravity state
        _inverted = !_inverted;
        //variable for tracking the cooldown
        _lastFlipTime = Time.time;

        //this was like the only sound effect that did not give me grief
        //use game manager as audio source to play sound effect
        if (GameManager.Instance != null &&
            GameManager.Instance.sfxSource != null &&
            GameManager.Instance.gravityFlipSFX != null)
        {
            GameManager.Instance.sfxSource.PlayOneShot(GameManager.Instance.gravityFlipSFX);
        }

        //when upside (OMG game title mentioned!) down then gravity pulls up
        //when normal then gravity pulls down
        _rb.gravityScale = _inverted ? -Mathf.Abs(gravityScale) : Mathf.Abs(gravityScale);


        //pushes you into new gravity direction
        Vector3 nudge = _inverted ? Vector3.up * 0.05f : Vector3.down * 0.05f;
        transform.position += nudge;
    }

    //handles which way sprite is facing so that you are looking the way you walk
    void UpdateFacing(float xInput) {
        //if not moving don't change direction
        if (Mathf.Abs(xInput) < 0.01f) return;


        Vector3 scale = transform.localScale;
        float mag = 1.5f;

        //if not upside down then -x is left and x is right
        if (!_inverted)
            scale.x = (xInput < 0f) ? -mag : mag;
        //if upside down x is left and -x is right
        else
            scale.x = (xInput < 0f) ? mag : -mag;

        transform.localScale = scale;
    }

    //when respawn reset gravity. this is for when you are upside down and die
    public void ResetOrientationToDefault() {
        //makes sure rigidbody exists
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        //force gravity to normal
        _inverted = false;
        _rb.gravityScale = Mathf.Abs(gravityScale);
        //reset sprite orientation
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }

    //called when we collide with ice
    void OnCollisionEnter2D(Collision2D collision) {

        //if on ice
        if (collision.collider.CompareTag("Ice"))
        {
            //indicate on ice
            _onIce = true;
            //lock our current horizontal speed because we are slipping
            _lockedIceVelocityX = _rb.velocity.x;
        }
    }

    //called for every frame still on ice
    void OnCollisionStay2D(Collision2D collision) {
        if (collision.collider.CompareTag("Ice"))
        {
            //keep saying we are on ice
            _onIce = true;
        }
    }

    //when we stop colliding
    void OnCollisionExit2D(Collision2D collision) {
        if (collision.collider.CompareTag("Ice"))
        {
            //assume not on ice
            _onIce = false;

            //makes sure to check if there is more ice
            Collider2D myCol = GetComponent<Collider2D>();
            if (myCol != null)
            {
                //cares about solid collision not isTrigger
                ContactFilter2D filter = new ContactFilter2D();
                filter.useTriggers = false;

                //holds what we are on?
                Collider2D[] results = new Collider2D[8];
                int hitCount = myCol.OverlapCollider(filter, results);

                for (int i = 0; i < hitCount; i++)
                {
                    if (results[i] != null && results[i].CompareTag("Ice"))
                    {
                        //if we get here we are still on ice
                        _onIce = true;
                        break;
                    }
                }
            }
        }
    }


    //handles footstep audio (not in use)
    void HandleFootsteps(float xInput) {
        //variable to indicate if walkling or not
        bool movingHorizontally = Mathf.Abs(xInput) > 0.1f;
        //check if touching groundMask
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);

        //if on ground play sound sfx
        if (movingHorizontally && grounded)
        {
            //timer countdown
            _footstepTimer -= Time.deltaTime;
            if (_footstepTimer <= 0f)
            {
                //makes sure steps aren't spammed
                if (audioSource != null && footstepSFX != null)
                    audioSource.PlayOneShot(footstepSFX);

                _footstepTimer = footstepInterval;
            }
        }
        else
        {
            _footstepTimer = 0f; // reset timer so next step fires quickly
        }
    }

    //getter for other functions that need to see if upsidedown
    public bool IsInverted() => _inverted;

    //for debugging purposes
    void OnDrawGizmosSelected() {
        if (groundCheck != null)
        {
            //used to confirm groundcheck aligned with player feet
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
