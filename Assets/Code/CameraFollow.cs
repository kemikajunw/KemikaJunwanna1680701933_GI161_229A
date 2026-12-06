
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public float smoothSpeed = 5f;

    // ระยะห่างระหว่างกล้องกับผู้เล่น
    public Vector3 offset = new Vector3(0f, 3f, -10f);

    void LateUpdate()
    {
        if (player == null) return;

        // ตำแหน่งเป้าหมายของกล้อง
        Vector3 targetPosition = new Vector3(
            player.position.x + offset.x,
            offset.y,
            offset.z
        );

        // เคลื่อนกล้องอย่างนุ่มนวล
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
