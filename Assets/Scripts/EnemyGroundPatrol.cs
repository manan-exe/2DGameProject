//im not even gonna comment this line anymore...
using UnityEngine;


public class EnemyGroundPatrol : MonoBehaviour
{

    //defines how much enemy moves side to side
    [Header("Patrol Range (world units from start)")]
    public float leftOffset = -2f;
    public float rightOffset = 2f;

    //speed enemy moves. if i was actually mechanically skilled i would make the enemies faster.
    [Header("Movement")]
    public float speed = 3f;

    //position of endpoints
    private Vector2 _leftPoint;
    private Vector2 _rightPoint;
    //position enemy walking towards
    private Vector2 _targetPos;
    //reference to sprite so we can flip sprite to face direction it is walking
    private SpriteRenderer _sr;

    void Awake() {
        //get component to reference later
        _sr = GetComponent<SpriteRenderer>();
    }

    void Start() {
        //find endpoints based on where enemy started
        float startX = transform.position.x;
        float startY = transform.position.y;

        _leftPoint = new Vector2(startX + leftOffset, startY);
        _rightPoint = new Vector2(startX + rightOffset, startY);

        //start moving to first endpoint
        _targetPos = _rightPoint;
    }

    void Update() {
        //move toward target
        transform.position = Vector2.MoveTowards(
            transform.position, //current pos
            _targetPos,         //pos moving towrd
            speed * Time.deltaTime //distance to move per frame
        );

        //when close enough to target position move to other target position
        float dist = Vector2.Distance(transform.position, _targetPos);
        if (dist < 0.05f)
        {
            //reverse direction
            if (_targetPos == _rightPoint)
            {
                _targetPos = _leftPoint;
            }
            else
            {
                _targetPos = _rightPoint;
            }
        }

        //make sure facing the right way
        if (_sr != null)
        {
            if (_targetPos.x < transform.position.x)
            {
                _sr.flipX = true;  //face left
            }
            else
            {
                _sr.flipX = false; //face right
            }
        }
    }

    //called when something enter object collider
    private void OnTriggerEnter2D(Collider2D other) {
        //check if it is player collider
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        //if it is execute lose life instructions
        if (pc != null)
        {
            GameManager.Instance.PlayerDied();
        }
    }

}
