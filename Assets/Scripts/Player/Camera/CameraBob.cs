using UnityEngine;

public class CameraBob : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float bobSpeed = 12f;
    [SerializeField] private float bobIntensity = 0.08f;
    [SerializeField] private float bobLerpSpeed = 10f;
    [SerializeField] private float tiltIntensity = 6f;
    [SerializeField] private float tiltLerpSpeed = 10f;
    [SerializeField] private float jumpKickIntensity = 10f;
    [SerializeField] private float landKickIntensity = 20f;
    [SerializeField] private float kickHoldTime = 0.15f;
    [SerializeField] private float pitchSmoothTime = 0.3f;

    private float bobTimer;
    private float bobAmp;
    private Vector3 bobOffset;
    private float tiltOffset;
    private float pitchOffset;
    private float pitchTarget;
    private float pitchVelocity;
    private float kickTimer;
    private float fallSpeed;
    private bool wasGrounded;
    private bool isGrounded => playerMovement.grounded;

    private void LateUpdate()
    {
        float speed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
        float speedFactor = Mathf.Clamp(speed, 0f, 12f) / 6f;

        if (!isGrounded)
            fallSpeed = Mathf.Max(fallSpeed, -rb.linearVelocity.y);

        if (wasGrounded && !isGrounded && rb.linearVelocity.y > 0.5f)
        {
            pitchTarget = -jumpKickIntensity;
            kickTimer = kickHoldTime;
        }

        if (!wasGrounded && isGrounded)
        {
            pitchTarget = Mathf.Clamp01(fallSpeed / 20f) * landKickIntensity;
            kickTimer = kickHoldTime;
            fallSpeed = 0f;
        }

        wasGrounded = isGrounded;

        if (kickTimer > 0f)
        {
            kickTimer -= Time.deltaTime;
            if (kickTimer <= 0f) pitchTarget = 0f;
        }

        float targetAmp = (isGrounded) && speed > 0.5f ? speedFactor : 0f;
        bobAmp = Mathf.Lerp(bobAmp, targetAmp, Time.deltaTime * bobLerpSpeed);
        bobTimer += Time.deltaTime * bobSpeed * (1f + speed);

        Vector3 targetBob = new Vector3(Mathf.Cos(bobTimer) * bobIntensity * bobAmp, Mathf.Abs(Mathf.Sin(bobTimer)) * bobIntensity * 2f * bobAmp, 0f);
        float targetTilt = isGrounded ? -InputManger.Movement.x * tiltIntensity * speedFactor : 0f;
        float newTilt = Mathf.Lerp(tiltOffset, targetTilt, Time.deltaTime * tiltLerpSpeed);
        float prevPitch = pitchOffset;
        pitchOffset = Mathf.SmoothDamp(pitchOffset, pitchTarget, ref pitchVelocity, pitchSmoothTime);

        transform.localPosition += targetBob - bobOffset;
        transform.localRotation *= Quaternion.Euler(pitchOffset - prevPitch, 0f, newTilt - tiltOffset);

        bobOffset = targetBob;
        tiltOffset = newTilt;
    }
}