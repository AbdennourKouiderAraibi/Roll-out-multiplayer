using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class PlayerBehaviour : NetworkBehaviour
{
    // A reference to the ball's Rigidbody component
    private Rigidbody _playerRb;

    [Tooltip("The speed of the ball's horizontal movement")]
    [Range(1, 12)]
    public float dodgeSpeed = 5.0f;

    [Tooltip("The speed of the ball's forward movement")]
    [Range(1, 12)]
    public float rollSpeed = 5.0f;

    public enum MobileHorizMovement
    {
        Accelerometer,
        ScreenTouch
    }

    [Tooltip("Horizontal Movement Type")]
    public MobileHorizMovement horizontalMovement = MobileHorizMovement.Accelerometer;

    [Header("Swipe Properties")]
    // How far the player will move upon swiping
    public float swipeMove = 2f;

    // How far the player should swipe before executing the action (in inches)
    public float minSwipeDistance = 0.25f;

    // Will hold the value of minSwipeDistance conversion to pixels
    private float minSwipeDistancePixels;

    // Stores the starting position of mobile touch events
    private Vector2 touchStart;

    [Header("Scaling Properties")]
    // The player's minimum size
    public float minScale = 0.75f;

    // The player's maximum size
    public float maxScale = 2.0f;

    // The player's current scale
    private float currentScale = 1.0f;

    private MobileJoystick joystick;

    // Start is called before the first frame update
    void Start()
    {
        _playerRb = GetComponent<Rigidbody>();

        minSwipeDistancePixels = minSwipeDistance * Screen.dpi;

        joystick = GameObject.FindObjectOfType<MobileJoystick>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner || PauseScreenBehaviour.paused)
            return; 

        if (Input.GetButtonDown("Cancel"))
        {
            // Get the pause menu
            var pauseBehaviour = GameObject.FindObjectOfType<PauseScreenBehaviour>();

            // Toggle the value
            pauseBehaviour.SetPauseMenu(!PauseScreenBehaviour.paused);
        }

        /* If the game is paused, don't do anything */
        if (PauseScreenBehaviour.paused)
        {
            return;
        }

        // Check if we're running on a mobile device
#if UNITY_IOS || UNITY_ANDROID
        // Check if Input has registered more than zero touches
        if (Input.touchCount > 0) 
        {
            // Store the first touch detected
            Touch touch = Input.touches[0];

            SwipeTeleport(touch);
            TouchObjects(touch.position);
            ScalePlayer();
        }
#endif
    }

    void FixedUpdate()
    {
        if (!IsOwner || PauseScreenBehaviour.paused)
            return;

        // If the game is paused, don't do anything
        if (PauseScreenBehaviour.paused)
        {
            return;
        }

        // Check if we're moving to the side
        float horizontalSpeed = Input.GetAxis("Horizontal") * dodgeSpeed;

        /* If the joystick is active and the player is
            moving the joystick, override the value */
        if (joystick && joystick.axisValue.x != 0)
        {
            horizontalSpeed = joystick.axisValue.x * dodgeSpeed;
        }

#if UNITY_STANDALONE || UNITY_WEBPLAYER || UNITY_EDITOR
        if (Input.GetMouseButton(0)) 
        {
            if (!joystick)
            {
                var screenPos = Input.mousePosition;
                horizontalSpeed = CalculateMovement(screenPos);
            }
        }
#elif UNITY_IOS || UNITY_ANDROID
        switch (horizontalMovement) 
        {
            case MobileHorizMovement.ScreenTouch:
                // Check if input has registered more than 0 touches
                if (!joystick && Input.touchCount > 0)
                {
                    // Store the first touch detected
                    var firstTouch = Input.touches[0];
                    var screenPos = firstTouch.position;
                    horizontalSpeed = CalculateMovement(screenPos);
                }
                break;

            case MobileHorizMovement.Accelerometer:
                // Move player according to accelerometer direction
                horizontalSpeed = Input.acceleration.x * dodgeSpeed;
                break;
        }
#endif

        _playerRb.AddForce(horizontalSpeed, 0, rollSpeed);
    }

    /// <summary>
    /// Will figure out where to move the player
    /// horizontally
    /// </summary>
    /// <param name="screenPos">The position the player
    /// has touched/clicked on in screen space</param>
    /// <returns>The direction to move in the x axis</returns>
    private float CalculateMovement(Vector3 screenPos)
    {
        // Getting a reference to the camera for converting between spaces
        var cam = Camera.main;

        // Converts mouse position
        var viewPos = cam.ScreenToViewportPoint(screenPos);

        float xMove = 0f;

        if (viewPos.x < 0.5f) // If player presses the left side of the screen
        {
            xMove = -1;
        }
        else // Otherwise
        {
            xMove = 1;
        }

        return xMove * dodgeSpeed;
    }

    /// <summary>
    /// Will teleport the player if swiped to the left or
    /// right
    /// </summary>
    /// <param name="touch">Current touch event</param>
    private void SwipeTeleport(Touch touch)
    {
        if (touch.phase == TouchPhase.Began) // Check if the touch just started
        {
            touchStart = touch.position;
        }
        else if (touch.phase == TouchPhase.Ended) // Check if the touch ended
        {
            // Get the position of that touch
            Vector2 touchEnd = touch.position;

            // Calculate the distance between the touches on the X axis
            float x = touchEnd.x - touchStart.x;

            // Don't execute a teleport if the distance is too small
            if (Mathf.Abs(x) < minSwipeDistancePixels)
            {
                return;
            }

            Vector3 moveDirection;

            // Move left, if the value is negative
            if (x < 0)
            {
                moveDirection = Vector3.left;
            }
            else
            {
                moveDirection = Vector3.right;
            }

            RaycastHit hit;

            // Only execute the teleport if the player won't hit an object
            if (!_playerRb.SweepTest(moveDirection, out hit, swipeMove))
            {
                // Move the player
                var movement = moveDirection * swipeMove;
                var newPos = _playerRb.position + movement;

                _playerRb.MovePosition(newPos);
            }
        }
    }

    /// <summary>
    /// Will change the player's scale via pinching and
    /// stretching two touch events
    /// </summary>
    private void ScalePlayer()
    {
        // The action will only execute when two touches are provided
        if (Input.touchCount != 2)
        {
            return;
        }
        else
        {
            // Store the touches detected
            Touch touch0 = Input.touches[0];
            Touch touch1 = Input.touches[1];

            Vector2 t0Pos = touch0.position;
            Vector2 t0Delta = touch0.deltaPosition;

            Vector2 t1Pos = touch1.position;
            Vector2 t1Delta = touch1.deltaPosition;

            // Find the previous frame position of each touch
            Vector2 t0Prev = t0Pos - t0Delta;
            Vector2 t1Prev = t1Pos - t1Delta;

            // Find the magnitude between touches in each frame
            float prevTDeltaMag = (t0Prev - t1Prev).magnitude;
            float tDeltaMag = (t0Pos - t1Pos).magnitude;

            // Find the difference in the distances between each frame. 
            float deltaMagDiff = prevTDeltaMag - tDeltaMag;

            // Keep consistency in changes
            float newScale = currentScale;
            newScale -= (deltaMagDiff * Time.deltaTime);

            newScale = Mathf.Clamp(newScale, minScale, maxScale);

            // Update player scale
            transform.localScale = Vector3.one * newScale;

            // Set our current scale for the next frame
            currentScale = newScale;
        }
    }

    /// <summary>
    /// Will determine if we are touching a game object
    /// and if so call events for it
    /// </summary>
    /// <param name="screenPos">The position of the touch
    /// in screen space</param>
    private static void TouchObjects(Vector2 screenPos)
    {
        // Convert the position into a ray
        Ray touchRay = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit hit;

        int layerMask = ~0;

        // Are we touching an object with a collider?
        if (Physics.Raycast(touchRay, out hit, Mathf.Infinity, 
        layerMask, QueryTriggerInteraction.Ignore))
        {
            /* Call the PlayerTouch function if it exists 
             * on a component attached to this object */
            hit.transform.SendMessage("PlayerTouch", SendMessageOptions.DontRequireReceiver);
        }
    }

    /// <summary>
    /// Will determine if we are touching a game object
    /// and if so call events for it
    /// </summary>
    /// <param name="touch">Our touch event</param>
    private static void TouchObjects(Touch touch)
    {
        // Convert the position into a ray
        Ray touchRay = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit hit;

        // Create a LayerMask that will collide with all
        // possible channels
        int layerMask = ~0;

        // Are we touching an object with a collider?
        if (Physics.Raycast(touchRay, out hit, Mathf.Infinity,
        layerMask, QueryTriggerInteraction.Ignore))
        {
            // Call the PlayerTouch function if it exists on a
            // component attached to this object
            hit.transform.SendMessage("PlayerTouch", SendMessageOptions.DontRequireReceiver);
        }
    }

    // In PlayerBehaviour.cs
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Camera.main.GetComponent<CameraBehaviour>().SetTarget(transform);
        }
    }

}


