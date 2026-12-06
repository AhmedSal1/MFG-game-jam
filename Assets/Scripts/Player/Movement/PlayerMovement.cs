using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Assignables")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform visualsTransform;

    [Header("Config")]
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float accel = 30f;
    [SerializeField] private float rollSpeed = 15;
    [SerializeField] private float rollDuration = 0.3f;
    [SerializeField] private float RollCooldown = 0.5f;

    //wiggle when moving
    [SerializeField] private float wiggleSpeed = 15f;
    [SerializeField] private float wiggleAngle = 10f;
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float returnSpeed = 10f;


    //private random ah
    private float wiggleTimer;
    private Vector3 startLocalPos;
    private bool isMoving;
    private bool isFacingRight = true;

    private bool isRolling = false;
    private float rollTimer = 0f;
    private float rollCooldownTimer = 0f;
    private Vector2 rollDirection;

    void Start()
    {
        startLocalPos = visualsTransform.localPosition;
    }

    void FixedUpdate()
    {
        if(isRolling)
            RollMovement();
        else
            Movement();
    }

    private void Update()
    {
        if(rollCooldownTimer > 0f)
        {
            rollCooldownTimer -= Time.deltaTime;
        }

        if (InputManger.rollWasPressed && !isRolling && rollCooldownTimer <= 0f)
        {
            Roll();
        }

        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            if(rollTimer <= 0f)
            {
                EndRoll();
            }
        }

        if (!isRolling)
        {
            wiggle();
            Flip();
        }
        
    }
    void Movement()
    {
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, InputManger.Movement * moveSpeed, accel * Time.fixedDeltaTime);
    }

    private void Flip()
    {
        if (isFacingRight && InputManger.Movement.x < 0f)
        {
            Vector3 Rotator = new Vector3(transform.rotation.x, 180, transform.rotation.z);
            transform.rotation = Quaternion.Euler(Rotator);
            isFacingRight = !isFacingRight;
            
        }
        else if (!isFacingRight && InputManger.Movement.x > 0f)
        {
            Vector3 Rotator = new Vector3(transform.rotation.x, 0, transform.rotation.z);
            transform.rotation = Quaternion.Euler(Rotator);
            isFacingRight = !isFacingRight;
        }
        
    }
    void wiggle()
    {
        isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            wiggleTimer += Time.deltaTime * wiggleSpeed;

            float zRotation = Mathf.Sin(wiggleTimer) * wiggleAngle;
            visualsTransform.localRotation = Quaternion.Euler(0f, 0f, zRotation);

            float yOffset = Mathf.Abs(Mathf.Sin(wiggleTimer)) * bobHeight;
            visualsTransform.localPosition = startLocalPos + new Vector3(0f, yOffset, 0f);
        }
        else
        {
            wiggleTimer = 0f;
            visualsTransform.localRotation = Quaternion.Lerp(visualsTransform.localRotation, Quaternion.identity, Time.deltaTime * returnSpeed);
            visualsTransform.localPosition = Vector3.Lerp(visualsTransform.localPosition, startLocalPos, Time.deltaTime * returnSpeed);
        }
    }

    void RollMovement()
    {
        rb.linearVelocity = rollDirection * rollSpeed;
    }

    public void Roll()
    {
        Vector2 input = InputManger.Movement;
        rollDirection = input.sqrMagnitude > 0.01f ? input.normalized : (isFacingRight ? Vector2.right : Vector2.left);

        isRolling = true;
        rollTimer = rollDuration;
        rollCooldownTimer = RollCooldown;
    }

    public void EndRoll()
    {
        isRolling = false;
        rb.linearVelocity = rollDirection * moveSpeed;
    }
}
