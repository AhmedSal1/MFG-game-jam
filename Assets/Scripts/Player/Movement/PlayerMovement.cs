using System.Collections;
using UnityEngine;
//this was made by my beloved long gone dani
public class PlayerMovement : MonoBehaviour {

    //Assingables
    public Transform playerCam;
    public Transform orientation;
    public CameraController camCont;
    
    //Other
    private Rigidbody rb;
    
    //Movement
    public float moveSpeed = 4500;
    public float maxSpeed = 20;
    public bool grounded;
    public LayerMask whatIsGround;
    
    public float counterMovement = 0.175f;
    private float threshold = 0.01f;
    public float maxSlopeAngle = 35f;
    public float slidegGravityIncrease = -2f;

    //Jumping
    private bool readyToJump = true;
    private float jumpCooldown = 0.25f;
    public float jumpForce = 550f;
    [SerializeField] AudioClip[] JumpSfx;

    //Coyote Time
    [SerializeField] private float CoyoteTime = 0.2f;
    private float CoyoteTimeCounter;
    
    //Input
    float x, y;
    bool jumping, dashing;
    public bool crouching;
    //Crouch & Slide
    private Vector3 crouchScale = new Vector3(1, 0.3f, 1);
    private Vector3 playerScale;
    public float slideForce = 400;
    public float slideCounterMovement = 0.2f;
    //Sliding
    private Vector3 normalVector = Vector3.up;
    private Vector3 wallNormalVector;
    private Vector3 dashDir;

    //Extra Jump
    public int maxExtraJumps = 0;
    private int extraJumpsLeft;
    private bool jumpButtonReleased = true;

    void Awake() {
        rb = GetComponent<Rigidbody>();
    }
    
    void Start() {
        playerScale =  transform.localScale;
        extraJumpsLeft = maxExtraJumps;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    
    private void FixedUpdate() {
        Movement();
    }

    private void Update() {
        MyInput();
        coyoteTime();
    }

    /// <summary>
    /// Find user input. Should put this in its own class but im lazy
    /// </summary>
    private void MyInput() {
        x = InputManger.Movement.x;
        y = InputManger.Movement.y;
        jumping = InputManger.JumpIsHeld;
        crouching = InputManger.CrouchIsHeld;

        if (!jumping) jumpButtonReleased = true;

        //Crouching
        if (InputManger.CrouchWasPressed)
            StartCrouch();
        if (InputManger.CrouchWasReleased)
            StopCrouch();
    }
    private void StartCrouch() {
    transform.localScale = crouchScale;
    transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
    if (rb.linearVelocity.magnitude > 0.5f) {
        if (grounded) {
            rb.AddForce(orientation.transform.forward * slideForce);
        }
    }
    }

    private void StopCrouch() {
        transform.localScale = playerScale;
        transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
    }
    private void Movement() {
        //Extra gravity
        rb.AddForce(Vector3.down * Time.deltaTime * 10);
        
        //Find actual velocity relative to where player is looking
        Vector2 mag = FindVelRelativeToLook();
        float xMag = mag.x, yMag = mag.y;

        //Counteract sliding and sloppy movement
        CounterMovement(x, y, mag);
        
        //jump
        bool canGroundJump = readyToJump && jumping && CoyoteTimeCounter > 0;
        bool canAirJump = !grounded && CoyoteTimeCounter <= 0 && jumping && jumpButtonReleased && extraJumpsLeft > 0;

        if (canGroundJump || canAirJump) {
            Jump(!canGroundJump);
        }

        //Set max speed
        float Speed = maxSpeed;
        
        if(crouching) rb.AddForce(Vector3.up * slidegGravityIncrease * Time.deltaTime,ForceMode.Acceleration);
        //If sliding down a ramp, add force down so player stays grounded and also builds speed
        if (crouching && grounded && readyToJump) {
            rb.AddForce(Vector3.down * Time.deltaTime * 3000);
            //return;
        }
        
        //If speed is larger than maxspeed, cancel out the input so you don't go over max speed
        if (x > 0 && xMag > Speed) x = 0;
        if (x < 0 && xMag < -Speed) x = 0;
        if (y > 0 && yMag > Speed) y = 0;
        if (y < 0 && yMag < -Speed) y = 0;

        //Some multipliers
        float multiplier = 1f, multiplierV = 1f;
        
        // Movement in air
        if (!grounded) {
            multiplier = 0.5f;
            multiplierV = 0.5f;
        }

        // Movement while sliding
        if (grounded && crouching) {multiplierV = 0.2f;multiplier = 0.2f;}

        //Apply forces to move player
        rb.AddForce(orientation.transform.forward * y * moveSpeed * Time.deltaTime * multiplier * multiplierV);
        rb.AddForce(orientation.transform.right * x * moveSpeed * Time.deltaTime * multiplier);
    }

    private void Jump(bool isExtraJump) 
    {
        if (!readyToJump) return;

        readyToJump = false;
        jumpButtonReleased = false;

        float forceToApply = jumpForce;

        if (isExtraJump) {
            extraJumpsLeft--;
            forceToApply = jumpForce;
        } else {
            CoyoteTimeCounter = 0;
        }

        //Reset vertical velocity so air jumps feel consistent when falling
        Vector3 vel = rb.linearVelocity;
        if (vel.y < 0.5f)
        {
            rb.linearVelocity = new Vector3(vel.x, 0, vel.z);
        }
        else if (vel.y > 0)
        {
            rb.linearVelocity = new Vector3(vel.x, vel.y / 2f, vel.z);
        }

        //Add jump forces
        rb.AddForce(Vector2.up * forceToApply * 1.5f);
        if (!isExtraJump) {
            rb.AddForce(normalVector * forceToApply * 0.5f);
        }

        Invoke(nameof(ResetJump), jumpCooldown);

        if (JumpSfx != null && JumpSfx.Length > 0) {
            SoundFXManger.Instance.PlaySoundFXClip(JumpSfx[Random.Range(0, JumpSfx.Length)], transform.position, 0.4f, true);
        }
    }

    void coyoteTime() 
    {
        if (grounded && readyToJump) 
        {
            CoyoteTimeCounter = CoyoteTime;
            extraJumpsLeft = maxExtraJumps;
        } 
        else 
        {
            CoyoteTimeCounter = Mathf.Max(0f, CoyoteTimeCounter - Time.deltaTime);
        }
    }

    private void ResetJump() {
        readyToJump = true;
    }
    
   

    private void CounterMovement(float x, float y, Vector2 mag) {
        if (!grounded || jumping || dashing) return;

        //Slow down sliding
        if (crouching) {
            rb.AddForce(moveSpeed * Time.deltaTime * -rb.linearVelocity.normalized * slideCounterMovement);
            return;
        }

        //Counter movement
        if (Mathf.Abs(mag.x) > threshold && Mathf.Abs(x) < 0.05f || (mag.x < -threshold && x > 0) || (mag.x > threshold && x < 0)) {
            rb.AddForce(moveSpeed * orientation.transform.right * Time.deltaTime * -mag.x * counterMovement);
        }
        if (Mathf.Abs(mag.y) > threshold && Mathf.Abs(y) < 0.05f || (mag.y < -threshold && y > 0) || (mag.y > threshold && y < 0)) {
            rb.AddForce(moveSpeed * orientation.transform.forward * Time.deltaTime * -mag.y * counterMovement);
        }
        
        //Limit diagonal running. This will also cause a full stop if sliding fast and un-crouching, so not optimal.
        if (Mathf.Sqrt((Mathf.Pow(rb.linearVelocity.x, 2) + Mathf.Pow(rb.linearVelocity.z, 2))) > maxSpeed) {
            float fallspeed = rb.linearVelocity.y;
            Vector3 n = rb.linearVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(n.x, fallspeed, n.z);
        }
    }
    public void dash(float force, float duration)
    {
        if (dashing) return;
        StartCoroutine(DashIEnumrator(force, duration));
    }

    IEnumerator DashIEnumrator(float force, float duration)
    {
        dashing = true;

        Vector2 input = InputManger.Movement;
        dashDir = orientation.forward * input.y + orientation.right * input.x;
        if (dashDir.sqrMagnitude < 0.01f) dashDir = orientation.forward;
        dashDir.y = 0f;
        dashDir.Normalize();

        camCont.DoFov(10);

        GetComponent<CustomGravity>().enabled = false;

        float exitSpeed = maxSpeed;

        for (float t = 0f; t < duration - 0.001f; t += Time.fixedDeltaTime)
        {
            rb.linearVelocity = dashDir * force;
            yield return new WaitForFixedUpdate();

            
            if (InputManger.JumpIsHeld && readyToJump && CoyoteTimeCounter > 0)
            {
                exitSpeed = maxSpeed * 1.8f;
                rb.linearVelocity = dashDir * exitSpeed;
                Jump(false);
                break;
            }
        }

        //if (exitSpeed == maxSpeed) rb.linearVelocity = dashDir * exitSpeed;
        rb.linearVelocity *= .5f;


        GetComponent<CustomGravity>().enabled = true;
        dashing = false;
        camCont.DoFov(-10);
    }

    /// <summary>
    /// Find the velocity relative to where the player is looking
    /// Useful for vectors calculations regarding movement and limiting movement
    /// </summary>
    /// <returns></returns>
    public Vector2 FindVelRelativeToLook() {
        float lookAngle = orientation.transform.eulerAngles.y;
        float moveAngle = Mathf.Atan2(rb.linearVelocity.x, rb.linearVelocity.z) * Mathf.Rad2Deg;

        float u = Mathf.DeltaAngle(lookAngle, moveAngle);
        float v = 90 - u;

        float magnitue = rb.linearVelocity.magnitude;
        float yMag = magnitue * Mathf.Cos(u * Mathf.Deg2Rad);
        float xMag = magnitue * Mathf.Cos(v * Mathf.Deg2Rad);
        
        return new Vector2(xMag, yMag);
    }

    private bool IsFloor(Vector3 v) {
        float angle = Vector3.Angle(Vector3.up, v);
        return angle < maxSlopeAngle;
    }

    private bool cancellingGrounded;
    
    /// <summary>
    /// Handle ground detection
    /// </summary>
    private void OnCollisionStay(Collision other) {
        //Make sure we are only checking for walkable layers
        int layer = other.gameObject.layer;
        if (whatIsGround != (whatIsGround | (1 << layer))) return;

        //Iterate through every collision in a physics update
        for (int i = 0; i < other.contactCount; i++) {
            Vector3 normal = other.contacts[i].normal;
            //FLOOR
            if (IsFloor(normal)) {
                grounded = true;
                cancellingGrounded = false;
                normalVector = normal;
                CancelInvoke(nameof(StopGrounded));
            }
        }

        //Invoke ground/wall cancel, since we can't check normals with CollisionExit
        float delay = 3f;
        if (!cancellingGrounded) {
            cancellingGrounded = true;
            Invoke(nameof(StopGrounded), Time.deltaTime * delay);
        }
    }

    private void StopGrounded() {
        grounded = false;
    }
}
