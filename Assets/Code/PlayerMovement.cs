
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
    private bool isInteracting = false;
    private int moveDirection = 0;

    public bool IsMoving => isMoving;

    void Update()
    {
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

        if (value)
            moveDirection = 0;
    }

    // ตรวจสอบ Object ด้านหน้า
    bool CanRoll(int direction)
    {
        Vector3 halfExtents = new Vector3(
            boxSize * 0.45f,
            boxSize * 0.45f,
            boxSize * 0.45f
        );

        Vector3 directionVector =
            Vector3.right * direction;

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
            string objectName =
                hit.collider.gameObject.name;

            Debug.Log("Found Object: " + objectName);

            // ตรวจสอบว่าเป็นประตูหรือไม่
            PuzzleDoor door = hit.collider.GetComponent<PuzzleDoor>();

            if (door == null)
            {
                door = hit.collider.GetComponentInParent<PuzzleDoor>();
            }

            if (door != null)
            {
                if (!door.IsUnlocked)
                {
                    Debug.Log("Door is Locked!");
                    return false;
                }

                Debug.Log("Door is Unlocked!");
                return true;
            }

            // Object อื่นที่อยู่ใน Obstacle Layers
            return false;
        }

        return true;
    }

    IEnumerator RollContinuously()
    {
        isMoving = true;

        while (moveDirection != 0 && !isInteracting)
        {
            int currentDirection = moveDirection;

            // ตรวจสอบก่อนกลิ้ง
            if (!CanRoll(currentDirection))
            {
                moveDirection = 0;
                break;
            }

            yield return StartCoroutine(
                RollStep(currentDirection)
            );
        }

        isMoving = false;
    }

    IEnumerator RollStep(int direction)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        Vector3 worldPivot = startPosition +
            new Vector3(
                direction * boxSize * 0.5f,
                -boxSize * 0.5f,
                0f
            );

        float elapsed = 0f;
        float totalAngle = -90f * direction;

        while (elapsed < stepDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / stepDuration
            );

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Quaternion stepRotation =
                Quaternion.AngleAxis(
                    totalAngle * smoothT,
                    Vector3.forward
                );

            transform.rotation =
                stepRotation * startRotation;

            transform.position =
                worldPivot +
                stepRotation * (startPosition - worldPivot);

            yield return null;
        }

        Quaternion deltaRotation =
            Quaternion.AngleAxis(
                totalAngle,
                Vector3.forward
            );

        transform.rotation =
            deltaRotation * startRotation;

        transform.position =
            worldPivot +
            deltaRotation * (startPosition - worldPivot);

        float snapUnit = boxSize * 0.5f;

        transform.position = new Vector3(
            Mathf.Round(
                transform.position.x / snapUnit
            ) * snapUnit,
            boxSize * 0.5f,
            0f
        );
    }
}