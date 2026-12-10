using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float stepDuration = 0.25f;
    public float boxSize = 1f;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayers = ~0;

    private bool isMoving = false;
    private bool isFalling = false;
    private bool isInteracting = false;
    private int moveDirection = 0;
    private Rigidbody rb;

    public bool IsMoving => isMoving || isFalling;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    void Update()
    {
        if (isFalling)
        {
            // ยิงเช็กพื้นโดยเมิน Trigger ล่องหนทั้งหมด
            if (Physics.Raycast(transform.position, Vector3.down, (boxSize * 0.5f) + 0.05f, obstacleLayers, QueryTriggerInteraction.Ignore))
            {
                isFalling = false;
                if (rb != null)
                {
                    if (!rb.isKinematic)
                    {
                        rb.linearVelocity = Vector3.zero;
                    }
                    rb.isKinematic = true;
                }

                float snapUnit = boxSize * 0.5f;
                transform.position = new Vector3(
                    Mathf.Round(transform.position.x / snapUnit) * snapUnit,
                    transform.position.y,
                    transform.position.z
                );
            }
            return;
        }

        if (Keyboard.current == null)
            return;

        if (isInteracting)
        {
            moveDirection = 0;
            return;
        }

        if (Keyboard.current.dKey.isPressed)
            moveDirection = 1;
        else if (Keyboard.current.aKey.isPressed)
            moveDirection = -1;
        else
            moveDirection = 0;

        if (!isMoving && moveDirection != 0)
        {
            StartCoroutine(RollContinuously());
        }
    }

    public void SetInteracting(bool value)
    {
        isInteracting = value;
        if (value) moveDirection = 0;
    }

    bool CanRoll(int direction)
    {
        Vector3 halfExtents = new Vector3(boxSize * 0.45f, boxSize * 0.45f, boxSize * 0.45f);
        Vector3 directionVector = Vector3.right * direction;

        bool blocked = Physics.BoxCast(
            transform.position,
            halfExtents,
            directionVector,
            out RaycastHit hit,
            Quaternion.identity,
            boxSize,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );

        if (blocked)
        {
            PuzzleDoor door = hit.collider.GetComponent<PuzzleDoor>();
            if (door == null) door = hit.collider.GetComponentInParent<PuzzleDoor>();

            if (door != null)
            {
                return door.IsUnlocked;
            }
            return false;
        }

        return true;
    }

    IEnumerator RollContinuously()
    {
        isMoving = true;

        while (moveDirection != 0 && !isInteracting && !isFalling)
        {
            int currentDirection = moveDirection;

            if (!CanRoll(currentDirection))
            {
                moveDirection = 0;
                break;
            }

            yield return StartCoroutine(RollStep(currentDirection));

            // เช็กพื้นโดยเมิน Trigger ล่องหนทั้งหมด
            bool hasGround = Physics.Raycast(transform.position, Vector3.down, (boxSize * 0.5f) + 0.1f, obstacleLayers, QueryTriggerInteraction.Ignore);
            if (!hasGround)
            {
                isFalling = true;
                if (rb != null) rb.isKinematic = false;
                break;
            }
        }

        isMoving = false;
    }

    IEnumerator RollStep(int direction)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        Vector3 worldPivot = startPosition + new Vector3(direction * boxSize * 0.5f, -boxSize * 0.5f, 0f);

        float elapsed = 0f;
        float totalAngle = -90f * direction;

        while (elapsed < stepDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / stepDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Quaternion stepRotation = Quaternion.AngleAxis(totalAngle * smoothT, Vector3.forward);
            transform.rotation = stepRotation * startRotation;
            transform.position = worldPivot + stepRotation * (startPosition - worldPivot);

            yield return null;
        }

        Quaternion deltaRotation = Quaternion.AngleAxis(totalAngle, Vector3.forward);
        transform.rotation = deltaRotation * startRotation;
        transform.position = worldPivot + deltaRotation * (startPosition - worldPivot);

        float snapUnit = boxSize * 0.5f;
        transform.position = new Vector3(
            Mathf.Round(transform.position.x / snapUnit) * snapUnit,
            transform.position.y,
            transform.position.z
        );
    }

    public void TeleportTo(Vector3 newPosition)
    {
        StopAllCoroutines();
        isMoving = false;
        isInteracting = false;
        moveDirection = 0;

        Vector3 euler = transform.eulerAngles;
        transform.eulerAngles = new Vector3(
            Mathf.Round(euler.x / 90f) * 90f,
            Mathf.Round(euler.y / 90f) * 90f,
            Mathf.Round(euler.z / 90f) * 90f
        );

        float snapUnit = boxSize * 0.5f;
        newPosition.x = Mathf.Round(newPosition.x / snapUnit) * snapUnit;
        transform.position = newPosition;

        // เช็กพื้นใต้จุดวาร์ปโดยเมิน Trigger ล่องหน
        bool hasGround = Physics.Raycast(transform.position, Vector3.down, (boxSize * 0.5f) + 0.1f, obstacleLayers, QueryTriggerInteraction.Ignore);
        if (!hasGround)
        {
            isFalling = true;
            if (rb != null) rb.isKinematic = false;
        }
        else
        {
            isFalling = false;
            if (rb != null)
            {
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                }
                rb.isKinematic = true;
            }
        }
    }
}