//hello
using UnityEngine;


public class EnemyFloat : MonoBehaviour
{
    [Header("Vertical Movement Range (relative to start)")]
    //variables to decide how much enemy should float up and down
    public float bottomOffset = -2f;
    public float topOffset = 2f;

    //speed of enemy
    [Header("Movement")]
    public float speed = 2f;

    //coordinates to travel between
    private Vector2 _bottomPoint;
    private Vector2 _topPoint;
    //current position enemy moving to
    private Vector2 _targetPos;


    void Start() {
        //run on startup of level
        float startX = transform.position.x;
        float startY = transform.position.y;

        //compute actual world positions based on offsets
        _bottomPoint = new Vector2(startX, startY + bottomOffset);
        _topPoint = new Vector2(startX, startY + topOffset);

        //start moving up first.
        _targetPos = _topPoint;
    }


    void Update() {
        //move toward target point
        transform.position = Vector2.MoveTowards(
            transform.position, //current position
            _targetPos,         //position want to move to
            speed * Time.deltaTime //speed move at each frame
        );

        //check if point reached
        float dist = Vector2.Distance(transform.position, _targetPos);
        if (dist < 0.05f)
        {
            //when at top move down
            if (_targetPos == _topPoint)
            {
                _targetPos = _bottomPoint;
            }
            //when at bottom move top
            else
            {
                _targetPos = _topPoint;
            }
        }
    }

    //called when something hit collider
    private void OnTriggerEnter2D(Collider2D other) {
        //check if it is player
        PlayerController2D pc = other.GetComponent<PlayerController2D>();
        if (pc != null)
        {
            //if it is player that means they hit the enemy and should lose a life.
            GameManager.Instance.PlayerDied();
        }
    }
}
