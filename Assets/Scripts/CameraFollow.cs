using UnityEngine;

public class CameraFollow : MonoBehaviour


{
    [Header("Target")]
    //target we should follow with camera
    public Transform target;
    private Rigidbody2D _targetRb;

    //controls how fast we snap to player. so the camera has a little sway
    [Header("Follow Tuning")]
    public float followSpeed = 5f;
    public Vector2 offset = new Vector2(0f, 0f);

    //track camera position
    private Vector3 _currentPos;


    void Awake() {
        if (target != null)
        {
            //get reference for player rigidbody
            _targetRb = target.GetComponent<Rigidbody2D>();
        }

        //start camera on player
        if (_targetRb != null)
        {
            _currentPos = new Vector3(
                _targetRb.position.x + offset.x,
                _targetRb.position.y + offset.y,
                transform.position.z
            );
        }
        else
        {
            //error handling if no rigid body then use transform
            _currentPos = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                transform.position.z
            );
        }

        transform.position = _currentPos;
    }

    //fixed update instead of update because we want camera to sync with physics
    void FixedUpdate() {
        //here so game doesn't freak out if object destroyed
        if (target == null) return;

        //get target current position
        Vector2 basePos = (_targetRb != null) ? _targetRb.position : (Vector2)target.position;

        //calculate where camera should go
        Vector3 desired = new Vector3(
            basePos.x + offset.x,
            basePos.y + offset.y,
            transform.position.z
        );

        //have camera gradually move (i say gradually but it moves pretty quick). this smooths motion of camera
        _currentPos = Vector3.Lerp(
            _currentPos,
            desired,
            followSpeed * Time.fixedDeltaTime
        );

        //apply position each physics frame
        transform.position = _currentPos;
    }
}
