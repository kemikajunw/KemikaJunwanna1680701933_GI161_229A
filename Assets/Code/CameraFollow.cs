using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;

    [Header("Normal Camera")]
    public Vector3 offset = new Vector3(0f, 3f, -10f);

    [Header("Dialogue Camera")]
    public float dialogueY = 1.1f;

    private bool isDialogueActive = false;

    void LateUpdate()
    {
        if (player == null)
            return;

        // บวกความสูงปัจจุบันของตัวละคร (player.position.y) เข้าไปทั้งตอนเดินปกติและตอนคุย
        float targetY = isDialogueActive
            ? (player.position.y + dialogueY)
            : (player.position.y + offset.y);

        Vector3 targetPosition = new Vector3(
            player.position.x + offset.x,
            targetY,
            offset.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    public void SetDialogueCamera(bool active)
    {
        isDialogueActive = active;
    }
}